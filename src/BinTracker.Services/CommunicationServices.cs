using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BinTracker.Core;
using BinTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace BinTracker.Services;

public sealed record CommunicationRunSummary(
    Guid RunId, CommunicationRunKind Kind, CommunicationRunState State,
    DateOnly BusinessDate, long Revision, int MessageCount, int EligibleCount,
    int BlockedCount, int SkippedCount, string InitiatedBy, DateTime UpdatedUtc,
    bool CurrentSnapshotAvailable);

public sealed record CommunicationMessageSummary(
    Guid MessageId, int CustomerId, string CustomerCode, string CustomerName,
    CommunicationChannel Channel, CommunicationEligibilityState Eligibility,
    string? ReasonCode, string Destination, string ContentFingerprint,
    bool HasCurrentlyValidApproval, IReadOnlyList<CommunicationBalanceSnapshot> Balances);

public readonly record struct CommunicationRecordIdentity(Guid RunId, long RunRevision, Guid MessageId);
public enum CommunicationRecordState
{
    ReviewRequired = 0,
    ApprovedForRevision = 1,
    Blocked = 2,
    Held = 3,
    Excluded = 4
}
public sealed record CommunicationHistoryRecord(
    CommunicationRecordIdentity Identity, CommunicationRunKind RunKind, CommunicationRunState RunState,
    DateOnly BusinessDate, DateTime PreparedUtc, int CustomerId, string CustomerCode, string CustomerName,
    CommunicationChannel Channel, CommunicationRecordState State, CommunicationEligibilityState Eligibility,
    string? ReasonCode, string Destination);

public sealed record CommunicationBalanceSnapshot(int ContainerTypeId, string ContainerTypeName, long Quantity);
public sealed record CommunicationPlanChange(
    Guid MessageId, int CustomerId, CommunicationChannel Channel, string ChangeKind,
    string? PreviousReasonCode, string? CurrentReasonCode,
    bool ContentChanged, bool EligibilityChanged);
public sealed record CommunicationRevisionChanges(
    long? PreviousRevision, int AddedCount, int RemovedCount, int ContentChangedCount,
    int EligibilityChangedCount, int UnchangedCount, IReadOnlyList<CommunicationPlanChange> Items);
public sealed record CommunicationRunDetail(
    CommunicationRunSummary Run, IReadOnlyList<CommunicationMessageSummary> Messages,
    CommunicationRevisionChanges Changes);
public sealed record CommunicationPreview(
    Guid RunId, Guid MessageId, long RunRevision, CommunicationRunKind RunKind,
    CommunicationRunState RunState, DateOnly BusinessDate, DateTime PreparedUtc,
    int CustomerId, string CustomerCode, string CustomerName, CommunicationChannel Channel,
    CommunicationEligibilityState Eligibility, string? ReasonCode,
    string Destination, string Subject, string Body,
    string TemplateId, int TemplateVersion, string ContentFingerprint,
    IReadOnlyList<CommunicationBalanceSnapshot> Balances);

public sealed record PrepareCommunicationRunRequest(
    Guid ClientOperationId, CommunicationRunKind Kind, DateOnly BusinessDate,
    string ScopeKey, string CycleKey, int? OneOffCustomerId = null);
public sealed record RefreshCommunicationRunRequest(Guid ClientOperationId, Guid RunId, long ExpectedRevision);
public sealed record ApproveCommunicationRunRequest(
    Guid ClientOperationId, Guid RunId, long ExpectedRevision, CommunicationChannel Channel);
public sealed record CancelCommunicationRunRequest(Guid ClientOperationId, Guid RunId, long ExpectedRevision);
public sealed record CommunicationCommandResult(
    CommunicationCommandResultCode Code, Guid RunId, long Revision, Guid? ApprovalId = null);

public sealed record CommunicationSettingsModel(
    long Revision, CommunicationDefaultChannels DefaultChannels, CommunicationMode Mode,
    DayOfWeek ScheduleDay, TimeOnly ScheduleLocalTime, string TimeZoneId,
    CommunicationEmailProviderKind EmailProvider, CommunicationSmsProviderKind SmsProvider,
    int TemplateSetVersion);
public sealed record CommunicationPermissionModel(
    int UserId, string Username, UserRole Role, bool CanPrepareManual,
    bool CanApproveScheduled, long Revision, long AuthorizationRevision);
public sealed record SaveCommunicationSettingsRequest(
    Guid ClientOperationId, long ExpectedRevision, CommunicationDefaultChannels DefaultChannels,
    CommunicationMode Mode, DayOfWeek ScheduleDay, TimeOnly ScheduleLocalTime,
    string TimeZoneId, CommunicationEmailProviderKind EmailProvider,
    CommunicationSmsProviderKind SmsProvider);
public sealed record SaveCommunicationPermissionRequest(
    Guid ClientOperationId, int UserId, long ExpectedRevision,
    bool CanPrepareManual, bool CanApproveScheduled);
public sealed record NewCustomerCommunicationDefaults(bool AllowEmail, bool AllowSms);

