using BinTracker.Core;
using BinTracker.Data;
using BinTracker.Services;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BinTracker.IntegrationTests;

public sealed class CommunicationTestSendTests
{
    [Fact]
    public async Task Non_admin_and_stale_admin_cannot_submit()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "test-admin", UserRole.Administrator);
        var operatorAccount = await SeedActorAsync(fixture, "test-operator", UserRole.Operator);
        var gateway = new FakeGateway();

        await using (var provider = Provider(fixture.Database.ConnectionString, operatorAccount, gateway))
        {
            var service = provider.GetRequiredService<ICommunicationTestService>();
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.PrepareAsync(CommunicationChannel.Email, "operator@example.test"));
        }

        await using (var provider = Provider(fixture.Database.ConnectionString, administrator, gateway))
        {
            var service = provider.GetRequiredService<ICommunicationTestService>();
            var confirmation = await service.PrepareAsync(CommunicationChannel.Email, "admin@example.test");
            await MutateAsync(fixture, async db =>
            {
                var account = await db.UserAccounts.SingleAsync(x => x.Id == administrator.Id);
                account.AuthorizationRevision++;
                await db.SaveChangesAsync();
            });
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.SendAsync(confirmation));
        }

        Assert.Equal(0, gateway.SubmissionCount);
    }

    [Fact]
    public async Task None_or_incomplete_configuration_cannot_send()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "config-admin", UserRole.Administrator);
        var gateway = new FakeGateway { IsConfigured = false };
        await MutateAsync(fixture, async db =>
        {
            var settings = await db.CommunicationSettings.SingleAsync();
            settings.EmailProvider = CommunicationEmailProviderKind.None;
            await db.SaveChangesAsync();
        });
        await using var provider = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var service = provider.GetRequiredService<ICommunicationTestService>();

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.PrepareAsync(CommunicationChannel.Email, "admin@example.test"));
        Assert.Equal(0, gateway.SubmissionCount);
    }

    [Fact]
    public async Task Google_cancellation_after_credential_publication_does_not_discard_configuration_audit()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "provider-admin", UserRole.Administrator);
        await MutateAsync(fixture, async db =>
        {
            var settings = await db.CommunicationSettings.SingleAsync();
            settings.EmailProvider = CommunicationEmailProviderKind.GmailApi;
            await db.SaveChangesAsync();
        });
        using var cancellation = new CancellationTokenSource();
        var gateway = new FakeGateway { AfterGooglePublication = cancellation.Cancel };
        await using var provider = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var status = await provider.GetRequiredService<ICommunicationTestService>().ConfigureGoogleWorkspaceAsync(
            new("client", "secret", "sender@example.test", "Accounts"), cancellation.Token);

        Assert.True(cancellation.IsCancellationRequested);
        Assert.True(status.IsConfigured);
        Assert.Equal(1, gateway.ConfigurationPublicationCount);
        Assert.Equal(0, gateway.SubmissionCount);
        await using var db = await ContextAsync(fixture);
        Assert.True(await db.AuditEvents.AnyAsync(x => x.Action == "COMMUNICATION_PROVIDER_CONFIGURED"));
    }

    [Fact]
    public async Task Provider_configuration_requires_current_admin_and_selected_provider_without_auditing_secrets()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "provider-admin", UserRole.Administrator);
        var operatorAccount = await SeedActorAsync(fixture, "provider-operator", UserRole.Operator);
        var gateway = new FakeGateway();
        const string apiKey = "txt_super_secret_test_key";

        await using (var operatorProvider = Provider(fixture.Database.ConnectionString, operatorAccount, gateway))
        {
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                operatorProvider.GetRequiredService<ICommunicationTestService>()
                    .ConfigureTextoAsync(new(apiKey, "BinTracker")));
        }

        await using (var adminProvider = Provider(fixture.Database.ConnectionString, administrator, gateway))
        {
            var status = await adminProvider.GetRequiredService<ICommunicationTestService>()
                .ConfigureTextoAsync(new(apiKey, "BinTracker"));
            Assert.True(status.IsVerified);
            Assert.Equal(apiKey, gateway.LastTextoInput?.ApiKey);
        }

        await using (var db = await ContextAsync(fixture))
        {
            var audit = await db.AuditEvents.AsNoTracking()
                .SingleAsync(x => x.Action == "COMMUNICATION_PROVIDER_CONFIGURED");
            var serialized = $"{audit.Description}\n{audit.BeforeValues}\n{audit.AfterValues}";
            Assert.DoesNotContain(apiKey, serialized);
            Assert.Contains("Texto", serialized);
        }

        await MutateAsync(fixture, async db =>
        {
            var settings = await db.CommunicationSettings.SingleAsync();
            settings.SmsProvider = CommunicationSmsProviderKind.None;
            await db.SaveChangesAsync();
        });
        await using var blockedProvider = Provider(fixture.Database.ConnectionString, administrator, gateway);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            blockedProvider.GetRequiredService<ICommunicationTestService>()
                .ConfigureTextoAsync(new(apiKey, "BinTracker")));

        await MutateAsync(fixture, async db =>
        {
            var settings = await db.CommunicationSettings.SingleAsync();
            settings.SmsProvider = CommunicationSmsProviderKind.Texto;
            await db.SaveChangesAsync();
        });
        var freshAdministrator = await SeedActorAsync(fixture, "provider-stale-admin", UserRole.Administrator);
        var staleGateway = new FakeGateway
        {
            BeforePublication = () => MutateAsync(fixture, async db =>
            {
                var account = await db.UserAccounts.SingleAsync(x => x.Id == freshAdministrator.Id);
                account.AuthorizationRevision++;
                await db.SaveChangesAsync();
            })
        };
        await using var staleProvider = Provider(fixture.Database.ConnectionString, freshAdministrator, staleGateway);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            staleProvider.GetRequiredService<ICommunicationTestService>()
                .ConfigureTextoAsync(new(apiKey, "BinTracker")));
        Assert.Equal(0, staleGateway.ConfigurationPublicationCount);
    }

    [Fact]
    public async Task Confirmation_binds_exact_destination_sender_and_fixed_content()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "binding-admin", UserRole.Administrator);
        var gateway = new FakeGateway();
        await using var provider = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var service = provider.GetRequiredService<ICommunicationTestService>();
        var confirmation = await service.PrepareAsync(CommunicationChannel.Email, "first@example.test");

        var changed = confirmation with { Destination = "second@example.test" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendAsync(changed));
        Assert.Equal(0, gateway.SubmissionCount);

        var accepted = await service.SendAsync(confirmation);
        Assert.Equal(CommunicationTestOutcome.Accepted, accepted.Outcome);
        Assert.Equal("first@example.test", gateway.LastSubmission?.Destination);
        Assert.Contains("No customer data", gateway.LastSubmission?.Body);
    }

    [Fact]
    public async Task Replacing_connection_invalidates_prior_confirmation_even_when_sender_is_unchanged()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "connection-revision-admin", UserRole.Administrator);
        await MutateAsync(fixture, async db =>
        {
            (await db.CommunicationSettings.SingleAsync()).EmailProvider = CommunicationEmailProviderKind.GmailApi;
            await db.SaveChangesAsync();
        });
        var gateway = new FakeGateway();
        await using var provider = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var service = provider.GetRequiredService<ICommunicationTestService>();
        var confirmation = await service.PrepareAsync(CommunicationChannel.Email, "first@example.test");

        await service.ConfigureGoogleWorkspaceAsync(new("client", "secret", "sender@example.test", string.Empty));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SendAsync(confirmation));
        Assert.Equal(0, gateway.SubmissionCount);
    }

    [Fact]
    public async Task Concurrent_and_replayed_command_makes_one_provider_call()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "replay-admin", UserRole.Administrator);
        var gateway = new FakeGateway { BlockSubmissions = true };
        await using var provider = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var service = provider.GetRequiredService<ICommunicationTestService>();
        var confirmation = await service.PrepareAsync(CommunicationChannel.Sms, "+61412345678");

        var first = service.SendAsync(confirmation);
        await gateway.SubmissionStarted.Task.WaitAsync(TimeSpan.FromSeconds(10));
        var second = service.SendAsync(confirmation);
        gateway.ReleaseSubmissions.TrySetResult();
        var results = await Task.WhenAll(first, second);

        Assert.Equal(1, gateway.SubmissionCount);
        Assert.All(results, x => Assert.Equal(CommunicationTestOutcome.Accepted, x.Outcome));
        Assert.Single(results, x => x.Replayed);

        await using var restarted = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var replay = await restarted.GetRequiredService<ICommunicationTestService>().SendAsync(confirmation);
        Assert.True(replay.Replayed);
        Assert.Equal(1, gateway.SubmissionCount);
    }

    [Fact]
    public async Task Accepted_definite_failure_and_uncertain_remain_distinct_across_restart()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "outcome-admin", UserRole.Administrator);
        var gateway = new FakeGateway();
        gateway.Results.Enqueue(new(CommunicationTestOutcome.Accepted, "accepted-1"));
        gateway.Results.Enqueue(new(CommunicationTestOutcome.Failed, Diagnostic: "definite rejection"));
        gateway.Results.Enqueue(new(CommunicationTestOutcome.Uncertain, Diagnostic: "response lost"));

        CommunicationTestConfirmation acceptedConfirmation;
        CommunicationTestConfirmation failedConfirmation;
        CommunicationTestConfirmation uncertainConfirmation;
        await using (var provider = Provider(fixture.Database.ConnectionString, administrator, gateway))
        {
            var service = provider.GetRequiredService<ICommunicationTestService>();
            acceptedConfirmation = await service.PrepareAsync(CommunicationChannel.Email, "accepted@example.test");
            Assert.Equal(CommunicationTestOutcome.Accepted, (await service.SendAsync(acceptedConfirmation)).Outcome);
            failedConfirmation = await service.PrepareAsync(CommunicationChannel.Email, "failed@example.test");
            Assert.Equal(CommunicationTestOutcome.Failed, (await service.SendAsync(failedConfirmation)).Outcome);
            uncertainConfirmation = await service.PrepareAsync(CommunicationChannel.Email, "uncertain@example.test");
            Assert.Equal(CommunicationTestOutcome.Uncertain, (await service.SendAsync(uncertainConfirmation)).Outcome);
        }

        await using var restarted = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var restartedService = restarted.GetRequiredService<ICommunicationTestService>();
        Assert.Equal(CommunicationTestOutcome.Accepted,
            (await restartedService.SendAsync(acceptedConfirmation)).Outcome);
        Assert.Equal(CommunicationTestOutcome.Failed,
            (await restartedService.SendAsync(failedConfirmation)).Outcome);
        Assert.Equal(CommunicationTestOutcome.Uncertain,
            (await restartedService.SendAsync(uncertainConfirmation)).Outcome);
        Assert.Equal(3, gateway.SubmissionCount);
    }

    [Fact]
    public async Task Interrupted_attempt_is_visible_after_restart_blocks_fresh_test_and_acknowledges_without_provider_call()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "interrupted-admin", UserRole.Administrator);
        var operationId = Guid.NewGuid();
        await SeedSubmittingAsync(fixture, administrator, operationId, CommunicationChannel.Email,
            "sender@example.test", "jack@example.test");
        var gateway = new FakeGateway();

        await using var restarted = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var service = restarted.GetRequiredService<ICommunicationTestService>();
        var visible = await service.GetLastResultAsync(CommunicationChannel.Email);
        Assert.NotNull(visible);
        Assert.Equal(CommunicationTestOutcome.Submitting, visible.Outcome);
        Assert.Equal("jack@example.test", visible.Destination);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.PrepareAsync(CommunicationChannel.Email, "fresh@example.test"));

        var acknowledged = await service.AcknowledgeUnknownAsync(CommunicationChannel.Email, operationId);

        Assert.Equal(CommunicationTestOutcome.Uncertain, acknowledged.Outcome);
        Assert.Contains("acknowledged", acknowledged.Diagnostic, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, gateway.SubmissionCount);
        Assert.NotNull(await service.PrepareAsync(CommunicationChannel.Email, "fresh@example.test"));
    }

    [Fact]
    public async Task Independent_service_lifetimes_contend_on_durable_channel_claim_and_active_send_cannot_be_acknowledged()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "claim-admin", UserRole.Administrator);
        var activeGateway = new FakeGateway { BlockSubmissions = true };
        var contenderGateway = new FakeGateway();
        await using var activeProvider = Provider(fixture.Database.ConnectionString, administrator, activeGateway);
        await using var contenderProvider = Provider(fixture.Database.ConnectionString, administrator, contenderGateway);
        var activeService = activeProvider.GetRequiredService<ICommunicationTestService>();
        var contenderService = contenderProvider.GetRequiredService<ICommunicationTestService>();
        var active = await activeService.PrepareAsync(CommunicationChannel.Sms, "+61412345678");
        var contender = await contenderService.PrepareAsync(CommunicationChannel.Sms, "+61412345679");
        var send = activeService.SendAsync(active);
        await activeGateway.SubmissionStarted.Task.WaitAsync(TimeSpan.FromSeconds(10));
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(250));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => contenderService.SendAsync(contender, cancellation.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            contenderService.AcknowledgeUnknownAsync(CommunicationChannel.Sms, active.ClientOperationId, cancellation.Token));
        Assert.Equal(0, contenderGateway.SubmissionCount);

        activeGateway.ReleaseSubmissions.TrySetResult();
        Assert.Equal(CommunicationTestOutcome.Accepted, (await send).Outcome);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Preparation_interruption_does_not_claim_or_block_the_channel(bool revokeAuthority)
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "prepare-admin", UserRole.Administrator);
        var nextAdministrator = await SeedActorAsync(fixture, "next-admin", UserRole.Administrator);
        var gateway = new FakeGateway();
        var pacer = new BlockingPacer();
        using var cancellation = new CancellationTokenSource();
        await using var provider = Provider(fixture.Database.ConnectionString, administrator, gateway, pacer);
        var service = provider.GetRequiredService<ICommunicationTestService>();
        var confirmation = await service.PrepareAsync(CommunicationChannel.Email, "admin@example.test");
        var send = service.SendAsync(confirmation, cancellation.Token);
        await pacer.Started.Task.WaitAsync(TimeSpan.FromSeconds(10));

        if (revokeAuthority)
        {
            await MutateAsync(fixture, async db =>
            {
                var account = await db.UserAccounts.SingleAsync(x => x.Id == administrator.Id);
                account.Role = UserRole.Operator;
                account.AuthorizationRevision++;
                await db.SaveChangesAsync();
            });
            pacer.Release.TrySetResult();
            await Assert.ThrowsAsync<UnauthorizedAccessException>(async () => await send);
        }
        else
        {
            cancellation.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await send);
        }

        Assert.Equal(0, gateway.SubmissionCount);
        await using var nextProvider = Provider(fixture.Database.ConnectionString, nextAdministrator, gateway);
        var next = nextProvider.GetRequiredService<ICommunicationTestService>();
        Assert.Null(await next.GetLastResultAsync(CommunicationChannel.Email));
        await using (var db = await ContextAsync(fixture))
            Assert.False(await db.AuditEvents.AnyAsync(x => x.EntityId == confirmation.ClientOperationId.ToString()));
        var fresh = await next.PrepareAsync(CommunicationChannel.Email, "next@example.test");
        Assert.Equal(CommunicationTestOutcome.Accepted, (await next.SendAsync(fresh)).Outcome);
        Assert.Equal(1, gateway.SubmissionCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Unexpected_gateway_exception_is_uncertain_and_its_secret_is_not_persisted(bool unauthorized)
    {
        const string fakeSecret = "fake-credential-for-redaction-test";
        await using var fixture = await ReadyFixtureAsync();
        var actor = await SeedActorAsync(fixture, "diagnostic-admin", UserRole.Administrator);
        var gateway = new FakeGateway
        {
            SubmissionException = unauthorized ? new UnauthorizedAccessException(fakeSecret) : new InvalidOperationException(fakeSecret)
        };
        await using var provider = Provider(fixture.Database.ConnectionString, actor, gateway);
        var service = provider.GetRequiredService<ICommunicationTestService>();
        var confirmation = await service.PrepareAsync(CommunicationChannel.Email, "admin@example.test");
        var result = await service.SendAsync(confirmation);
        Assert.Equal(CommunicationTestOutcome.Uncertain, result.Outcome);
        Assert.Equal("Provider submission failed unexpectedly; acceptance is unknown.", result.Diagnostic);
        var replay = await service.SendAsync(confirmation);
        Assert.Equal(result with { Replayed = true }, replay);
        Assert.Equal(1, gateway.SubmissionCount);
        await using var db = await ContextAsync(fixture);
        var evidence = await db.AuditEvents.Where(x => x.EntityId == confirmation.ClientOperationId.ToString()).ToListAsync();
        Assert.Contains(evidence, x => x.Action == "COMMUNICATION_TEST_UNCERTAIN");
        Assert.DoesNotContain(fakeSecret, JsonSerializer.Serialize(evidence), StringComparison.Ordinal);
        Assert.DoesNotContain(fakeSecret, JsonSerializer.Serialize(result), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Cancellation_after_gateway_entry_is_uncertain_and_exact_replay_does_not_resubmit()
    {
        await using var fixture = await ReadyFixtureAsync();
        var actor = await SeedActorAsync(fixture, "cancel-admin", UserRole.Administrator);
        var gateway = new FakeGateway { BlockSubmissions = true };
        using var cancellation = new CancellationTokenSource();
        await using var provider = Provider(fixture.Database.ConnectionString, actor, gateway);
        var service = provider.GetRequiredService<ICommunicationTestService>();
        var confirmation = await service.PrepareAsync(CommunicationChannel.Sms, "+61412345678");
        var send = service.SendAsync(confirmation, cancellation.Token);
        await gateway.SubmissionStarted.Task.WaitAsync(TimeSpan.FromSeconds(10));
        cancellation.Cancel();
        var result = await send;
        Assert.Equal(CommunicationTestOutcome.Uncertain, result.Outcome);
        Assert.Equal(result with { Replayed = true }, await service.SendAsync(confirmation));
        Assert.Equal(1, gateway.SubmissionCount);
    }

    [Fact]
    public async Task Persisted_provider_backoff_blocks_a_new_manual_test_after_restart()
    {
        await using var fixture = await ReadyFixtureAsync();
        var administrator = await SeedActorAsync(fixture, "backoff-admin", UserRole.Administrator);
        var gateway = new FakeGateway();
        gateway.Results.Enqueue(new(CommunicationTestOutcome.Failed,
            Diagnostic: "rate limited", BackoffUntilUtc: new DateTime(2026, 12, 9, 0, 0, 0, DateTimeKind.Utc)));
        await using (var provider = Provider(fixture.Database.ConnectionString, administrator, gateway))
        {
            var service = provider.GetRequiredService<ICommunicationTestService>();
            var confirmation = await service.PrepareAsync(CommunicationChannel.Email, "first@example.test");
            var result = await service.SendAsync(confirmation);
            Assert.Equal(CommunicationTestOutcome.Failed, result.Outcome);
            Assert.NotNull(result.BackoffUntilUtc);
        }

        // More than the former cross-channel scan limit must not hide Email's
        // persisted backoff when SMS has newer terminal test evidence.
        var smsGateway = new FakeGateway();
        await using (var smsProvider = Provider(fixture.Database.ConnectionString, administrator, smsGateway))
        {
            var smsService = smsProvider.GetRequiredService<ICommunicationTestService>();
            for (var i = 0; i < 51; i++)
            {
                var sms = await smsService.PrepareAsync(CommunicationChannel.Sms, "+61412345678");
                Assert.Equal(CommunicationTestOutcome.Accepted, (await smsService.SendAsync(sms)).Outcome);
            }
        }

        await using var restarted = Provider(fixture.Database.ConnectionString, administrator, gateway);
        var (connection, last) = await restarted.GetRequiredService<ICommunicationTestService>()
            .GetSettingsStatusAsync(CommunicationChannel.Email);
        Assert.NotNull(last);
        Assert.Equal(CommunicationTestOutcome.Failed, last.Outcome);
        Assert.NotNull(connection.BackoffUntilUtc);
        Assert.Equal(last.BackoffUntilUtc, connection.BackoffUntilUtc);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            restarted.GetRequiredService<ICommunicationTestService>()
                .PrepareAsync(CommunicationChannel.Email, "second@example.test"));
        Assert.Contains("backoff", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(1, gateway.SubmissionCount);
    }

    private static async Task<Task20Fixture> ReadyFixtureAsync()
    {
        var fixture = await Task20Fixture.CreateAsync();
        using (var ready = await fixture.Coordinator().StartAsync()) Assert.Equal(19, ready.SchemaVersion);
        await MutateAsync(fixture, async db =>
        {
            var settings = await db.CommunicationSettings.SingleAsync();
            settings.EmailProvider = CommunicationEmailProviderKind.SecureSmtp;
            settings.SmsProvider = CommunicationSmsProviderKind.Texto;
            await db.SaveChangesAsync();
        });
        return fixture;
    }

    private static async Task<UserAccount> SeedActorAsync(Task20Fixture fixture, string username, UserRole role)
    {
        await using var db = await ContextAsync(fixture);
        var actor = new UserAccount
        {
            Username = username,
            DisplayName = username,
            PasswordHash = "x",
            PasswordSalt = "x",
            Role = role,
            IsActive = true,
            AuthorizationRevision = 1
        };
        db.UserAccounts.Add(actor);
        await db.SaveChangesAsync();
        return actor;
    }

    private static ServiceProvider Provider(string connectionString, UserAccount actor, FakeGateway gateway,
        ICommunicationTestPacer? pacer = null)
    {
        var services = new ServiceCollection();
        services.AddDbContextFactory<BinTrackerDbContext>(options => options.UseSqlite(connectionString)
            .AddInterceptors(SqliteUtf16Length.ConnectionInterceptor.Instance));
        services.AddSingleton<IBusinessClock>(new FixedClock());
        services.AddSingleton<IClientContext>(new Client());
        services.AddSingleton<ICommunicationProviderGateway>(gateway);
        services.AddSingleton<ICommunicationTestChannelGate>(new FileCommunicationTestChannelGate(
            Path.Combine(Path.GetTempPath(), "BinTrackerTests", "communication-test-locks"), connectionString));
        services.AddSingleton<ICommunicationTestPacer>(pacer ?? new ImmediatePacer());
        services.AddBinTrackerServices();
        var provider = services.BuildServiceProvider();
        provider.GetRequiredService<UserSession>().SignIn(actor);
        return provider;
    }

    private static async Task<BinTrackerDbContext> ContextAsync(Task20Fixture fixture)
    {
        var options = new DbContextOptionsBuilder<BinTrackerDbContext>()
            .UseSqlite(fixture.Database.ConnectionString)
            .AddInterceptors(SqliteUtf16Length.ConnectionInterceptor.Instance).Options;
        var db = new BinTrackerDbContext(options);
        await db.Database.OpenConnectionAsync();
        return db;
    }

    private static async Task MutateAsync(Task20Fixture fixture, Func<BinTrackerDbContext, Task> mutation)
    {
        await using var db = await ContextAsync(fixture);
        await mutation(db);
    }

    private static async Task SeedSubmittingAsync(
        Task20Fixture fixture, UserAccount actor, Guid operationId, CommunicationChannel channel,
        string sender, string destination)
    {
        await using var db = await ContextAsync(fixture);
        var evidence = new
        {
            ClientOperationId = operationId,
            RequestFingerprint = new string('A', 64),
            Channel = channel,
            Provider = "Google Workspace",
            Sender = sender,
            Destination = destination,
            Outcome = CommunicationTestOutcome.Submitting,
            UpdatedUtc = new DateTime(2026, 12, 8, 1, 2, 3, DateTimeKind.Utc),
            ProviderReference = (string?)null,
            Diagnostic = "Provider submission was interrupted.",
            BackoffUntilUtc = (DateTime?)null
        };
        db.AuditEvents.Add(new AuditEvent
        {
            TimestampUtc = evidence.UpdatedUtc,
            UserId = actor.Id,
            Username = actor.Username,
            Action = "COMMUNICATION_TEST_SUBMITTING",
            EntityType = channel == CommunicationChannel.Email
                ? "CommunicationEmailTestAttempt"
                : "CommunicationSmsTestAttempt",
            EntityId = operationId.ToString(),
            Description = "Seeded interrupted provider submission.",
            AfterValues = JsonSerializer.Serialize(evidence),
            ComputerName = "test-device",
            SessionId = "test-session"
        });
        await db.SaveChangesAsync();
    }

    private sealed class ImmediatePacer : ICommunicationTestPacer
    {
        public Task WaitAsync(CommunicationChannel channel, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class BlockingPacer : ICommunicationTestPacer
    {
        internal TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task WaitAsync(CommunicationChannel channel, CancellationToken cancellationToken = default)
        {
            Started.TrySetResult();
            return Release.Task.WaitAsync(cancellationToken);
        }
    }

    private sealed class FakeGateway : ICommunicationProviderGateway
    {
        internal Queue<CommunicationTransportResult> Results { get; } = new();
        internal int SubmissionCount;
        internal CommunicationTestSubmission? LastSubmission;
        internal bool IsConfigured { get; init; } = true;
        internal bool BlockSubmissions { get; init; }
        internal Exception? SubmissionException { get; init; }
        internal GoogleWorkspaceConnectionInput? LastGoogleInput;
        internal TextoConnectionInput? LastTextoInput;
        internal Func<Task>? BeforePublication;
        internal Action? AfterGooglePublication;
        internal int ConfigurationPublicationCount;
        internal string ConfigurationIdentity { get; private set; } = "fake-connection-7";
        internal TaskCompletionSource SubmissionStarted { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal TaskCompletionSource ReleaseSubmissions { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<CommunicationTestConnectionStatus> GetStatusAsync(
            CommunicationChannel channel,
            CommunicationEmailProviderKind emailProvider,
            CommunicationSmsProviderKind smsProvider,
            CancellationToken cancellationToken = default)
        {
            var provider = channel == CommunicationChannel.Email ? emailProvider.ToString() : smsProvider.ToString();
            var sender = channel == CommunicationChannel.Email ? "sender@example.test" : "BinTracker";
            return Task.FromResult(new CommunicationTestConnectionStatus(
                channel, provider, sender, 7, ConfigurationIdentity, IsConfigured, IsConfigured,
                IsConfigured ? "Connected for test." : "Configuration is incomplete."));
        }

        public async Task<CommunicationTransportResult> SubmitAsync(
            CommunicationTestConnectionStatus connection,
            CommunicationTestSubmission submission,
            CancellationToken cancellationToken = default)
        {
            Interlocked.Increment(ref SubmissionCount);
            LastSubmission = submission;
            SubmissionStarted.TrySetResult();
            if (BlockSubmissions) await ReleaseSubmissions.Task.WaitAsync(cancellationToken);
            if (SubmissionException is { } exception) throw exception;
            return Results.Count == 0
                ? new(CommunicationTestOutcome.Accepted, "accepted")
                : Results.Dequeue();
        }

        public async Task<CommunicationTestConnectionStatus> ConfigureGoogleWorkspaceAsync(
            GoogleWorkspaceConnectionInput input, Func<CancellationToken, Task> authorizePublication,
            CancellationToken cancellationToken = default)
        {
            LastGoogleInput = input;
            if (BeforePublication is not null) await BeforePublication();
            await authorizePublication(cancellationToken);
            ConfigurationPublicationCount++;
            ConfigurationIdentity = Guid.NewGuid().ToString("N");
            AfterGooglePublication?.Invoke();
            return await GetStatusAsync(CommunicationChannel.Email, CommunicationEmailProviderKind.GmailApi,
                CommunicationSmsProviderKind.None, cancellationToken);
        }

        public async Task<CommunicationTestConnectionStatus> ConfigureTextoAsync(
            TextoConnectionInput input, Func<CancellationToken, Task> authorizePublication,
            CancellationToken cancellationToken = default)
        {
            LastTextoInput = input;
            if (BeforePublication is not null) await BeforePublication();
            await authorizePublication(cancellationToken);
            ConfigurationPublicationCount++;
            ConfigurationIdentity = Guid.NewGuid().ToString("N");
            return await GetStatusAsync(CommunicationChannel.Sms, CommunicationEmailProviderKind.None,
                CommunicationSmsProviderKind.Texto, cancellationToken);
        }

        public Task DisconnectAsync(CommunicationChannel channel,
            Func<CancellationToken, Task> authorizePublication,
            CancellationToken cancellationToken = default) => authorizePublication(cancellationToken);
    }

    private sealed class FixedClock : IBusinessClock
    {
        public DateOnly Today => new(2026, 12, 8);
        public DateTime UtcNow => new(2026, 12, 8, 1, 2, 3, DateTimeKind.Utc);
        public DateTime LocalNow => new(2026, 12, 8, 12, 2, 3, DateTimeKind.Unspecified);
        public string TimeZoneId => "Australia/Melbourne";
    }

    private sealed class Client : IClientContext
    {
        public string ClientInstanceId => "communication-test-client";
        public string DeviceName => "communication-test-device";
    }
}
