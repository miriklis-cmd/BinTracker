using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using BinTracker.Core;
using BinTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace BinTracker.Services;

public sealed record CommunicationTestConfirmation(
    Guid ClientOperationId,
    int AdministratorUserId,
    long AdministratorAuthorizationRevision,
    CommunicationChannel Channel,
    string Provider,
    string Sender,
    string Destination,
    string Subject,
    string Body,
    string ConfirmationToken);

public sealed record CommunicationTestResult(
    Guid ClientOperationId,
    CommunicationChannel Channel,
    string Provider,
    string Sender,
    string Destination,
    CommunicationTestOutcome Outcome,
    DateTime UpdatedUtc,
    string? ProviderReference,
    string? Diagnostic,
    DateTime? BackoffUntilUtc,
    bool Replayed);

public interface ICommunicationTestPacer
{
    Task WaitAsync(CommunicationChannel channel, CancellationToken cancellationToken = default);
}

public interface ICommunicationTestService
{
    Task<(CommunicationTestConnectionStatus Connection, CommunicationTestResult? LastResult)> GetSettingsStatusAsync(
        CommunicationChannel channel, CancellationToken cancellationToken = default);
    Task<CommunicationTestConnectionStatus> GetConnectionStatusAsync(
        CommunicationChannel channel, CancellationToken cancellationToken = default);
    Task<CommunicationTestConnectionStatus> ConfigureGoogleWorkspaceAsync(
        GoogleWorkspaceConnectionInput input, CancellationToken cancellationToken = default);
    Task<CommunicationTestConnectionStatus> ConfigureTextoAsync(
        TextoConnectionInput input, CancellationToken cancellationToken = default);
    Task DisconnectAsync(CommunicationChannel channel, CancellationToken cancellationToken = default);
    Task<CommunicationTestConfirmation> PrepareAsync(
        CommunicationChannel channel, string destination, CancellationToken cancellationToken = default);
    Task<CommunicationTestResult> SendAsync(
        CommunicationTestConfirmation confirmation, CancellationToken cancellationToken = default);
    Task<CommunicationTestResult?> GetLastResultAsync(
        CommunicationChannel channel, CancellationToken cancellationToken = default);
    Task<CommunicationTestResult> AcknowledgeUnknownAsync(
        CommunicationChannel channel, Guid clientOperationId, CancellationToken cancellationToken = default);
}

internal sealed class UnavailableCommunicationProviderGateway : ICommunicationProviderGateway
{
    public Task<CommunicationTestConnectionStatus> GetStatusAsync(
        CommunicationChannel channel,
        CommunicationEmailProviderKind emailProvider,
        CommunicationSmsProviderKind smsProvider,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var provider = channel == CommunicationChannel.Email ? emailProvider.ToString() : smsProvider.ToString();
        var none = channel == CommunicationChannel.Email
            ? emailProvider == CommunicationEmailProviderKind.None
            : smsProvider == CommunicationSmsProviderKind.None;
        return Task.FromResult(new CommunicationTestConnectionStatus(
            channel,
            provider,
            string.Empty,
            0,
            string.Empty,
            false,
            false,
            none
                ? "Provider is set to None."
                : "Live provider verification and connection configuration are not complete."));
    }