public interface ICommunicationService
{
    Task<IReadOnlyList<CommunicationRunSummary>> GetRunsAsync(CancellationToken cancellationToken = default);
    Task<CommunicationRunDetail> GetRunAsync(Guid runId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CommunicationHistoryRecord>> GetHistoryAsync(
        int? customerId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CommunicationHistoryRecord>> GetNeedsAttentionAsync(
        int? customerId = null, CancellationToken cancellationToken = default);
    Task<CommunicationPreview> GetPreviewAsync(
        CommunicationRecordIdentity identity, CancellationToken cancellationToken = default);
    Task<CommunicationCommandResult> PrepareAsync(PrepareCommunicationRunRequest request, CancellationToken cancellationToken = default);
    Task<CommunicationCommandResult> RefreshAsync(RefreshCommunicationRunRequest request, CancellationToken cancellationToken = default);
    Task<CommunicationCommandResult> ApproveAsync(ApproveCommunicationRunRequest request, CancellationToken cancellationToken = default);
    Task<CommunicationCommandResult> CancelAsync(CancelCommunicationRunRequest request, CancellationToken cancellationToken = default);
}

public interface ICommunicationSettingsService
{
    Task<CommunicationSettingsModel> GetAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CommunicationPermissionModel>> GetPermissionsAsync(CancellationToken cancellationToken = default);
    Task<CommunicationSettingsModel> SaveAsync(SaveCommunicationSettingsRequest request, CancellationToken cancellationToken = default);
    Task<CommunicationPermissionModel> SavePermissionAsync(SaveCommunicationPermissionRequest request, CancellationToken cancellationToken = default);
    Task<NewCustomerCommunicationDefaults> GetNewCustomerDefaultsAsync(CancellationToken cancellationToken = default);
}

internal sealed class CommunicationService(
    IDbContextFactory<BinTrackerDbContext> factory,
    ITransactionalAudit transactionalAudit,
    ICurrentAccountAuthorization authorization,
    ITransactionalOperationalMovementProjectionAuthority projection,
    IBusinessClock clock,
    IUserContext userContext,
    IClientContext clientContext) : ICommunicationService
{
    public async Task<IReadOnlyList<CommunicationRunSummary>> GetRunsAsync(CancellationToken cancellationToken = default)
    {
        await RequireViewerAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var runs = await db.CommunicationRuns.AsNoTracking().OrderByDescending(x => x.UpdatedUtc).ToListAsync(cancellationToken);
        var revisions = await db.CommunicationRunRevisions.AsNoTracking()
            .Where(x => runs.Select(r => r.Id).Contains(x.RunId))
            .ToDictionaryAsync(x => new { x.RunId, x.Revision }, cancellationToken);
        await ValidateMissingCurrentSnapshotsAsync(db, runs, revisions.Keys
            .Select(x => (x.RunId, x.Revision)).ToHashSet(), cancellationToken);
        return runs.Select(run => Summary(run,
            revisions.GetValueOrDefault(new { RunId = run.Id, run.Revision }))).ToArray();
    }

    public async Task<CommunicationRunDetail> GetRunAsync(Guid runId, CancellationToken cancellationToken = default)
    {
        await RequireViewerAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var run = await db.CommunicationRuns.AsNoTracking().SingleAsync(x => x.Id == runId, cancellationToken);
        var revision = await db.CommunicationRunRevisions.AsNoTracking()
            .SingleOrDefaultAsync(x => x.RunId == runId && x.Revision == run.Revision, cancellationToken);
        if (revision is null)
        {
            await ValidateKnownCancelledSnapshotGapAsync(db, run, cancellationToken);
            return new(Summary(run, null), [], new(null, 0, 0, 0, 0, 0, []));
        }
        var messages = await ReadMessagesAsync(db, run, cancellationToken);
        var changes = await ReadChangesAsync(db, run, revision, cancellationToken);
        return new(Summary(run, revision), messages, changes);
    }

    public Task<IReadOnlyList<CommunicationHistoryRecord>> GetHistoryAsync(
        int? customerId = null, CancellationToken cancellationToken = default) =>
        ReadHistoryAsync(customerId, needsAttentionOnly: false, cancellationToken);

    public Task<IReadOnlyList<CommunicationHistoryRecord>> GetNeedsAttentionAsync(
        int? customerId = null, CancellationToken cancellationToken = default) =>
        ReadHistoryAsync(customerId, needsAttentionOnly: true, cancellationToken);

    public async Task<CommunicationPreview> GetPreviewAsync(
        CommunicationRecordIdentity identity, CancellationToken cancellationToken = default)
    {
        await RequireViewerAsync(cancellationToken);
        if (identity.RunId == Guid.Empty || identity.MessageId == Guid.Empty || identity.RunRevision < 1)
            throw new ArgumentException("A complete persisted communication record identity is required.");
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var message = await db.CommunicationMessages.AsNoTracking()
            .SingleAsync(x => x.Id == identity.MessageId && x.RunId == identity.RunId, cancellationToken);
        var run = await db.CommunicationRuns.AsNoTracking()
            .SingleAsync(x => x.Id == identity.RunId, cancellationToken);
        var runRevision = await db.CommunicationRunRevisions.AsNoTracking()
            .SingleAsync(x => x.RunId == identity.RunId && x.Revision == identity.RunRevision, cancellationToken);
        var revision = await db.CommunicationMessageRevisions.AsNoTracking()
            .SingleAsync(x => x.MessageId == identity.MessageId && x.RunRevision == identity.RunRevision, cancellationToken);
        var revisionRows = await (from persistedMessage in db.CommunicationMessages.AsNoTracking()
                                  join persistedRevision in db.CommunicationMessageRevisions.AsNoTracking()
                                      on persistedMessage.Id equals persistedRevision.MessageId
                                  where persistedMessage.RunId == identity.RunId &&
                                        persistedRevision.RunRevision == identity.RunRevision
                                  select persistedRevision).ToListAsync(cancellationToken);
        ValidateRevisionCounts(runRevision, revisionRows);
        var balances = await db.CommunicationMessageBalances.AsNoTracking()
            .Where(x => x.MessageId == identity.MessageId && x.RunRevision == identity.RunRevision)
            .OrderBy(x => x.ContainerTypeName).ThenBy(x => x.ContainerTypeId)
            .Select(x => new CommunicationBalanceSnapshot(x.ContainerTypeId, x.ContainerTypeName, x.Quantity))
            .ToListAsync(cancellationToken);
        return new(run.Id, message.Id, identity.RunRevision, run.Kind, run.State, run.BusinessDate,
            runRevision.PreparedUtc, message.CustomerId, revision.CustomerCode, revision.CustomerName,
            message.Channel, revision.Eligibility, revision.ReasonCode,
            revision.Destination, revision.Subject, revision.Body,
            revision.TemplateId, revision.TemplateVersion, revision.ContentFingerprint, balances);
    }

    public async Task<CommunicationCommandResult> PrepareAsync(
        PrepareCommunicationRunRequest request, CancellationToken cancellationToken = default)
    {
        ValidateOperation(request.ClientOperationId);
        if (!Enum.IsDefined(request.Kind)) throw new ArgumentException("Communication run kind is invalid.");
        if (string.IsNullOrWhiteSpace(request.ScopeKey) || request.ScopeKey.Trim().Length > CommunicationLimits.ScopeKey)
            throw new ArgumentException("Communication scope is invalid.");
        if (string.IsNullOrWhiteSpace(request.CycleKey) || request.CycleKey.Trim().Length > CommunicationLimits.CycleKey)
            throw new ArgumentException("Communication cycle is invalid.");
        if (request.Kind == CommunicationRunKind.OneOff && !request.OneOffCustomerId.HasValue)
            throw new InvalidOperationException("A one-off plan requires a saved customer.");
        if (request.Kind != CommunicationRunKind.OneOff && request.OneOffCustomerId.HasValue)
            throw new ArgumentException("Only one-off runs identify one customer.");

        var actor = await authorization.RequireOperationalAsync(cancellationToken);
        var fingerprint = Fingerprint("prepare", request.Kind, request.BusinessDate, request.ScopeKey.Trim(),
            request.CycleKey.Trim(), request.OneOffCustomerId);
        return await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var replay = await ReplayAsync(scope.Db, request.ClientOperationId, fingerprint, token);
            if (replay is not null) return replay;
            await RequireCommandAsync(scope.Db, actor, request.Kind, CommandPurpose.Prepare, token);

            var run = new CommunicationRun
            {
                Id = Guid.NewGuid(), Kind = request.Kind, State = CommunicationRunState.ReviewRequired,
                BusinessDate = request.BusinessDate, ScopeKey = request.ScopeKey.Trim(),
                CycleKey = request.CycleKey.Trim(), OneOffCustomerId = request.OneOffCustomerId,
                Revision = 1, CreatedUtc = clock.UtcNow, UpdatedUtc = clock.UtcNow,
                InitiatedByUserId = actor.UserId, InitiatedByUsername = actor.Username,
                InitiatedByDisplayName = actor.DisplayName,
                InitiatedByAuthorizationRevision = actor.AuthorizationRevision,
                InitiatedSessionId = userContext.SessionId,
                InitiatedClientInstanceId = clientContext.ClientInstanceId,
                InitiatedDeviceName = clientContext.DeviceName
            };
            scope.Db.CommunicationRuns.Add(run);
            if (request.Kind is CommunicationRunKind.Scheduled or CommunicationRunKind.Automatic)
                scope.Db.CommunicationActiveCycles.Add(new()
                {
                    ScopeKey = run.ScopeKey, RunId = run.Id, CycleKey = run.CycleKey, AcquiredUtc = clock.UtcNow
                });
            await BuildAndPersistRevisionAsync(scope.Db, run, actor, token);
            AddReceipt(scope.Db, request.ClientOperationId, CommunicationCommandKind.Prepare,
                fingerprint, run, null, CommunicationCommandResultCode.Applied, null, actor);
            scope.AppendAs(actor, "COMMUNICATION_RUN_PREPARED", "CommunicationRun", run.Id.ToString(),
                $"{run.Kind} communication run prepared for review.", after: new { run.Kind, run.BusinessDate, run.Revision });
            return new(CommunicationCommandResultCode.Applied, run.Id, run.Revision);
        }, cancellationToken);
    }