    public Task<CommunicationTransportResult> SubmitAsync(
        CommunicationTestConnectionStatus connection,
        CommunicationTestSubmission submission,
        CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("The selected live provider is not available.");

    public Task<CommunicationTestConnectionStatus> ConfigureGoogleWorkspaceAsync(
        GoogleWorkspaceConnectionInput input, Func<CancellationToken, Task> authorizePublication,
        CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("Google Workspace provider infrastructure is unavailable.");

    public Task<CommunicationTestConnectionStatus> ConfigureTextoAsync(
        TextoConnectionInput input, Func<CancellationToken, Task> authorizePublication,
        CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("Texto provider infrastructure is unavailable.");

    public Task DisconnectAsync(CommunicationChannel channel,
        Func<CancellationToken, Task> authorizePublication, CancellationToken cancellationToken = default) =>
        throw new InvalidOperationException("Provider infrastructure is unavailable.");
}

internal sealed class CommunicationTestPacer(TimeProvider? timeProvider = null) : ICommunicationTestPacer
{
    private static readonly SemaphoreSlim EmailGate = new(1, 1);
    private static DateTime lastEmailSubmissionUtc = DateTime.MinValue;
    private readonly TimeProvider timeProvider = timeProvider ?? TimeProvider.System;

    public async Task WaitAsync(CommunicationChannel channel, CancellationToken cancellationToken = default)
    {
        if (channel != CommunicationChannel.Email) return;
        await EmailGate.WaitAsync(cancellationToken);
        try
        {
            var remaining = TimeSpan.FromSeconds(3) - (timeProvider.GetUtcNow().UtcDateTime - lastEmailSubmissionUtc);
            if (remaining > TimeSpan.Zero)
                await Task.Delay(remaining, timeProvider, cancellationToken);
            lastEmailSubmissionUtc = timeProvider.GetUtcNow().UtcDateTime;
        }
        finally
        {
            EmailGate.Release();
        }
    }
}

internal sealed partial class CommunicationTestService(
    IDbContextFactory<BinTrackerDbContext> factory,
    ITransactionalAudit transactionalAudit,
    ICurrentAccountAuthorization authorization,
    ICommunicationProviderGateway gateway,
    ICommunicationTestChannelGate channelGate,
    ICommunicationTestPacer pacer,
    IBusinessClock clock) : ICommunicationTestService
{
    private const string PreparedAction = "COMMUNICATION_TEST_PREPARED";
    private const string SubmittingAction = "COMMUNICATION_TEST_SUBMITTING";
    private const string AcceptedAction = "COMMUNICATION_TEST_ACCEPTED";
    private const string FailedAction = "COMMUNICATION_TEST_FAILED";
    private const string UncertainAction = "COMMUNICATION_TEST_UNCERTAIN";
    private const string AcknowledgedUnknownAction = "COMMUNICATION_TEST_UNKNOWN_ACKNOWLEDGED";
    private const string EmailSubject = "BinTracker communications test";
    private const string EmailBody = "TEST MESSAGE - BinTracker communications setup. No customer data is included. No action is required.";
    private const string SmsBody = "TEST - BinTracker SMS setup. No customer data. No action required.";

    public async Task<CommunicationTestConnectionStatus> GetConnectionStatusAsync(
        CommunicationChannel channel, CancellationToken cancellationToken = default) =>
        (await GetSettingsStatusAsync(channel, cancellationToken)).Connection;

    public async Task<(CommunicationTestConnectionStatus Connection, CommunicationTestResult? LastResult)> GetSettingsStatusAsync(
        CommunicationChannel channel, CancellationToken cancellationToken = default)
    {
        ValidateChannel(channel);
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var settings = await db.CommunicationSettings.AsNoTracking().SingleAsync(x => x.Id == 1, cancellationToken);
        var status = await gateway.GetStatusAsync(channel, settings.EmailProvider, settings.SmsProvider, cancellationToken);
        var last = await ReadLastResultAsync(db, channel, cancellationToken);
        if (last?.BackoffUntilUtc is { } backoff && backoff > clock.UtcNow)
            status = status with
            {
                BackoffUntilUtc = backoff,
                StatusText = $"{status.StatusText} Provider backoff is active until {backoff.ToLocalTime():dd/MM/yyyy HH:mm:ss}."
            };
        return (status, last);
    }

    public Task<CommunicationTestConnectionStatus> ConfigureGoogleWorkspaceAsync(
        GoogleWorkspaceConnectionInput input, CancellationToken cancellationToken = default) =>
        ConfigureAsync(CommunicationChannel.Email, CommunicationEmailProviderKind.GmailApi,
            async (actor, token) => await gateway.ConfigureGoogleWorkspaceAsync(input,
                currentToken => RequireCurrentAdministratorAsync(actor, currentToken), token), cancellationToken);

    public Task<CommunicationTestConnectionStatus> ConfigureTextoAsync(
        TextoConnectionInput input, CancellationToken cancellationToken = default) =>
        ConfigureAsync(CommunicationChannel.Sms, CommunicationSmsProviderKind.Texto,
            async (actor, token) => await gateway.ConfigureTextoAsync(input,
                currentToken => RequireCurrentAdministratorAsync(actor, currentToken), token), cancellationToken);

    public async Task DisconnectAsync(
        CommunicationChannel channel, CancellationToken cancellationToken = default)
    {
        ValidateChannel(channel);
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        await gateway.DisconnectAsync(channel,
            token => RequireCurrentAdministratorAsync(actor, token), cancellationToken);
        await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            await RequireCurrentAdministratorAsync(scope.Db, actor, token);
            scope.AppendAs(actor, "COMMUNICATION_PROVIDER_DISCONNECTED", "CommunicationProvider",
                channel.ToString(), $"{channel} provider credentials were removed from Windows protected storage.",
                after: new { Channel = channel });
            return true;
        }, cancellationToken);
    }

    private async Task<CommunicationTestConnectionStatus> ConfigureAsync<TProvider>(
        CommunicationChannel channel,
        TProvider requiredProvider,
        Func<AuthorizedUser, CancellationToken, Task<CommunicationTestConnectionStatus>> configure,
        CancellationToken cancellationToken) where TProvider : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(configure);
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        await using (var db = await factory.CreateDbContextAsync(cancellationToken))
        {
            var settings = await db.CommunicationSettings.AsNoTracking()
                .SingleAsync(x => x.Id == 1, cancellationToken);
            var selected = channel == CommunicationChannel.Email
                ? (object)settings.EmailProvider
                : settings.SmsProvider;
            if (!Equals(selected, requiredProvider))
                throw new InvalidOperationException($"Save {requiredProvider} as the selected {channel} provider before connecting.");
        }

        var status = await configure(actor, cancellationToken);
        // The protected credential has been published. A late cancellation must not skip its audit.
        await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            await RequireCurrentAdministratorAsync(scope.Db, actor, token);
            scope.AppendAs(actor, "COMMUNICATION_PROVIDER_CONFIGURED", "CommunicationProvider",
                channel.ToString(), $"{status.Provider} connection was verified and stored in Windows protected storage.",
                after: new
                {
                    Channel = channel,
                    status.Provider,
                    status.Sender,
                    status.ConfigurationRevision,
                    status.ConfigurationIdentity,
                    status.VerifiedUtc
                });
            return true;
        }, CancellationToken.None);
        return status;
    }

    public async Task<CommunicationTestConfirmation> PrepareAsync(
        CommunicationChannel channel, string destination, CancellationToken cancellationToken = default)
    {
        ValidateChannel(channel);
        destination = ValidateDestination(channel, destination);
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        var connection = await GetConnectionStatusAsync(channel, cancellationToken);
        RequireReady(connection);
        if (connection.BackoffUntilUtc is { } backoff && backoff > clock.UtcNow)
            throw new InvalidOperationException($"The provider is in backoff until {backoff:O}.");
        await ThrowIfUnknownOutcomeAsync(channel, cancellationToken);
        var operationId = Guid.NewGuid();
        var subject = channel == CommunicationChannel.Email ? EmailSubject : string.Empty;
        var body = channel == CommunicationChannel.Email ? EmailBody : SmsBody;
        return new(operationId, actor.UserId, actor.AuthorizationRevision, channel,
            connection.Provider, connection.Sender, destination, subject, body,
            ConfirmationToken(operationId, actor, connection, destination, subject, body));
    }

    public async Task<CommunicationTestResult> SendAsync(
        CommunicationTestConfirmation confirmation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(confirmation);
        ValidateChannel(confirmation.Channel);
        if (confirmation.ClientOperationId == Guid.Empty)
            throw new ArgumentException("A durable test operation ID is required.", nameof(confirmation));
        var destination = ValidateDestination(confirmation.Channel, confirmation.Destination);
        await using (await channelGate.AcquireAsync(confirmation.Channel, cancellationToken))
        {
            var actor = await authorization.RequireAdministratorAsync(cancellationToken);
            if (actor.UserId != confirmation.AdministratorUserId ||
                actor.AuthorizationRevision != confirmation.AdministratorAuthorizationRevision)
                throw new UnauthorizedAccessException("Administrator authority changed. Review and confirm the test again.");
            var connection = await GetConnectionStatusAsync(confirmation.Channel, cancellationToken);
            RequireReady(connection);
            if (connection.BackoffUntilUtc is { } activeBackoff && activeBackoff > clock.UtcNow)
                throw new InvalidOperationException($"The provider is in backoff until {activeBackoff:O}.");
            var subject = confirmation.Channel == CommunicationChannel.Email ? EmailSubject : string.Empty;
            var body = confirmation.Channel == CommunicationChannel.Email ? EmailBody : SmsBody;
            var expectedToken = ConfirmationToken(
                confirmation.ClientOperationId, actor, connection, destination, subject, body);
            if (!FixedTokenEquals(expectedToken, confirmation.ConfirmationToken) ||
                !string.Equals(confirmation.Provider, connection.Provider, StringComparison.Ordinal) ||
                !string.Equals(confirmation.Sender, connection.Sender, StringComparison.Ordinal) ||
                !string.Equals(confirmation.Subject, subject, StringComparison.Ordinal) ||
                !string.Equals(confirmation.Body, body, StringComparison.Ordinal))
                throw new InvalidOperationException("The test sender, destination or message changed. Review and confirm again.");

            var requestFingerprint = Fingerprint(confirmation.Channel, connection.Provider,
                connection.ConfigurationRevision, connection.ConfigurationIdentity,
                connection.Sender, destination, subject, body);
            // The channel lease serializes preparation. Existing claims do not
            // consume pacing; the transaction below still verifies exact replay.
            AttemptEvidence? existing;
            await using (var db = await factory.CreateDbContextAsync(cancellationToken))
                existing = await ReadAttemptAsync(db, confirmation.Channel, confirmation.ClientOperationId, cancellationToken);
            if (existing is null or { Outcome: CommunicationTestOutcome.Prepared })
                await pacer.WaitAsync(confirmation.Channel, cancellationToken);
            await RequireCurrentAdministratorAsync(actor, cancellationToken);
            var replay = await ClaimOrReplayAsync(
                confirmation.ClientOperationId, requestFingerprint, actor, confirmation.Channel,
                connection.Provider, connection.Sender, destination, cancellationToken);
            if (replay is not null) return replay with { Replayed = true };

            CommunicationTransportResult transportResult;
            if (cancellationToken.IsCancellationRequested)
            {
                transportResult = new(CommunicationTestOutcome.Failed, Diagnostic: "The test was cancelled before provider submission.");
            }
            else
            {
                try
                {
                    transportResult = await gateway.SubmitAsync(connection,
                        new(confirmation.ClientOperationId, confirmation.Channel, connection.Sender,
                            destination, subject, body), cancellationToken);
                    if (transportResult.Outcome is not (CommunicationTestOutcome.Accepted or CommunicationTestOutcome.Failed or CommunicationTestOutcome.Uncertain))
                        transportResult = new(CommunicationTestOutcome.Uncertain, Diagnostic: "The provider returned an unrecognized test outcome; acceptance is unknown.");
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    transportResult = new(CommunicationTestOutcome.Uncertain, Diagnostic: "Submission was interrupted; provider acceptance is unknown.");
                }
                catch (Exception)
                {
                    // Exception text may contain credentials, and an unexpected failure
                    // after entering the gateway cannot prove that submission failed.
                    transportResult = new(CommunicationTestOutcome.Uncertain, Diagnostic: "Provider submission failed unexpectedly; acceptance is unknown.");
                }
            }

            var action = transportResult.Outcome switch
            {
                CommunicationTestOutcome.Accepted => AcceptedAction,
                CommunicationTestOutcome.Failed => FailedAction,
                CommunicationTestOutcome.Uncertain => UncertainAction,
                _ => throw new InvalidOperationException("The provider returned an invalid test outcome.")
            };
            return await AppendStateAsync(confirmation.ClientOperationId, requestFingerprint, actor,
                confirmation.Channel, connection.Provider, connection.Sender, destination,
                transportResult.Outcome, Sanitize(transportResult.ProviderReference),
                Sanitize(transportResult.Diagnostic), transportResult.BackoffUntilUtc,
                action, CancellationToken.None);
        }
    }

    public async Task<CommunicationTestResult?> GetLastResultAsync(
        CommunicationChannel channel, CancellationToken cancellationToken = default)
    {
        ValidateChannel(channel);
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await ReadLastResultAsync(db, channel, cancellationToken);
    }

    private static async Task<CommunicationTestResult?> ReadLastResultAsync(
        BinTrackerDbContext db, CommunicationChannel channel, CancellationToken cancellationToken)
    {
        var payloads = await db.AuditEvents.AsNoTracking()
            .Where(x => x.EntityType == AttemptEntity(channel) &&
                        (x.Action == SubmittingAction || x.Action == AcceptedAction ||
                         x.Action == FailedAction || x.Action == UncertainAction ||
                         x.Action == AcknowledgedUnknownAction) &&
                        x.AfterValues != null)
            .OrderByDescending(x => x.Id)
            .Select(x => x.AfterValues!)
            .Take(1)
            .ToListAsync(cancellationToken);
        return payloads.Select(DeserializeEvidence)
            .FirstOrDefault(x => x is not null && x.Channel == channel)?.ToResult(replayed: false);
    }

    public async Task<CommunicationTestResult> AcknowledgeUnknownAsync(
        CommunicationChannel channel, Guid clientOperationId, CancellationToken cancellationToken = default)
    {
        ValidateChannel(channel);
        if (clientOperationId == Guid.Empty) throw new ArgumentException("A test operation ID is required.");
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        await using (await channelGate.AcquireAsync(channel, cancellationToken))
        {
            return await transactionalAudit.ExecuteAsync(async (scope, token) =>
            {
                await RequireCurrentAdministratorAsync(scope.Db, actor, token);
                var evidence = await ReadAttemptAsync(scope.Db, channel, clientOperationId, token)
                    ?? throw new InvalidOperationException("The interrupted test attempt was not found.");
                if (evidence.Outcome != CommunicationTestOutcome.Submitting)
                    throw new InvalidOperationException("Only an outcome-unknown interrupted submission can be acknowledged.");
                var acknowledged = evidence with
                {
                    Outcome = CommunicationTestOutcome.Uncertain,
                    UpdatedUtc = clock.UtcNow,
                    Diagnostic = "Administrator acknowledged the interrupted submission; delivery remains unknown and no retry was made."
                };
                scope.AppendAs(actor, AcknowledgedUnknownAction, AttemptEntity(channel), clientOperationId.ToString(),
                    Describe(acknowledged), before: evidence, after: acknowledged);
                return acknowledged.ToResult(replayed: false);
            }, cancellationToken);
        }
    }

    private async Task<CommunicationTestResult?> ClaimOrReplayAsync(
        Guid operationId, string fingerprint, AuthorizedUser actor,
        CommunicationChannel channel, string provider, string sender, string destination,
        CancellationToken cancellationToken)
    {
        return await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            await RequireCurrentAdministratorAsync(scope.Db, actor, token);
            var channelEvidence = await ReadLatestAttemptsAsync(scope.Db, channel, token);
            var unresolved = channelEvidence.FirstOrDefault(x =>
                x.Outcome == CommunicationTestOutcome.Submitting && x.ClientOperationId != operationId);
            if (unresolved is not null)
                throw new InvalidOperationException(
                    $"A prior {channel} test has an unknown outcome and must be acknowledged before another test.");
            var events = await scope.Db.AuditEvents.AsNoTracking()
                .Where(x => x.EntityType == AttemptEntity(channel) && x.EntityId == operationId.ToString())
                .OrderBy(x => x.Id)
                .ToListAsync(token);
            if (events.Count > 0)
            {
                var evidence = events.Select(x => DeserializeEvidence(x.AfterValues))
                    .LastOrDefault(x => x is not null)
                    ?? throw new InvalidOperationException("The persisted test attempt evidence is incomplete.");
                if (!FixedTokenEquals(evidence.RequestFingerprint, fingerprint))
                    throw new InvalidOperationException("The test operation ID was reused with changed input.");
                if (evidence.Outcome == CommunicationTestOutcome.Submitting)
                    return evidence.ToResult(replayed: true);
                if (evidence.Outcome != CommunicationTestOutcome.Prepared)
                    return evidence.ToResult(replayed: true);
            }
            else
            {
                var prepared = new AttemptEvidence(operationId, fingerprint,
                    channel, provider, sender, destination,
                    CommunicationTestOutcome.Prepared, clock.UtcNow, null, null, null);
                // The complete channel/sender/destination evidence is appended by the
                // caller immediately below; this reservation is identity-only so no
                // customer/run/revision identity is fabricated.
                scope.AppendAs(actor, PreparedAction, AttemptEntity(channel), operationId.ToString(),
                    "Communications test operation reserved before provider submission.", after: prepared);
            }
            var submitting = new AttemptEvidence(operationId, fingerprint, channel, provider, sender,
                destination, CommunicationTestOutcome.Submitting, clock.UtcNow, null,
                "Provider submission is active; if the process stops, acceptance will be unknown.", null);
            scope.AppendAs(actor, SubmittingAction, AttemptEntity(channel), operationId.ToString(),
                Describe(submitting), after: submitting);
            return null;
        }, cancellationToken);
    }

    private async Task ThrowIfUnknownOutcomeAsync(
        CommunicationChannel channel, CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var evidence = await ReadLatestAttemptsAsync(db, channel, cancellationToken);
        if (evidence.Any(x => x.Outcome == CommunicationTestOutcome.Submitting))
            throw new InvalidOperationException(
                $"A prior {channel} test has an unknown outcome and must be acknowledged before another test.");
    }

    private static async Task<IReadOnlyList<AttemptEvidence>> ReadLatestAttemptsAsync(
        BinTrackerDbContext db, CommunicationChannel channel, CancellationToken cancellationToken) =>
        (await db.AuditEvents.AsNoTracking()
            .Where(x => x.EntityType == AttemptEntity(channel) && x.AfterValues != null)
            .OrderBy(x => x.Id).Select(x => x.AfterValues!).ToListAsync(cancellationToken))
        .Select(DeserializeEvidence).Where(x => x is not null).Cast<AttemptEvidence>()
        .GroupBy(x => x.ClientOperationId).Select(x => x.Last()).ToList();

    private static async Task<AttemptEvidence?> ReadAttemptAsync(
        BinTrackerDbContext db, CommunicationChannel channel, Guid operationId, CancellationToken cancellationToken)
    {
        var payloads = await db.AuditEvents.AsNoTracking()
            .Where(x => x.EntityType == AttemptEntity(channel) && x.EntityId == operationId.ToString() &&
                        x.AfterValues != null)
            .OrderBy(x => x.Id).Select(x => x.AfterValues!).ToListAsync(cancellationToken);
        return payloads.Select(DeserializeEvidence).LastOrDefault(x => x is not null);
    }

    private Task<CommunicationTestResult> AppendStateAsync(
        Guid operationId, string fingerprint, AuthorizedUser actor,
        CommunicationChannel channel, string provider, string sender, string destination,
        CommunicationTestOutcome outcome, string? providerReference, string? diagnostic,
        DateTime? backoffUntilUtc, string action,
        CancellationToken cancellationToken) =>
        transactionalAudit.ExecuteAsync((scope, _) =>
        {
            // Finalize the already-authorized claim even if the operator's authority changed during submission.
            var evidence = new AttemptEvidence(operationId, fingerprint, channel, provider, sender,
                destination, outcome, clock.UtcNow, providerReference, diagnostic, backoffUntilUtc);
            scope.AppendAs(actor, action, AttemptEntity(channel), operationId.ToString(), Describe(evidence), after: evidence);
            return Task.FromResult(evidence.ToResult(replayed: false));
        }, cancellationToken);

    private async Task RequireCurrentAdministratorAsync(AuthorizedUser actor, CancellationToken cancellationToken)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await RequireCurrentAdministratorAsync(db, actor, cancellationToken);
    }

    private static async Task RequireCurrentAdministratorAsync(
        BinTrackerDbContext db, AuthorizedUser actor, CancellationToken cancellationToken)
    {
        if (actor.Role != UserRole.Administrator ||
            !await db.UserAccounts.AsNoTracking().AnyAsync(x => x.Id == actor.UserId && x.IsActive && !x.IsLocked &&
                !x.MustChangePassword && x.Role == UserRole.Administrator &&
                x.AuthorizationRevision == actor.AuthorizationRevision, cancellationToken))
            throw new UnauthorizedAccessException("Current persisted Administrator authority is required.");
    }

    private static void RequireReady(CommunicationTestConnectionStatus connection)
    {
        if (!connection.IsConfigured || !connection.IsVerified ||
            string.IsNullOrWhiteSpace(connection.Provider) || string.IsNullOrWhiteSpace(connection.Sender))
            throw new InvalidOperationException(connection.StatusText);
    }

    private static void ValidateChannel(CommunicationChannel channel)
    {
        if (!Enum.IsDefined(channel)) throw new ArgumentException("Communication channel is invalid.");
    }

    private static string ValidateDestination(CommunicationChannel channel, string destination)
    {
        destination = (destination ?? string.Empty).Trim();
        if (destination.Length is 0 or > CommunicationLimits.Destination)
            throw new ArgumentException("A valid test destination is required.");
        if (channel == CommunicationChannel.Email)
        {
            try
            {
                var address = new MailAddress(destination);
                if (!string.Equals(address.Address, destination, StringComparison.OrdinalIgnoreCase))
                    throw new FormatException();
            }
            catch (FormatException)
            {
                throw new ArgumentException("Enter one valid email address.");
            }
        }
        else if (!E164().IsMatch(destination))
        {
            throw new ArgumentException("Enter one mobile number in international E.164 format, for example +61412345678.");
        }
        return destination;
    }

    private static string ConfirmationToken(Guid operationId, AuthorizedUser actor,
        CommunicationTestConnectionStatus connection,
        string destination, string subject, string body) =>
        Fingerprint("confirm", operationId, actor.UserId, actor.AuthorizationRevision,
            connection.Channel, connection.Provider,
            connection.ConfigurationRevision, connection.ConfigurationIdentity,
            connection.Sender, destination, subject, body);

    private static string Fingerprint(params object?[] parts)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var part in parts)
        {
            var bytes = Encoding.UTF8.GetBytes(Convert.ToString(part, CultureInfo.InvariantCulture) ?? "<null>");
            hash.AppendData(BitConverter.GetBytes(bytes.Length));
            hash.AppendData(bytes);
        }
        return Convert.ToHexString(hash.GetHashAndReset());
    }

    private static bool FixedTokenEquals(string left, string right)
    {
        if (left.Length != CommunicationLimits.Fingerprint || right.Length != CommunicationLimits.Fingerprint)
            return false;
        try
        {
            return CryptographicOperations.FixedTimeEquals(Convert.FromHexString(left), Convert.FromHexString(right));
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string? Sanitize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var cleaned = new string(value.Where(c => !char.IsControl(c) || c == ' ').ToArray()).Trim();
        return cleaned.Length <= 300 ? cleaned : cleaned[..300];
    }

    private static AttemptEvidence? DeserializeEvidence(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JsonSerializer.Deserialize<AttemptEvidence>(json); }
        catch (JsonException) { return null; }
    }

    private static string Describe(AttemptEvidence evidence) => evidence.Outcome switch
    {
        CommunicationTestOutcome.Accepted => $"{evidence.Channel} test accepted by {evidence.Provider}; delivery is not claimed.",
        CommunicationTestOutcome.Failed => $"{evidence.Channel} test failed before provider acceptance was established.",
        CommunicationTestOutcome.Uncertain => $"{evidence.Channel} test outcome is uncertain and is held from automatic retry.",
        CommunicationTestOutcome.Submitting => $"{evidence.Channel} test submission started for {evidence.Destination} from {evidence.Sender}.",
        _ => "Communications test operation reserved before provider submission."
    };

    private static string AttemptEntity(CommunicationChannel channel) =>
        channel == CommunicationChannel.Email
            ? "CommunicationEmailTestAttempt"
            : "CommunicationSmsTestAttempt";

    [GeneratedRegex("^\\+[1-9][0-9]{7,14}$", RegexOptions.CultureInvariant)]
    private static partial Regex E164();

    private sealed record AttemptEvidence(
        Guid ClientOperationId,
        string RequestFingerprint,
        CommunicationChannel Channel,
        string Provider,
        string Sender,
        string Destination,
        CommunicationTestOutcome Outcome,
        DateTime UpdatedUtc,
        string? ProviderReference,
        string? Diagnostic,
        DateTime? BackoffUntilUtc)
    {
        internal CommunicationTestResult ToResult(bool replayed) =>
            new(ClientOperationId, Channel, Provider, Sender, Destination, Outcome,
                UpdatedUtc, ProviderReference, Diagnostic, BackoffUntilUtc, replayed);
    }
}