    public async Task<CommunicationCommandResult> RefreshAsync(
        RefreshCommunicationRunRequest request, CancellationToken cancellationToken = default)
    {
        ValidateOperation(request.ClientOperationId);
        var actor = await authorization.RequireOperationalAsync(cancellationToken);
        var fingerprint = Fingerprint("refresh", request.RunId, request.ExpectedRevision);
        return await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var replay = await ReplayAsync(scope.Db, request.ClientOperationId, fingerprint, token);
            if (replay is not null) return replay;
            var run = await LoadRunForUpdateAsync(scope.Db, request.RunId, request.ExpectedRevision, token);
            await RequireCommandAsync(scope.Db, actor, run.Kind, CommandPurpose.Prepare, token);
            EnsureOpen(run);
            run.Revision++;
            run.State = CommunicationRunState.ReviewRequired;
            run.UpdatedUtc = clock.UtcNow;
            await BuildAndPersistRevisionAsync(scope.Db, run, actor, token);
            AddReceipt(scope.Db, request.ClientOperationId, CommunicationCommandKind.Refresh,
                fingerprint, run, request.ExpectedRevision, CommunicationCommandResultCode.Applied, null, actor);
            scope.AppendAs(actor, "COMMUNICATION_RUN_REFRESHED", "CommunicationRun", run.Id.ToString(),
                "Communication run list refreshed for review.", after: new { run.Revision });
            return new(CommunicationCommandResultCode.Applied, run.Id, run.Revision);
        }, cancellationToken);
    }

    public async Task<CommunicationCommandResult> ApproveAsync(
        ApproveCommunicationRunRequest request, CancellationToken cancellationToken = default)
    {
        ValidateOperation(request.ClientOperationId);
        if (!Enum.IsDefined(request.Channel)) throw new ArgumentException("Communication channel is invalid.");
        var actor = await authorization.RequireOperationalAsync(cancellationToken);
        var fingerprint = Fingerprint("approve", request.RunId, request.ExpectedRevision, request.Channel);
        return await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var replay = await ReplayAsync(scope.Db, request.ClientOperationId, fingerprint, token);
            if (replay is not null) return replay;
            var run = await LoadRunForUpdateAsync(scope.Db, request.RunId, request.ExpectedRevision, token);
            await RequireCommandAsync(scope.Db, actor, run.Kind, CommandPurpose.Approve, token);
            EnsureOpen(run);

            var current = await scope.Db.CommunicationRunRevisions.AsNoTracking()
                .SingleAsync(x => x.RunId == run.Id && x.Revision == run.Revision, token);
            var candidate = await BuildPlanAsync(scope.Db, run, token);
            if (!FixedFingerprintEquals(current.SourceFingerprint, candidate.SourceFingerprint))
            {
                run.Revision++;
                run.State = CommunicationRunState.ReviewRequired;
                run.UpdatedUtc = clock.UtcNow;
                await PersistPlanAsync(scope.Db, run, actor, candidate, token);
                AddReceipt(scope.Db, request.ClientOperationId, CommunicationCommandKind.Approve,
                    fingerprint, run, request.ExpectedRevision, CommunicationCommandResultCode.ReviewChanged, null, actor);
                scope.AppendAs(actor, "COMMUNICATION_APPROVAL_HELD_CHANGED", "CommunicationRun", run.Id.ToString(),
                    "Approval-time revalidation published changed content for fresh review.", after: new { run.Revision });
                return new(CommunicationCommandResultCode.ReviewChanged, run.Id, run.Revision);
            }

            var messageRevisions = await (from message in scope.Db.CommunicationMessages
                                          join revision in scope.Db.CommunicationMessageRevisions
                                              on message.Id equals revision.MessageId
                                          where message.RunId == run.Id && message.Channel == request.Channel &&
                                                revision.RunRevision == run.Revision &&
                                                revision.Eligibility == CommunicationEligibilityState.Eligible
                                          select new { message.Id, revision.ContentFingerprint })
                .ToListAsync(token);
            if (messageRevisions.Count == 0)
                throw new InvalidOperationException("No eligible messages exist for the selected channel.");
            var approval = new CommunicationApprovalDecision
            {
                Id = Guid.NewGuid(), RunId = run.Id, RunRevision = run.Revision, Channel = request.Channel,
                ClientOperationId = request.ClientOperationId,
                ListFingerprint = Fingerprint(messageRevisions.OrderBy(x => x.Id).Select(x => $"{x.Id:N}:{x.ContentFingerprint}")),
                ApprovedByUserId = actor.UserId, ApprovedByUsername = actor.Username,
                ApprovedByDisplayName = actor.DisplayName,
                ApprovedByAuthorizationRevision = actor.AuthorizationRevision,
                ApprovedSessionId = userContext.SessionId,
                ApprovedClientInstanceId = clientContext.ClientInstanceId,
                ApprovedDeviceName = clientContext.DeviceName, ApprovedUtc = clock.UtcNow
            };
            scope.Db.CommunicationApprovalDecisions.Add(approval);
            scope.Db.CommunicationMessageApprovalBindings.AddRange(messageRevisions.Select(x =>
                new CommunicationMessageApprovalBinding
                {
                    ApprovalId = approval.Id, MessageId = x.Id, ContentFingerprint = x.ContentFingerprint
                }));
            run.State = CommunicationRunState.Approved;
            run.UpdatedUtc = clock.UtcNow;
            AddReceipt(scope.Db, request.ClientOperationId, CommunicationCommandKind.Approve,
                fingerprint, run, request.ExpectedRevision, CommunicationCommandResultCode.Applied, approval.Id, actor);
            scope.AppendAs(actor, "COMMUNICATION_CHANNEL_APPROVED", "CommunicationRun", run.Id.ToString(),
                $"{request.Channel} content approved for {messageRevisions.Count} message(s).",
                after: new { approval.Id, request.Channel, run.Revision, MessageCount = messageRevisions.Count });
            return new(CommunicationCommandResultCode.Applied, run.Id, run.Revision, approval.Id);
        }, cancellationToken);
    }

    public async Task<CommunicationCommandResult> CancelAsync(
        CancelCommunicationRunRequest request, CancellationToken cancellationToken = default)
    {
        ValidateOperation(request.ClientOperationId);
        var actor = await authorization.RequireOperationalAsync(cancellationToken);
        var fingerprint = Fingerprint("cancel", request.RunId, request.ExpectedRevision);
        return await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            var replay = await ReplayAsync(scope.Db, request.ClientOperationId, fingerprint, token);
            if (replay is not null) return replay;
            var run = await LoadRunForUpdateAsync(scope.Db, request.RunId, request.ExpectedRevision, token);
            await RequireCommandAsync(scope.Db, actor, run.Kind, CommandPurpose.Cancel, token);
            EnsureOpen(run);
            await CopyPersistedPlanRevisionAsync(scope.Db, run.Id, run.Revision, run.Revision + 1, token);
            run.Revision++;
            run.State = CommunicationRunState.Cancelled;
            run.CancelledByUserId = actor.UserId;
            run.CancelledByUsername = actor.Username;
            run.CancelledByAuthorizationRevision = actor.AuthorizationRevision;
            run.CancelledUtc = clock.UtcNow;
            run.UpdatedUtc = clock.UtcNow;
            var lease = await scope.Db.CommunicationActiveCycles.SingleOrDefaultAsync(x => x.RunId == run.Id, token);
            if (lease is not null) scope.Db.CommunicationActiveCycles.Remove(lease);
            AddReceipt(scope.Db, request.ClientOperationId, CommunicationCommandKind.Cancel,
                fingerprint, run, request.ExpectedRevision, CommunicationCommandResultCode.Applied, null, actor);
            scope.AppendAs(actor, "COMMUNICATION_RUN_CANCELLED", "CommunicationRun", run.Id.ToString(),
                "Communication run cancelled; no provider submission occurred.", after: new { run.Revision });
            return new(CommunicationCommandResultCode.Applied, run.Id, run.Revision);
        }, cancellationToken);
    }

    private static async Task CopyPersistedPlanRevisionAsync(BinTrackerDbContext db, Guid runId,
        long sourceRevision, long targetRevision, CancellationToken token)
    {
        var source = await db.CommunicationRunRevisions.AsNoTracking()
            .SingleAsync(x => x.RunId == runId && x.Revision == sourceRevision, token);
        var messageIds = await db.CommunicationMessages.AsNoTracking()
            .Where(x => x.RunId == runId)
            .Select(x => x.Id)
            .ToListAsync(token);
        var messages = await db.CommunicationMessageRevisions.AsNoTracking()
            .Where(x => messageIds.Contains(x.MessageId) && x.RunRevision == sourceRevision)
            .ToListAsync(token);
        var balances = await db.CommunicationMessageBalances.AsNoTracking()
            .Where(x => messageIds.Contains(x.MessageId) && x.RunRevision == sourceRevision)
            .ToListAsync(token);

        db.CommunicationRunRevisions.Add(new()
        {
            RunId = source.RunId, Revision = targetRevision, PreparedUtc = source.PreparedUtc,
            PreparedByUserId = source.PreparedByUserId, PreparedByUsername = source.PreparedByUsername,
            PreparedByDisplayName = source.PreparedByDisplayName,
            PreparedByAuthorizationRevision = source.PreparedByAuthorizationRevision,
            PreparedSessionId = source.PreparedSessionId,
            PreparedClientInstanceId = source.PreparedClientInstanceId,
            PreparedDeviceName = source.PreparedDeviceName,
            SettingsRevision = source.SettingsRevision, TemplateSetVersion = source.TemplateSetVersion,
            SourceFingerprint = source.SourceFingerprint, MessageCount = source.MessageCount,
            EligibleCount = source.EligibleCount, BlockedCount = source.BlockedCount,
            SkippedCount = source.SkippedCount
        });
        db.CommunicationMessageRevisions.AddRange(messages.Select(message => new CommunicationMessageRevision
        {
            MessageId = message.MessageId, RunRevision = targetRevision,
            Eligibility = message.Eligibility, ReasonCode = message.ReasonCode,
            CustomerRevision = message.CustomerRevision, CustomerCode = message.CustomerCode,
            CustomerName = message.CustomerName, CustomerType = message.CustomerType,
            CustomerIsActive = message.CustomerIsActive, Destination = message.Destination,
            Subject = message.Subject, Body = message.Body, TemplateId = message.TemplateId,
            TemplateVersion = message.TemplateVersion, ContentFingerprint = message.ContentFingerprint
        }));
        db.CommunicationMessageBalances.AddRange(balances.Select(balance => new CommunicationMessageBalance
        {
            MessageId = balance.MessageId, RunRevision = targetRevision,
            ContainerTypeId = balance.ContainerTypeId, ContainerTypeName = balance.ContainerTypeName,
            Quantity = balance.Quantity
        }));
    }

    private async Task BuildAndPersistRevisionAsync(BinTrackerDbContext db, CommunicationRun run,
        AuthorizedUser actor, CancellationToken token) =>
        await PersistPlanAsync(db, run, actor, await BuildPlanAsync(db, run, token), token);

    private async Task<PlannedRun> BuildPlanAsync(BinTrackerDbContext db, CommunicationRun run, CancellationToken token)
    {
        var settings = await db.CommunicationSettings.AsNoTracking().SingleAsync(x => x.Id == 1, token);
        var customerQuery = db.Customers.AsNoTracking();
        if (run.OneOffCustomerId.HasValue) customerQuery = customerQuery.Where(x => x.Id == run.OneOffCustomerId.Value);
        var customers = await customerQuery.OrderBy(x => x.CustomerCode).ThenBy(x => x.Id).ToListAsync(token);
        if (run.OneOffCustomerId.HasValue && customers.Count != 1)
            throw new InvalidOperationException("The saved one-off customer no longer exists.");
        var projected = await projection.QueryInTransactionAsync(db,
            OperationalMovementProjectionScope.PositionAsOf(run.BusinessDate), token);
        var containers = await db.ContainerTypes.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, token);
        var byCustomer = projected.Positions.GroupBy(x => x.CustomerId).ToDictionary(x => x.Key,
            x => x.Where(p => p.Quantity != 0).OrderBy(p => containers.GetValueOrDefault(p.ContainerTypeId, string.Empty), StringComparer.Ordinal)
                .ThenBy(p => p.ContainerTypeId).ToArray());
        var existing = await db.CommunicationMessages.Where(x => x.RunId == run.Id)
            .ToDictionaryAsync(x => (x.CustomerId, x.Channel), token);
        var messages = new List<PlannedMessage>();
        foreach (var customer in customers)
        foreach (var channel in new[] { CommunicationChannel.Email, CommunicationChannel.Sms })
        {
            if (!existing.TryGetValue((customer.Id, channel), out var message))
            {
                message = new() { Id = Guid.NewGuid(), RunId = run.Id, CustomerId = customer.Id, Channel = channel };
                db.CommunicationMessages.Add(message);
                existing.Add((customer.Id, channel), message);
            }
            var balances = byCustomer.GetValueOrDefault(customer.Id) ?? [];
            var eligibility = Eligibility(customer, channel, run.Kind, settings, balances);
            var template = channel == CommunicationChannel.Email ? "draft-email-v1" :
                customer.IsActive ? "draft-sms-active-v1" : "draft-sms-inactive-v1";
            var destination = channel == CommunicationChannel.Email ? customer.Email?.Trim() ?? string.Empty : customer.MobileNumber?.Trim() ?? string.Empty;
            var subject = channel == CommunicationChannel.Email ? "DRAFT / TEST - BinTracker outstanding containers" : string.Empty;
            var body = RenderDraft(customer, channel, balances, containers);
            var content = Fingerprint(customer.Id, channel, destination,
                settings.TemplateSetVersion, template, subject, body,
                balances.Select(x => $"{x.ContainerTypeId}:{x.Quantity.ToString(CultureInfo.InvariantCulture)}"));
            messages.Add(new(message, customer, eligibility.State, eligibility.Reason, destination,
                subject, body, template, settings.TemplateSetVersion, content,
                balances.Select(x => new CommunicationBalanceSnapshot(x.ContainerTypeId,
                    containers.GetValueOrDefault(x.ContainerTypeId, $"Container #{x.ContainerTypeId}"), x.Quantity)).ToArray()));
        }
        var source = Fingerprint(messages.OrderBy(x => x.Message.Id).Select(x =>
            $"{x.Message.Id:N}:{(int)x.Eligibility}:{x.ReasonCode}:{x.ContentFingerprint}"));
        return new(settings, messages, source);
    }

    private async Task PersistPlanAsync(BinTrackerDbContext db, CommunicationRun run, AuthorizedUser actor,
        PlannedRun plan, CancellationToken token)
    {
        db.CommunicationRunRevisions.Add(new()
        {
            RunId = run.Id, Revision = run.Revision, PreparedUtc = clock.UtcNow,
            PreparedByUserId = actor.UserId, PreparedByUsername = actor.Username,
            PreparedByDisplayName = actor.DisplayName,
            PreparedByAuthorizationRevision = actor.AuthorizationRevision,
            PreparedSessionId = userContext.SessionId,
            PreparedClientInstanceId = clientContext.ClientInstanceId,
            PreparedDeviceName = clientContext.DeviceName,
            SettingsRevision = plan.Settings.Revision,
            TemplateSetVersion = plan.Settings.TemplateSetVersion,
            SourceFingerprint = plan.SourceFingerprint,
            MessageCount = plan.Messages.Count,
            EligibleCount = plan.Messages.Count(x => x.Eligibility == CommunicationEligibilityState.Eligible),
            BlockedCount = plan.Messages.Count(x => x.Eligibility == CommunicationEligibilityState.Blocked),
            SkippedCount = plan.Messages.Count(x => x.Eligibility == CommunicationEligibilityState.Skipped)
        });
        foreach (var planned in plan.Messages)
        {
            db.CommunicationMessageRevisions.Add(new()
            {
                MessageId = planned.Message.Id, RunRevision = run.Revision,
                Eligibility = planned.Eligibility, ReasonCode = planned.ReasonCode,
                CustomerRevision = planned.Customer.Revision,
                CustomerCode = planned.Customer.CustomerCode ?? string.Empty,
                CustomerName = planned.Customer.Name, CustomerType = planned.Customer.CustomerType,
                CustomerIsActive = planned.Customer.IsActive, Destination = planned.Destination,
                Subject = planned.Subject, Body = planned.Body, TemplateId = planned.TemplateId,
                TemplateVersion = planned.TemplateVersion, ContentFingerprint = planned.ContentFingerprint
            });
            db.CommunicationMessageBalances.AddRange(planned.Balances.Select(balance => new CommunicationMessageBalance
            {
                MessageId = planned.Message.Id, RunRevision = run.Revision,
                ContainerTypeId = balance.ContainerTypeId, ContainerTypeName = balance.ContainerTypeName,
                Quantity = balance.Quantity
            }));
        }
        await Task.CompletedTask;
    }

    private async Task<IReadOnlyList<CommunicationHistoryRecord>> ReadHistoryAsync(
        int? customerId, bool needsAttentionOnly, CancellationToken token)
    {
        await RequireViewerAsync(token);
        if (customerId is <= 0) throw new ArgumentOutOfRangeException(nameof(customerId));

        await using var db = await factory.CreateDbContextAsync(token);
        var runs = await db.CommunicationRuns.AsNoTracking().ToDictionaryAsync(x => x.Id, token);
        var runRevisions = await db.CommunicationRunRevisions.AsNoTracking().ToListAsync(token);
        var messages = await db.CommunicationMessages.AsNoTracking().ToDictionaryAsync(x => x.Id, token);
        var messageRevisions = await db.CommunicationMessageRevisions.AsNoTracking().ToListAsync(token);
        var approvals = await db.CommunicationApprovalDecisions.AsNoTracking().ToListAsync(token);
        var approvalBindings = await db.CommunicationMessageApprovalBindings.AsNoTracking().ToListAsync(token);

        await ValidateMissingCurrentSnapshotsAsync(db, runs.Values.ToArray(), runRevisions
            .Select(x => (x.RunId, x.Revision)).ToHashSet(), token);

        var revisionsByRun = runRevisions.ToDictionary(x => (x.RunId, x.Revision));
        foreach (var runRevision in runRevisions)
        {
            if (!runs.ContainsKey(runRevision.RunId))
                throw new InvalidOperationException("A communication revision references a missing run.");
            var persisted = messageRevisions
                .Where(x => messages.TryGetValue(x.MessageId, out var message) &&
                            message.RunId == runRevision.RunId && x.RunRevision == runRevision.Revision)
                .ToArray();
            ValidateRevisionCounts(runRevision, persisted);
        }

        foreach (var revision in messageRevisions)
        {
            var message = messages[revision.MessageId];
            if (!runs.ContainsKey(message.RunId) || !revisionsByRun.ContainsKey((message.RunId, revision.RunRevision)))
                throw new InvalidOperationException("A communication message revision is not owned by its persisted run revision.");
        }

        var approvalsById = approvals.ToDictionary(x => x.Id);
        if (approvalBindings.Any(x => !approvalsById.ContainsKey(x.ApprovalId)))
            throw new InvalidOperationException("A communication approval binding references a missing decision.");

        var approved = new HashSet<(Guid MessageId, long RunRevision, string ContentFingerprint)>();
        foreach (var approval in approvals)
        {
            if (!Enum.IsDefined(approval.Channel) ||
                !revisionsByRun.ContainsKey((approval.RunId, approval.RunRevision)))
                throw new InvalidOperationException("A communication approval is not owned by its persisted run revision.");

            var expected = messageRevisions
                .Where(revision => revision.RunRevision == approval.RunRevision &&
                    messages.TryGetValue(revision.MessageId, out var message) &&
                    message.RunId == approval.RunId && message.Channel == approval.Channel &&
                    revision.Eligibility == CommunicationEligibilityState.Eligible)
                .Select(revision => (revision.MessageId, revision.ContentFingerprint))
                .ToArray();
            var bindings = approvalBindings.Where(x => x.ApprovalId == approval.Id).ToArray();
            if (expected.Length == 0 || bindings.Length != expected.Length)
                throw new InvalidOperationException("A communication approval has incomplete message bindings.");

            var expectedByMessage = expected.ToDictionary(x => x.MessageId, x => x.ContentFingerprint);
            foreach (var binding in bindings)
            {
                if (!messages.TryGetValue(binding.MessageId, out var message) ||
                    message.RunId != approval.RunId || message.Channel != approval.Channel ||
                    !expectedByMessage.TryGetValue(binding.MessageId, out var contentFingerprint) ||
                    !StoredFingerprintEquals(contentFingerprint, binding.ContentFingerprint))
                {
                    throw new InvalidOperationException(
                        "A communication approval binding does not match its persisted channel revision.");
                }
            }

            var expectedListFingerprint = Fingerprint(expected.OrderBy(x => x.MessageId)
                .Select(x => $"{x.MessageId:N}:{x.ContentFingerprint}"));
            if (!StoredFingerprintEquals(expectedListFingerprint, approval.ListFingerprint))
                throw new InvalidOperationException("A communication approval list fingerprint is inconsistent.");

            foreach (var binding in bindings)
                approved.Add((binding.MessageId, approval.RunRevision, binding.ContentFingerprint));
        }

        var records = messageRevisions
            .Where(revision => !customerId.HasValue || messages[revision.MessageId].CustomerId == customerId.Value)
            .Select(revision =>
        {
            var message = messages[revision.MessageId];
            var run = runs[message.RunId];
            var runRevision = revisionsByRun[(message.RunId, revision.RunRevision)];
            var wasApproved = approved.Contains((message.Id, revision.RunRevision, revision.ContentFingerprint));
            var state = revision.Eligibility switch
            {
                CommunicationEligibilityState.Eligible when wasApproved => CommunicationRecordState.ApprovedForRevision,
                CommunicationEligibilityState.Eligible => CommunicationRecordState.ReviewRequired,
                CommunicationEligibilityState.Blocked => CommunicationRecordState.Blocked,
                CommunicationEligibilityState.Held => CommunicationRecordState.Held,
                CommunicationEligibilityState.Skipped => CommunicationRecordState.Excluded,
                _ => throw new InvalidOperationException("A persisted communication eligibility state is invalid.")
            };
            return new CommunicationHistoryRecord(
                new(run.Id, revision.RunRevision, message.Id), run.Kind, run.State, run.BusinessDate,
                runRevision.PreparedUtc, message.CustomerId, revision.CustomerCode, revision.CustomerName,
                message.Channel, state, revision.Eligibility, revision.ReasonCode, revision.Destination);
        });

        if (needsAttentionOnly)
            records = records.Where(x => x.Eligibility is
                CommunicationEligibilityState.Blocked or CommunicationEligibilityState.Held);

        // Default operational order is newest persisted preparation first. Equal timestamps are
        // resolved by business/revision context, then customer and channel semantics before stable IDs.
        return records
            .OrderByDescending(x => x.PreparedUtc)
            .ThenByDescending(x => x.BusinessDate)
            .ThenByDescending(x => x.Identity.RunRevision)
            .ThenBy(x => x.CustomerCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.CustomerCode, StringComparer.Ordinal)
            .ThenBy(x => x.CustomerId)
            .ThenBy(x => x.Channel)
            .ThenBy(x => x.Identity.RunId)
            .ThenBy(x => x.Identity.MessageId)
            .ToArray();
    }

    private async Task<IReadOnlyList<CommunicationMessageSummary>> ReadMessagesAsync(
        BinTrackerDbContext db, CommunicationRun run, CancellationToken token)
    {
        var rows = await (from message in db.CommunicationMessages.AsNoTracking()
                          join revision in db.CommunicationMessageRevisions.AsNoTracking()
                              on message.Id equals revision.MessageId
                          where message.RunId == run.Id && revision.RunRevision == run.Revision
                          orderby revision.CustomerCode, message.CustomerId, message.Channel, message.Id
                          select new { Message = message, Revision = revision }).ToListAsync(token);
        var ids = rows.Select(x => x.Message.Id).ToArray();
        var balances = (await db.CommunicationMessageBalances.AsNoTracking()
                .Where(x => x.RunRevision == run.Revision).ToListAsync(token))
            .Where(x => ids.Contains(x.MessageId)).ToList();
        var validBindings = await (from binding in db.CommunicationMessageApprovalBindings.AsNoTracking()
                                   join approval in db.CommunicationApprovalDecisions.AsNoTracking()
                                       on binding.ApprovalId equals approval.Id
                                   join account in db.UserAccounts.AsNoTracking()
                                       on approval.ApprovedByUserId equals account.Id
                                   join permission in db.CommunicationUserPermissions.AsNoTracking()
                                       on account.Id equals permission.UserId into permissions
                                   from permission in permissions.DefaultIfEmpty()
                                   where approval.RunId == run.Id &&
                                         account.IsActive && !account.IsLocked &&
                                         account.AuthorizationRevision == approval.ApprovedByAuthorizationRevision &&
                                         (account.Role == UserRole.Administrator ||
                                          (account.Role == UserRole.Operator && permission != null &&
                                           (run.Kind == CommunicationRunKind.Scheduled
                                               ? permission.CanApproveScheduled
                                               : permission.CanPrepareManual)))
                                   select new { binding.MessageId, binding.ContentFingerprint })
            .ToListAsync(token);
        return rows.Select(row => new CommunicationMessageSummary(
            row.Message.Id, row.Message.CustomerId, row.Revision.CustomerCode, row.Revision.CustomerName,
            row.Message.Channel, row.Revision.Eligibility, row.Revision.ReasonCode, row.Revision.Destination,
            row.Revision.ContentFingerprint,
            validBindings.Any(x => x.MessageId == row.Message.Id && x.ContentFingerprint == row.Revision.ContentFingerprint),
            balances.Where(x => x.MessageId == row.Message.Id).OrderBy(x => x.ContainerTypeName)
                .Select(x => new CommunicationBalanceSnapshot(x.ContainerTypeId, x.ContainerTypeName, x.Quantity)).ToArray())).ToArray();
    }

    private static async Task<CommunicationRevisionChanges> ReadChangesAsync(
        BinTrackerDbContext db, CommunicationRun run, CommunicationRunRevision currentRevision,
        CancellationToken token)
    {
        var current = await (from message in db.CommunicationMessages.AsNoTracking()
                             join revision in db.CommunicationMessageRevisions.AsNoTracking()
                                 on message.Id equals revision.MessageId
                             where message.RunId == run.Id && revision.RunRevision == run.Revision
                             select new { Message = message, Revision = revision })
            .ToDictionaryAsync(x => x.Message.Id, token);
        ValidateRevisionCounts(currentRevision, current.Values.Select(x => x.Revision));
        if (run.Revision == 1)
        {
            var initial = current.Values.OrderBy(x => x.Revision.CustomerCode, StringComparer.Ordinal)
                .ThenBy(x => x.Message.CustomerId).ThenBy(x => x.Message.Channel).ThenBy(x => x.Message.Id)
                .Select(x => new CommunicationPlanChange(x.Message.Id, x.Message.CustomerId, x.Message.Channel,
                    "ADDED", null, x.Revision.ReasonCode, false, false)).ToArray();
            return new(null, initial.Length, 0, 0, 0, 0, initial);
        }

        var previousRevision = run.Revision - 1;
        var previousRevisionRow = await db.CommunicationRunRevisions.AsNoTracking()
            .SingleAsync(x => x.RunId == run.Id && x.Revision == previousRevision, token);
        var previous = await (from message in db.CommunicationMessages.AsNoTracking()
                              join revision in db.CommunicationMessageRevisions.AsNoTracking()
                                  on message.Id equals revision.MessageId
                              where message.RunId == run.Id && revision.RunRevision == previousRevision
                              select new { Message = message, Revision = revision })
            .ToDictionaryAsync(x => x.Message.Id, token);
        ValidateRevisionCounts(previousRevisionRow, previous.Values.Select(x => x.Revision));
        var items = new List<CommunicationPlanChange>();
        var unchanged = 0;
        var orderedIds = current.Keys.Union(previous.Keys)
            .OrderBy(id => current.GetValueOrDefault(id)?.Revision.CustomerCode ?? previous[id].Revision.CustomerCode,
                StringComparer.Ordinal)
            .ThenBy(id => current.GetValueOrDefault(id)?.Message.CustomerId ?? previous[id].Message.CustomerId)
            .ThenBy(id => current.GetValueOrDefault(id)?.Message.Channel ?? previous[id].Message.Channel)
            .ThenBy(id => id);
        foreach (var id in orderedIds)
        {
            var hasCurrent = current.TryGetValue(id, out var currentRow);
            var hasPrevious = previous.TryGetValue(id, out var previousRow);
            if (!hasPrevious)
                items.Add(new(id, currentRow!.Message.CustomerId, currentRow.Message.Channel,
                    "ADDED", null, currentRow.Revision.ReasonCode, false, false));
            else if (!hasCurrent)
                items.Add(new(id, previousRow!.Message.CustomerId, previousRow.Message.Channel,
                    "REMOVED", previousRow.Revision.ReasonCode, null, false, false));
            else
            {
                var eligibilityChanged = currentRow!.Revision.Eligibility != previousRow!.Revision.Eligibility ||
                    !string.Equals(currentRow.Revision.ReasonCode, previousRow.Revision.ReasonCode, StringComparison.Ordinal);
                var contentChanged = !FixedFingerprintEquals(
                    currentRow.Revision.ContentFingerprint, previousRow.Revision.ContentFingerprint);
                if (eligibilityChanged || contentChanged)
                {
                    var kind = eligibilityChanged && contentChanged ? "CONTENT_AND_ELIGIBILITY_CHANGED" :
                        eligibilityChanged ? "ELIGIBILITY_CHANGED" : "CONTENT_CHANGED";
                    items.Add(new(id, currentRow.Message.CustomerId, currentRow.Message.Channel,
                        kind, previousRow.Revision.ReasonCode, currentRow.Revision.ReasonCode,
                        contentChanged, eligibilityChanged));
                }
                else
                    unchanged++;
            }
        }
        return new(previousRevision,
            items.Count(x => x.ChangeKind == "ADDED"), items.Count(x => x.ChangeKind == "REMOVED"),
            items.Count(x => x.ContentChanged), items.Count(x => x.EligibilityChanged),
            unchanged, items);
    }

    private static void ValidateRevisionCounts(
        CommunicationRunRevision revision, IEnumerable<CommunicationMessageRevision> messages)
    {
        var rows = messages.ToArray();
        var eligible = rows.Count(x => x.Eligibility == CommunicationEligibilityState.Eligible);
        var blocked = rows.Count(x => x.Eligibility == CommunicationEligibilityState.Blocked);
        var skipped = rows.Count(x => x.Eligibility == CommunicationEligibilityState.Skipped);
        var held = rows.Count(x => x.Eligibility == CommunicationEligibilityState.Held);
        if (rows.Length != revision.MessageCount || eligible != revision.EligibleCount ||
            blocked != revision.BlockedCount || skipped != revision.SkippedCount ||
            rows.Length != eligible + blocked + skipped + held)
            throw new InvalidOperationException("Persisted communication revision counts are incomplete or inconsistent.");
    }

    private static bool StoredFingerprintEquals(string left, string right)
    {
        try { return FixedFingerprintEquals(left, right); }
        catch (FormatException) { return false; }
    }

    private async Task RequireViewerAsync(CancellationToken token) =>
        _ = await authorization.RequireAnyRoleAsync([UserRole.Administrator, UserRole.Operator], token);

    private static async Task ValidateMissingCurrentSnapshotsAsync(
        BinTrackerDbContext db,
        IReadOnlyCollection<CommunicationRun> runs,
        IReadOnlySet<(Guid RunId, long Revision)> availableRevisions,
        CancellationToken token)
    {
        var missing = runs
            .Where(run => !availableRevisions.Contains((run.Id, run.Revision)))
            .ToArray();
        if (missing.Length == 0) return;
        if (missing.Length != 1)
            throw new InvalidOperationException("A communication run references a missing persisted revision.");
        await ValidateKnownCancelledSnapshotGapAsync(db, missing[0], token);
    }

    private static async Task ValidateKnownCancelledSnapshotGapAsync(
        BinTrackerDbContext db,
        CommunicationRun run,
        CancellationToken token)
    {
        const string invalidEvidence =
            "A communication run references an unexplained or conflicting missing persisted revision.";
        if (run.State != CommunicationRunState.Cancelled || run.Revision != 3 ||
            !run.CancelledByUserId.HasValue || string.IsNullOrEmpty(run.CancelledByUsername) ||
            !run.CancelledByAuthorizationRevision.HasValue || !run.CancelledUtc.HasValue ||
            run.CancelledUtc > run.UpdatedUtc)
            throw new InvalidOperationException(invalidEvidence);

        var revisions = await db.CommunicationRunRevisions.AsNoTracking()
            .Where(x => x.RunId == run.Id).OrderBy(x => x.Revision).ToListAsync(token);
        if (revisions.Count != 2 || revisions[0].Revision != 1 || revisions[1].Revision != 2)
            throw new InvalidOperationException(invalidEvidence);

        var messageIds = await db.CommunicationMessages.AsNoTracking()
            .Where(x => x.RunId == run.Id).Select(x => x.Id).ToListAsync(token);
        foreach (var revision in revisions)
        {
            var rows = await (from message in db.CommunicationMessages.AsNoTracking()
                              join value in db.CommunicationMessageRevisions.AsNoTracking()
                                  on message.Id equals value.MessageId
                              where message.RunId == run.Id && value.RunRevision == revision.Revision
                              select new { Message = message, Revision = value }).ToListAsync(token);
            try { ValidateRevisionCounts(revision, rows.Select(x => x.Revision)); }
            catch (InvalidOperationException) { throw new InvalidOperationException(invalidEvidence); }

            var fingerprint = Fingerprint(rows.OrderBy(x => x.Message.Id).Select(x =>
                $"{x.Message.Id:N}:{(int)x.Revision.Eligibility}:" +
                $"{x.Revision.ReasonCode}:{x.Revision.ContentFingerprint}"));
            if (!StoredFingerprintEquals(fingerprint, revision.SourceFingerprint))
                throw new InvalidOperationException(invalidEvidence);
        }

        if (await db.CommunicationMessageRevisions.AsNoTracking().AnyAsync(x =>
                messageIds.Contains(x.MessageId) && x.RunRevision == run.Revision, token) ||
            await db.CommunicationMessageBalances.AsNoTracking().AnyAsync(x =>
                messageIds.Contains(x.MessageId) && x.RunRevision == run.Revision, token) ||
            await db.CommunicationApprovalDecisions.AsNoTracking().AnyAsync(x =>
                x.RunId == run.Id && x.RunRevision == run.Revision, token) ||
            await db.CommunicationActiveCycles.AsNoTracking().AnyAsync(x => x.RunId == run.Id, token) ||
            await db.CommunicationAttempts.AsNoTracking().AnyAsync(x => messageIds.Contains(x.MessageId), token) ||
            await db.AuditEvents.AsNoTracking().AnyAsync(x =>
                x.Action == "COMMUNICATION_CANCELLED_SNAPSHOT_RECOVERED" &&
                x.EntityType == "CommunicationRun" && x.EntityId == run.Id.ToString(), token))
            throw new InvalidOperationException(invalidEvidence);

        await ValidateHistoricalApprovalEvidenceAsync(db, run, revisions
            .Select(x => x.Revision).ToHashSet(), token);

        var receipts = await db.CommunicationCommandReceipts.AsNoTracking()
            .Where(x => x.RunId == run.Id && x.ResultRevision == run.Revision).ToListAsync(token);
        var receipt = receipts.Count == 1 ? receipts[0] : null;
        if (receipt is null || receipt.Kind != CommunicationCommandKind.Cancel ||
            receipt.ExpectedRevision != 2 || receipt.ResultCode != CommunicationCommandResultCode.Applied ||
            receipt.ResultApprovalId.HasValue || receipt.ResultPayload is not null ||
            !StoredFingerprintEquals(Fingerprint("cancel", run.Id, 2L), receipt.RequestFingerprint) ||
            receipt.ActorUserId != run.CancelledByUserId ||
            !string.Equals(receipt.ActorUsername, run.CancelledByUsername, StringComparison.Ordinal) ||
            receipt.ActorAuthorizationRevision != run.CancelledByAuthorizationRevision ||
            receipt.CreatedUtc != run.UpdatedUtc)
            throw new InvalidOperationException(invalidEvidence);

        var auditCandidates = await db.AuditEvents.AsNoTracking()
            .Where(x => x.Action == "COMMUNICATION_RUN_CANCELLED" &&
                        x.EntityType == "CommunicationRun" && x.Succeeded)
            .ToListAsync(token);
        var audits = auditCandidates.Where(x =>
                Guid.TryParse(x.EntityId, out var id) && id == run.Id &&
                ReadAuditRevision(x.AfterValues) == run.Revision)
            .ToArray();
        if (audits.Length != 1 || audits[0].UserId != run.CancelledByUserId ||
            !string.Equals(audits[0].Username, run.CancelledByUsername, StringComparison.Ordinal) ||
            audits[0].TimestampUtc < run.UpdatedUtc)
            throw new InvalidOperationException(invalidEvidence);
    }

    private static async Task ValidateHistoricalApprovalEvidenceAsync(
        BinTrackerDbContext db,
        CommunicationRun run,
        IReadOnlySet<long> availableRevisions,
        CancellationToken token)
    {
        const string invalidEvidence =
            "A communication run references an unexplained or conflicting missing persisted revision.";
        var approvals = await db.CommunicationApprovalDecisions.AsNoTracking()
            .Where(x => x.RunId == run.Id).ToListAsync(token);
        foreach (var approval in approvals)
        {
            if (!Enum.IsDefined(approval.Channel) || !availableRevisions.Contains(approval.RunRevision))
                throw new InvalidOperationException(invalidEvidence);
            var expected = await (from message in db.CommunicationMessages.AsNoTracking()
                                  join revision in db.CommunicationMessageRevisions.AsNoTracking()
                                      on message.Id equals revision.MessageId
                                  where message.RunId == run.Id &&
                                        revision.RunRevision == approval.RunRevision &&
                                        message.Channel == approval.Channel &&
                                        revision.Eligibility == CommunicationEligibilityState.Eligible
                                  orderby message.Id
                                  select new { message.Id, revision.ContentFingerprint })
                .ToListAsync(token);
            var bindings = await db.CommunicationMessageApprovalBindings.AsNoTracking()
                .Where(x => x.ApprovalId == approval.Id).OrderBy(x => x.MessageId).ToListAsync(token);
            if (expected.Count == 0 || expected.Count != bindings.Count ||
                !StoredFingerprintEquals(Fingerprint(expected.Select(x =>
                    $"{x.Id:N}:{x.ContentFingerprint}")), approval.ListFingerprint))
                throw new InvalidOperationException(invalidEvidence);
            for (var index = 0; index < expected.Count; index++)
            {
                if (expected[index].Id != bindings[index].MessageId ||
                    !StoredFingerprintEquals(expected[index].ContentFingerprint,
                        bindings[index].ContentFingerprint))
                    throw new InvalidOperationException(invalidEvidence);
            }
        }
    }

    private static long? ReadAuditRevision(string? values)
    {
        if (string.IsNullOrWhiteSpace(values)) return null;
        try
        {
            using var document = JsonDocument.Parse(values);
            return document.RootElement.TryGetProperty("Revision", out var revision) &&
                   revision.TryGetInt64(out var value) ? value : null;
        }
        catch (JsonException) { return null; }
    }

    private static async Task RequireCommandAsync(BinTrackerDbContext db, AuthorizedUser actor,
        CommunicationRunKind kind, CommandPurpose purpose, CancellationToken token)
    {
        var account = await db.UserAccounts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == actor.UserId, token);
        if (account is null || !account.IsActive || account.IsLocked || account.MustChangePassword ||
            account.Role != actor.Role || account.AuthorizationRevision != actor.AuthorizationRevision)
            throw new UnauthorizedAccessException("The current account authorization changed. Sign in again.");
        if (account.Role == UserRole.Administrator) return;
        if (account.Role != UserRole.Operator) throw new UnauthorizedAccessException("Operator or Administrator access is required.");
        var permission = await db.CommunicationUserPermissions.AsNoTracking().SingleOrDefaultAsync(x => x.UserId == actor.UserId, token);
        if (permission is null || permission.Revision < 1)
            throw new UnauthorizedAccessException("Communication permission evidence is missing or invalid.");
        var allowed = purpose switch
        {
            CommandPurpose.Prepare when kind is CommunicationRunKind.Manual or CommunicationRunKind.OneOff => permission.CanPrepareManual,
            CommandPurpose.Approve when kind == CommunicationRunKind.Scheduled => permission.CanApproveScheduled,
            CommandPurpose.Approve when kind is CommunicationRunKind.Manual or CommunicationRunKind.OneOff => permission.CanPrepareManual,
            CommandPurpose.Cancel when kind == CommunicationRunKind.Scheduled => permission.CanApproveScheduled,
            CommandPurpose.Cancel when kind is CommunicationRunKind.Manual or CommunicationRunKind.OneOff => permission.CanPrepareManual,
            _ => false
        };
        if (!allowed) throw new UnauthorizedAccessException("This account does not have the required Communication capability.");
    }

    private static (CommunicationEligibilityState State, string? Reason) Eligibility(
        Customer customer, CommunicationChannel channel, CommunicationRunKind kind,
        CommunicationSettings settings, IReadOnlyList<OperationalMovementPosition> balances)
    {
        if (!balances.Any(x => x.Quantity > 0)) return (CommunicationEligibilityState.Skipped, "NO_POSITIVE_OUTSTANDING");
        if (kind is CommunicationRunKind.Scheduled or CommunicationRunKind.Automatic && customer.ReminderOptOut)
            return (CommunicationEligibilityState.Skipped, "AUTOMATIC_OPT_OUT");
        if (channel == CommunicationChannel.Email && !customer.AllowEmailReminders ||
            channel == CommunicationChannel.Sms && !customer.AllowSmsReminders)
            return (CommunicationEligibilityState.Skipped, "CHANNEL_OPT_OUT");
        if (channel == CommunicationChannel.Email && settings.EmailProvider == CommunicationEmailProviderKind.None ||
            channel == CommunicationChannel.Sms && settings.SmsProvider == CommunicationSmsProviderKind.None)
            return (CommunicationEligibilityState.Blocked, "PROVIDER_SUPPRESSED");
        if (channel == CommunicationChannel.Email && string.IsNullOrWhiteSpace(customer.Email) ||
            channel == CommunicationChannel.Sms && string.IsNullOrWhiteSpace(customer.MobileNumber))
            return (CommunicationEligibilityState.Blocked, "DESTINATION_MISSING");
        return (CommunicationEligibilityState.Eligible, null);
    }

    private static string RenderDraft(Customer customer, CommunicationChannel channel,
        IReadOnlyList<OperationalMovementPosition> balances, IReadOnlyDictionary<int, string> containers)
    {
        if (channel == CommunicationChannel.Sms)
            return customer.IsActive
                ? $"DRAFT / TEST - Sending unavailable. {customer.Name} has outstanding returnable containers."
                : $"DRAFT / TEST - Sending unavailable. Inactive customer {customer.Name} has outstanding returnable containers.";
        var lines = balances.Where(x => x.Quantity > 0)
            .OrderBy(x => containers.GetValueOrDefault(x.ContainerTypeId, string.Empty), StringComparer.Ordinal)
            .ThenBy(x => x.ContainerTypeId)
            .Select(x => $"- {containers.GetValueOrDefault(x.ContainerTypeId, $"Container #{x.ContainerTypeId}")}: {x.Quantity.ToString(CultureInfo.InvariantCulture)}");
        return "DRAFT / TEST CONTENT - SENDING IS UNAVAILABLE\n\n" +
               $"Customer: {customer.Name}\n\nOutstanding containers:\n" + string.Join("\n", lines);
    }

    private static CommunicationRunSummary Summary(CommunicationRun run, CommunicationRunRevision? revision) =>
        new(run.Id, run.Kind, run.State, run.BusinessDate, run.Revision,
            revision?.MessageCount ?? 0, revision?.EligibleCount ?? 0,
            revision?.BlockedCount ?? 0, revision?.SkippedCount ?? 0,
            run.InitiatedByDisplayName, run.UpdatedUtc, revision is not null);

    private static async Task<CommunicationRun> LoadRunForUpdateAsync(BinTrackerDbContext db, Guid id,
        long expectedRevision, CancellationToken token)
    {
        var run = await db.CommunicationRuns.SingleAsync(x => x.Id == id, token);
        if (run.Revision != expectedRevision)
            throw new InvalidOperationException("The communication run changed. Reload and try again.");
        return run;
    }

    private static void EnsureOpen(CommunicationRun run)
    {
        if (run.State is CommunicationRunState.Cancelled or CommunicationRunState.Completed)
            throw new InvalidOperationException("The communication run is already terminal.");
    }

    private static async Task<CommunicationCommandResult?> ReplayAsync(BinTrackerDbContext db,
        Guid operationId, string requestFingerprint, CancellationToken token)
    {
        var receipt = await db.CommunicationCommandReceipts.AsNoTracking()
            .SingleOrDefaultAsync(x => x.ClientOperationId == operationId, token);
        if (receipt is null) return null;
        if (!FixedFingerprintEquals(receipt.RequestFingerprint, requestFingerprint))
            throw new InvalidOperationException("The communication operation ID was reused with changed input.");
        if (!receipt.RunId.HasValue || !receipt.ResultRevision.HasValue)
            throw new InvalidOperationException("The communication command receipt is incomplete.");
        return new(receipt.ResultCode, receipt.RunId.Value, receipt.ResultRevision.Value, receipt.ResultApprovalId);
    }

    private static void AddReceipt(BinTrackerDbContext db, Guid operationId, CommunicationCommandKind kind,
        string requestFingerprint, CommunicationRun run, long? expectedRevision,
        CommunicationCommandResultCode resultCode, Guid? approvalId, AuthorizedUser actor) =>
        db.CommunicationCommandReceipts.Add(new()
        {
            ClientOperationId = operationId, Kind = kind, RequestFingerprint = requestFingerprint,
            RunId = run.Id, ExpectedRevision = expectedRevision, ResultRevision = run.Revision,
            ResultCode = resultCode, ResultApprovalId = approvalId,
            ActorUserId = actor.UserId, ActorUsername = actor.Username,
            ActorAuthorizationRevision = actor.AuthorizationRevision, CreatedUtc = run.UpdatedUtc
        });

    private static void ValidateOperation(Guid id)
    {
        if (id == Guid.Empty) throw new ArgumentException("A non-empty client operation ID is required.");
    }

    private static string Fingerprint(params object?[] parts) => Fingerprint(parts.AsEnumerable());
    private static string Fingerprint(IEnumerable<object?> parts)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var part in parts)
        {
            var value = Convert.ToString(part, CultureInfo.InvariantCulture) ?? "<null>";
            var bytes = Encoding.UTF8.GetBytes(value);
            hash.AppendData(BitConverter.GetBytes(bytes.Length));
            hash.AppendData(bytes);
        }
        return Convert.ToHexString(hash.GetHashAndReset());
    }
    private static bool FixedFingerprintEquals(string left, string right) =>
        left.Length == 64 && right.Length == 64 &&
        CryptographicOperations.FixedTimeEquals(Convert.FromHexString(left), Convert.FromHexString(right));

    private enum CommandPurpose { Prepare, Approve, Cancel }
    private sealed record PlannedRun(CommunicationSettings Settings, IReadOnlyList<PlannedMessage> Messages, string SourceFingerprint);
    private sealed record PlannedMessage(CommunicationMessage Message, Customer Customer,
        CommunicationEligibilityState Eligibility, string? ReasonCode, string Destination,
        string Subject, string Body, string TemplateId, int TemplateVersion, string ContentFingerprint,
        IReadOnlyList<CommunicationBalanceSnapshot> Balances);
}

internal sealed class CommunicationSettingsService(
    IDbContextFactory<BinTrackerDbContext> factory,
    ITransactionalAudit transactionalAudit,
    ICurrentAccountAuthorization authorization,
    IBusinessClock clock) : ICommunicationSettingsService
{
    public async Task<CommunicationSettingsModel> GetAsync(CancellationToken cancellationToken = default)
    {
        await authorization.RequireAnyRoleAsync([UserRole.Administrator, UserRole.Operator], cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return Map(await db.CommunicationSettings.AsNoTracking().SingleAsync(x => x.Id == 1, cancellationToken));
    }

    public async Task<IReadOnlyList<CommunicationPermissionModel>> GetPermissionsAsync(CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await (from user in db.UserAccounts.AsNoTracking()
                      join permission in db.CommunicationUserPermissions.AsNoTracking()
                          on user.Id equals permission.UserId into permissions
                      from permission in permissions.DefaultIfEmpty()
                      orderby user.Username
                      select new CommunicationPermissionModel(user.Id, user.Username, user.Role,
                          permission != null && permission.CanPrepareManual,
                          permission != null && permission.CanApproveScheduled,
                          permission == null ? 0 : permission.Revision,
                          user.AuthorizationRevision)).ToListAsync(cancellationToken);
    }

    public async Task<CommunicationSettingsModel> SaveAsync(
        SaveCommunicationSettingsRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ClientOperationId == Guid.Empty) throw new ArgumentException("A client operation ID is required.");
        if (!Enum.IsDefined(request.DefaultChannels) || !Enum.IsDefined(request.Mode) ||
            !Enum.IsDefined(request.ScheduleDay) || !Enum.IsDefined(request.EmailProvider) ||
            !Enum.IsDefined(request.SmsProvider)) throw new ArgumentException("Communication settings contain an invalid value.");
        var timeZone = request.TimeZoneId.Trim();
        if (timeZone.Length is 0 or > CommunicationLimits.TimeZoneId) throw new ArgumentException("Time zone is invalid.");
        _ = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        var fingerprint = Fingerprint("settings", request.ExpectedRevision, request.DefaultChannels,
            request.Mode, request.ScheduleDay, request.ScheduleLocalTime, timeZone,
            request.EmailProvider, request.SmsProvider);
        return await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            await RequireCurrentActorAsync(scope.Db, actor, token);
            var replay = await ReplayAsync<CommunicationSettingsModel>(scope.Db,
                request.ClientOperationId, CommunicationCommandKind.SaveSettings, fingerprint, token);
            if (replay is not null) return replay;
            var settings = await scope.Db.CommunicationSettings.SingleAsync(x => x.Id == 1, token);
            if (settings.Revision != request.ExpectedRevision) throw new InvalidOperationException("Communication settings changed. Reload and try again.");
            settings.DefaultChannels = request.DefaultChannels; settings.Mode = request.Mode;
            settings.ScheduleDay = request.ScheduleDay; settings.ScheduleLocalTime = request.ScheduleLocalTime;
            settings.TimeZoneId = timeZone; settings.EmailProvider = request.EmailProvider;
            settings.SmsProvider = request.SmsProvider; settings.Revision++; settings.TemplateSetVersion++;
            settings.UpdatedByUserId = actor.UserId; settings.UpdatedByUsername = actor.Username; settings.UpdatedUtc = clock.UtcNow;
            scope.AppendAs(actor, "COMMUNICATION_SETTINGS_CHANGED", "CommunicationSettings", "1",
                "Communication planning settings changed; affected content requires refresh/reapproval.", after: new { settings.Revision, settings.TemplateSetVersion });
            var result = Map(settings);
            AddReceipt(scope.Db, request.ClientOperationId, CommunicationCommandKind.SaveSettings,
                fingerprint, request.ExpectedRevision, result.Revision, result, actor, clock.UtcNow);
            return result;
        }, cancellationToken);
    }

    public async Task<CommunicationPermissionModel> SavePermissionAsync(
        SaveCommunicationPermissionRequest request, CancellationToken cancellationToken = default)
    {
        if (request.ClientOperationId == Guid.Empty) throw new ArgumentException("A client operation ID is required.");
        var actor = await authorization.RequireAdministratorAsync(cancellationToken);
        var fingerprint = Fingerprint("permission", request.UserId, request.ExpectedRevision,
            request.CanPrepareManual, request.CanApproveScheduled);
        return await transactionalAudit.ExecuteAsync(async (scope, token) =>
        {
            await RequireCurrentActorAsync(scope.Db, actor, token);
            var replay = await ReplayAsync<CommunicationPermissionModel>(scope.Db,
                request.ClientOperationId, CommunicationCommandKind.SavePermission, fingerprint, token);
            if (replay is not null) return replay;
            var account = await scope.Db.UserAccounts.SingleAsync(x => x.Id == request.UserId, token);
            if (account.Role != UserRole.Operator) throw new InvalidOperationException("Communication permissions apply only to Operators.");
            var permission = await scope.Db.CommunicationUserPermissions.SingleOrDefaultAsync(x => x.UserId == request.UserId, token);
            if (permission is null)
            {
                if (request.ExpectedRevision != 0) throw new InvalidOperationException("Communication permission evidence changed.");
                permission = new() { UserId = account.Id, Revision = 1 };
                scope.Db.CommunicationUserPermissions.Add(permission);
            }
            else
            {
                if (permission.Revision != request.ExpectedRevision) throw new InvalidOperationException("Communication permission evidence changed.");
                permission.Revision++;
            }
            permission.CanPrepareManual = request.CanPrepareManual;
            permission.CanApproveScheduled = request.CanApproveScheduled;
            permission.UpdatedByUserId = actor.UserId; permission.UpdatedByUsername = actor.Username; permission.UpdatedUtc = clock.UtcNow;
            account.AuthorizationRevision++;
            scope.AppendAs(actor, "COMMUNICATION_PERMISSION_CHANGED", "UserAccount", account.Id.ToString(),
                $"Communication capabilities changed for '{account.Username}'.",
                after: new { permission.CanPrepareManual, permission.CanApproveScheduled, account.AuthorizationRevision });
            var result = new CommunicationPermissionModel(account.Id, account.Username, account.Role, permission.CanPrepareManual,
                permission.CanApproveScheduled, permission.Revision, account.AuthorizationRevision);
            AddReceipt(scope.Db, request.ClientOperationId, CommunicationCommandKind.SavePermission,
                fingerprint, request.ExpectedRevision, result.Revision, result, actor, clock.UtcNow);
            return result;
        }, cancellationToken);
    }

    public async Task<NewCustomerCommunicationDefaults> GetNewCustomerDefaultsAsync(CancellationToken cancellationToken = default)
    {
        await authorization.RequireOperationalAsync(cancellationToken);
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var value = await db.CommunicationSettings.AsNoTracking().Select(x => x.DefaultChannels).SingleAsync(cancellationToken);
        return new(value is CommunicationDefaultChannels.Email or CommunicationDefaultChannels.Both,
            value is CommunicationDefaultChannels.Sms or CommunicationDefaultChannels.Both);
    }

    private static async Task RequireCurrentActorAsync(BinTrackerDbContext db, AuthorizedUser actor, CancellationToken token)
    {
        if (!await db.UserAccounts.AsNoTracking().AnyAsync(x => x.Id == actor.UserId && x.IsActive && !x.IsLocked &&
                x.Role == actor.Role && x.AuthorizationRevision == actor.AuthorizationRevision, token))
            throw new UnauthorizedAccessException("The current account authorization changed. Sign in again.");
    }

    private static CommunicationSettingsModel Map(CommunicationSettings value) =>
        new(value.Revision, value.DefaultChannels, value.Mode, value.ScheduleDay, value.ScheduleLocalTime,
            value.TimeZoneId, value.EmailProvider, value.SmsProvider, value.TemplateSetVersion);

    private static async Task<T?> ReplayAsync<T>(BinTrackerDbContext db, Guid operationId,
        CommunicationCommandKind kind, string fingerprint, CancellationToken token) where T : class
    {
        var receipt = await db.CommunicationCommandReceipts.AsNoTracking()
            .SingleOrDefaultAsync(x => x.ClientOperationId == operationId, token);
        if (receipt is null) return null;
        if (receipt.Kind != kind || !FixedFingerprintEquals(receipt.RequestFingerprint, fingerprint))
            throw new InvalidOperationException("The communication operation ID was reused with changed input.");
        if (string.IsNullOrWhiteSpace(receipt.ResultPayload))
            throw new InvalidOperationException("The communication command receipt is incomplete.");
        return JsonSerializer.Deserialize<T>(receipt.ResultPayload)
            ?? throw new InvalidOperationException("The communication command receipt result is invalid.");
    }

    private static void AddReceipt<T>(BinTrackerDbContext db, Guid operationId,
        CommunicationCommandKind kind, string fingerprint, long expectedRevision, long resultRevision,
        T result, AuthorizedUser actor, DateTime createdUtc) where T : class
    {
        var payload = JsonSerializer.Serialize(result);
        if (payload.Length > CommunicationLimits.CommandResultPayload)
            throw new InvalidOperationException("The communication command result is too large to persist.");
        db.CommunicationCommandReceipts.Add(new()
        {
            ClientOperationId = operationId, Kind = kind, RequestFingerprint = fingerprint,
            ExpectedRevision = expectedRevision, ResultRevision = resultRevision,
            ResultCode = CommunicationCommandResultCode.Applied, ResultPayload = payload,
            ActorUserId = actor.UserId, ActorUsername = actor.Username,
            ActorAuthorizationRevision = actor.AuthorizationRevision, CreatedUtc = createdUtc
        });
    }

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

    private static bool FixedFingerprintEquals(string left, string right) =>
        left.Length == CommunicationLimits.Fingerprint && right.Length == CommunicationLimits.Fingerprint &&
        CryptographicOperations.FixedTimeEquals(Convert.FromHexString(left), Convert.FromHexString(right));
}
