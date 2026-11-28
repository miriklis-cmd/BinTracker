using Microsoft.Data.Sqlite;
using BinTracker.Data;
using BinTracker.Core;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BinTracker.IntegrationTests;

public sealed class CommunicationsSchema19MigrationTests
{
    [Theory]
    [InlineData((int)Schema19MigrationCheckpoint.BeforeSchemaMutation)]
    [InlineData((int)Schema19MigrationCheckpoint.AfterAuthorizationColumn)]
    [InlineData((int)Schema19MigrationCheckpoint.BeforePostflight)]
    [InlineData((int)Schema19MigrationCheckpoint.AfterPostflightBeforePublication)]
    public async Task Schema19_failures_roll_back_exact_schema18_and_verified_backup_allows_safe_retry(int value)
    {
        await using var fixture = await Schema18FixtureAsync();
        var before = await fixture.StateAsync();
        var injector = new FailureInjector((Schema19MigrationCheckpoint)value);

        var failure = await Assert.ThrowsAsync<StartupDatabaseException>(() =>
            fixture.Coordinator(communicationsFailures: injector).StartAsync());

        Assert.Equal(StartupDatabaseFailure.MigrationFailed, failure.Failure);
        Assert.Same(injector.Error, failure.InnerException);
        Assert.True(failure.SchemaMutationAttempted);
        Assert.Equal(18, failure.PersistedState.SchemaVersion);
        Assert.Equal(before, await fixture.StateAsync());
        Assert.Equal(18, await fixture.ScalarAsync("SELECT Version FROM SchemaVersion WHERE Id=1;"));
        Assert.NotEmpty(Directory.GetFiles(BackupDirectory(fixture), "*.db"));
        Assert.NotEmpty(Directory.GetFiles(BackupDirectory(fixture), "*.manifest.json"));

        using var retry = await fixture.Coordinator().StartAsync();
        Assert.Equal(19, retry.SchemaVersion);
    }

    [Fact]
    public async Task Schema19_cancellation_inside_mutation_rolls_back_before_publication()
    {
        await using var fixture = await Schema18FixtureAsync();
        var before = await fixture.StateAsync();
        var failure = await Assert.ThrowsAsync<StartupDatabaseException>(() => fixture.Coordinator(
            communicationsFailures: new CancellationInjector()).StartAsync());
        Assert.Equal(StartupDatabaseFailure.Cancelled, failure.Failure);
        Assert.Equal(18, failure.PersistedState.SchemaVersion);
        Assert.Equal(before, await fixture.StateAsync());
    }

    [Fact]
    public async Task Schema19_backup_tampering_fails_closed_before_source_mutation()
    {
        await using var fixture = await Schema18FixtureAsync();
        var before = await fixture.StateAsync();
        var failure = await Assert.ThrowsAsync<StartupDatabaseException>(() => fixture.Coordinator(
            checkpoint: phase =>
            {
                if (phase == StartupDatabasePhase.Schema19Migration)
                    File.AppendAllText(Assert.Single(Directory.GetFiles(BackupDirectory(fixture), "*.db")), "tamper");
                return Task.CompletedTask;
            }).StartAsync());
        Assert.Equal(StartupDatabaseFailure.MigrationFailed, failure.Failure);
        Assert.Equal(18, failure.PersistedState.SchemaVersion);
        Assert.Equal(before, await fixture.StateAsync());
    }

    [Fact]
    public async Task Schema19_postcommit_failure_reports_published_state_and_reentry_only_revalidates()
    {
        await using var fixture = await Schema18FixtureAsync();
        var original = new InvalidOperationException("schema19 postcommit observation failed");
        var failure = await Assert.ThrowsAsync<StartupDatabaseException>(() => fixture.Coordinator(
            communicationsAfterCommit: () => throw original).StartAsync());
        Assert.Equal(StartupDatabaseFailure.MigrationFailed, failure.Failure);
        Assert.Same(original, failure.InnerException);
        Assert.Equal(19, failure.PersistedState.SchemaVersion);
        var evidence = Directory.GetFiles(BackupDirectory(fixture), "*", SearchOption.AllDirectories).Order().ToArray();

        using var retry = await fixture.Coordinator().StartAsync();
        Assert.Equal(StartupDatabaseState.Schema19ValidationRequired, retry.InitialState);
        Assert.Equal(evidence, Directory.GetFiles(BackupDirectory(fixture), "*", SearchOption.AllDirectories).Order().ToArray());
    }

    [Fact]
    public async Task Schema19_reentry_rejects_missing_operator_permission()
    {
        await using var fixture = await Task20Fixture.CreateAsync();
        using (var ready = await fixture.Coordinator().StartAsync()) Assert.Equal(19, ready.SchemaVersion);
        await AddOperatorWithoutPermissionAsync(fixture);
        await AssertTargetRejectedAsync(fixture, "SCHEMA19_OPERATOR_PERMISSION_MISSING");
    }

    [Fact]
    public async Task Schema19_reentry_rejects_weakened_schema18_guard()
    {
        await using var fixture = await Task20Fixture.CreateAsync();
        using (var ready = await fixture.Coordinator().StartAsync()) Assert.Equal(19, ready.SchemaVersion);
        await fixture.ExecuteAsync("""
            PRAGMA writable_schema=ON;
            UPDATE sqlite_master SET sql=replace(sql, '<= 50', '<= 51')
            WHERE type='table' AND name='Customers';
            PRAGMA writable_schema=OFF;
            PRAGMA schema_version=9019;
            """);
        await AssertTargetRejectedAsync(fixture, "SCHEMA18_CONSTRAINT_MISSING:Customers");
    }

    [Fact]
    public async Task Schema19_valid_structural_capabilities_allow_existing_reentry()
    {
        await using var fixture = await Task20Fixture.CreateAsync();
        using (var first = await fixture.Coordinator().StartAsync()) Assert.Equal(19, first.SchemaVersion);
        using var reentry = await fixture.Coordinator().StartAsync();
        Assert.Equal(StartupDatabaseState.Schema19ValidationRequired, reentry.InitialState);
        Assert.True(reentry.IsReadyForActivatedHost);
    }

    public static TheoryData<string, string> WeakenedStructuralCapabilities => new()
    {
        {
            """
            PRAGMA writable_schema=ON;
            UPDATE sqlite_master SET sql=replace(sql, 'Revision >= 1', 'Revision >= 0')
            WHERE type='table' AND name='CommunicationSettings';
            PRAGMA writable_schema=OFF;
            PRAGMA schema_version=9119;
            """,
            "SCHEMA19_STRUCTURAL_CAPABILITY_MISSING:CommunicationSettings:CHECK"
        },
        {
            """
            PRAGMA writable_schema=ON;
            UPDATE sqlite_master SET sql=replace(sql,
                'REFERENCES Customers (Id) ON DELETE RESTRICT',
                'REFERENCES Customers (Id) ON DELETE CASCADE')
            WHERE type='table' AND name='CommunicationRuns';
            PRAGMA writable_schema=OFF;
            PRAGMA schema_version=9120;
            """,
            "SCHEMA19_STRUCTURAL_CAPABILITY_MISSING:CommunicationRuns:FOREIGN_KEY"
        },
        {
            """
            DROP INDEX IX_CommunicationAttempts_MessageId_AttemptNumber;
            CREATE INDEX IX_CommunicationAttempts_MessageId_AttemptNumber
                ON CommunicationAttempts (MessageId, AttemptNumber);
            """,
            "SCHEMA19_STRUCTURAL_CAPABILITY_MISSING:CommunicationAttempts:UNIQUE_KEY"
        }
    };

    [Theory]
    [MemberData(nameof(WeakenedStructuralCapabilities))]
    public async Task Schema19_existing_reentry_rejects_weakened_structural_capability(
        string damageSql, string expectedDiagnostic)
    {
        await using var fixture = await Task20Fixture.CreateAsync();
        using (var ready = await fixture.Coordinator().StartAsync()) Assert.Equal(19, ready.SchemaVersion);
        await fixture.ExecuteAsync(damageSql);

        var failure = await Assert.ThrowsAsync<StartupDatabaseException>(
            () => fixture.Coordinator().StartAsync());

        Assert.Equal(StartupDatabaseFailure.StructuralCapabilityMissing, failure.Failure);
        Assert.Equal(StartupDatabasePhase.NativeStructure, failure.Phase);
        Assert.Contains(expectedDiagnostic, failure.ToString(), StringComparison.Ordinal);
    }

    public static TheoryData<string, string, string, string, bool> FormerModelCheckCases => new()
    {
        { "settings-id", "UPDATE CommunicationSettings SET Id=2 WHERE Id=1;",
            "SELECT COUNT(*) FROM CommunicationSettings WHERE Id=1;", "CK_CommunicationSettings_Id", false },
        { "settings-revision", "UPDATE CommunicationSettings SET Revision=0 WHERE Id=1;",
            "SELECT Revision FROM CommunicationSettings WHERE Id=1;", "CK_CommunicationSettings_Revision", false },
        { "settings-default-channels", "UPDATE CommunicationSettings SET DefaultChannels=4 WHERE Id=1;",
            "SELECT DefaultChannels=3 FROM CommunicationSettings WHERE Id=1;", "CK_CommunicationSettings_DefaultChannels", false },
        { "settings-mode", "UPDATE CommunicationSettings SET Mode=3 WHERE Id=1;",
            "SELECT Mode=1 FROM CommunicationSettings WHERE Id=1;", "CK_CommunicationSettings_Mode", false },
        { "settings-schedule-day", "UPDATE CommunicationSettings SET ScheduleDay=7 WHERE Id=1;",
            "SELECT ScheduleDay=5 FROM CommunicationSettings WHERE Id=1;", "CK_CommunicationSettings_ScheduleDay", false },
        { "settings-email-provider", "UPDATE CommunicationSettings SET EmailProvider=4 WHERE Id=1;",
            "SELECT EmailProvider=0 FROM CommunicationSettings WHERE Id=1;", "CK_CommunicationSettings_EmailProvider", false },
        { "settings-sms-provider", "UPDATE CommunicationSettings SET SmsProvider=2 WHERE Id=1;",
            "SELECT SmsProvider=0 FROM CommunicationSettings WHERE Id=1;", "CK_CommunicationSettings_SmsProvider", false },
        { "settings-template-version", "UPDATE CommunicationSettings SET TemplateSetVersion=0 WHERE Id=1;",
            "SELECT TemplateSetVersion=1 FROM CommunicationSettings WHERE Id=1;", "CK_CommunicationSettings_Template", false },
        { "permission-manual", "UPDATE CommunicationUserPermissions SET CanPrepareManual=2;",
            "SELECT MIN(CanPrepareManual=1) FROM CommunicationUserPermissions;", "CK_CommunicationUserPermissions_Manual", true },
        { "permission-scheduled", "UPDATE CommunicationUserPermissions SET CanApproveScheduled=2;",
            "SELECT MIN(CanApproveScheduled=1) FROM CommunicationUserPermissions;", "CK_CommunicationUserPermissions_Scheduled", true },
        { "permission-revision", "UPDATE CommunicationUserPermissions SET Revision=0;",
            "SELECT MIN(Revision=1) FROM CommunicationUserPermissions;", "CK_CommunicationUserPermissions_Revision", true },
        { "run-kind", "UPDATE CommunicationRuns SET Kind=4 WHERE Id='check-run';",
            "SELECT Kind=0 FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_Kind", true },
        { "run-state", "UPDATE CommunicationRuns SET State=4 WHERE Id='check-run';",
            "SELECT State=0 FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_State", true },
        { "run-revision", "UPDATE CommunicationRuns SET Revision=0 WHERE Id='check-run';",
            "SELECT Revision=1 FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_Revision", true },
        { "run-one-off-missing-customer", "UPDATE CommunicationRuns SET Kind=3 WHERE Id='check-run';",
            "SELECT Kind=0 AND OneOffCustomerId IS NULL FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_OneOff", true },
        { "run-one-off-unexpected-customer", "UPDATE CommunicationRuns SET OneOffCustomerId=(SELECT Id FROM Customers LIMIT 1) WHERE Id='check-run';",
            "SELECT Kind=0 AND OneOffCustomerId IS NULL FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_OneOff", true },
        { "run-cancellation-time-only", "UPDATE CommunicationRuns SET CancelledUtc='2026-09-05T02:00:00Z' WHERE Id='check-run';",
            "SELECT CancelledUtc IS NULL FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_Cancellation", true },
        { "run-cancellation-user-only", "UPDATE CommunicationRuns SET CancelledByUserId=(SELECT Id FROM UserAccounts LIMIT 1) WHERE Id='check-run';",
            "SELECT CancelledByUserId IS NULL FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_Cancellation", true },
        { "run-cancellation-username-only", "UPDATE CommunicationRuns SET CancelledByUsername='operator' WHERE Id='check-run';",
            "SELECT CancelledByUsername IS NULL FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_Cancellation", true },
        { "run-cancellation-authorization-only", "UPDATE CommunicationRuns SET CancelledByAuthorizationRevision=1 WHERE Id='check-run';",
            "SELECT CancelledByAuthorizationRevision IS NULL FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_Cancellation", true },
        { "run-cancellation-wrong-state", "UPDATE CommunicationRuns SET CancelledUtc='2026-09-05T02:00:00Z', CancelledByUserId=(SELECT Id FROM UserAccounts LIMIT 1), CancelledByUsername='operator', CancelledByAuthorizationRevision=1 WHERE Id='check-run';",
            "SELECT State=0 AND CancelledUtc IS NULL FROM CommunicationRuns WHERE Id='check-run';", "CK_CommunicationRuns_Cancellation", true },
        { "run-count-message", "UPDATE CommunicationRunRevisions SET MessageCount=-1 WHERE RunId='check-run';",
            "SELECT MessageCount=0 FROM CommunicationRunRevisions WHERE RunId='check-run';", "MessageCount >= 0", true },
        { "run-count-eligible", "UPDATE CommunicationRunRevisions SET EligibleCount=-1 WHERE RunId='check-run';",
            "SELECT EligibleCount=0 FROM CommunicationRunRevisions WHERE RunId='check-run';", "EligibleCount >= 0", true },
        { "run-count-blocked", "UPDATE CommunicationRunRevisions SET BlockedCount=-1 WHERE RunId='check-run';",
            "SELECT BlockedCount=0 FROM CommunicationRunRevisions WHERE RunId='check-run';", "BlockedCount >= 0", true },
        { "run-count-skipped", "UPDATE CommunicationRunRevisions SET SkippedCount=-1 WHERE RunId='check-run';",
            "SELECT SkippedCount=0 FROM CommunicationRunRevisions WHERE RunId='check-run';", "SkippedCount >= 0", true },
        { "message-channel", "UPDATE CommunicationMessages SET Channel=2 WHERE Id='check-message';",
            "SELECT Channel=0 FROM CommunicationMessages WHERE Id='check-message';", "Channel BETWEEN 0 AND 1", true },
        { "message-eligibility", "UPDATE CommunicationMessageRevisions SET Eligibility=4 WHERE MessageId='check-message';",
            "SELECT Eligibility=0 FROM CommunicationMessageRevisions WHERE MessageId='check-message';", "Eligibility BETWEEN 0 AND 3", true },
        { "balance-quantity", "UPDATE CommunicationMessageBalances SET Quantity=0 WHERE MessageId='check-message';",
            "SELECT Quantity=1 FROM CommunicationMessageBalances WHERE MessageId='check-message';", "Quantity <> 0", true },
        { "approval-channel", "UPDATE CommunicationApprovalDecisions SET Channel=2 WHERE Id='check-approval';",
            "SELECT Channel=0 FROM CommunicationApprovalDecisions WHERE Id='check-approval';", "Channel BETWEEN 0 AND 1", true },
        { "receipt-kind", "UPDATE CommunicationCommandReceipts SET Kind=6 WHERE ClientOperationId='check-receipt';",
            "SELECT Kind=0 FROM CommunicationCommandReceipts WHERE ClientOperationId='check-receipt';", "Kind BETWEEN 0 AND 5", true },
        { "receipt-result", "UPDATE CommunicationCommandReceipts SET ResultCode=3 WHERE ClientOperationId='check-receipt';",
            "SELECT ResultCode=0 FROM CommunicationCommandReceipts WHERE ClientOperationId='check-receipt';", "ResultCode BETWEEN 0 AND 2", true },
        { "attempt-number", "UPDATE CommunicationAttempts SET AttemptNumber=0 WHERE Id='check-attempt';",
            "SELECT AttemptNumber=1 FROM CommunicationAttempts WHERE Id='check-attempt';", "AttemptNumber >= 1", true }
    };

    [Theory]
    [MemberData(nameof(FormerModelCheckCases))]
    public async Task Schema19_SQLite_adapter_enforces_all_former_model_checks(
        string name, string invalidSql, string verificationSql, string expectedDiagnostic, bool needsGraph)
    {
        _ = name;
        await using var fixture = await Task20Fixture.CreateAsync();
        using (var ready = await fixture.Coordinator().StartAsync()) Assert.Equal(19, ready.SchemaVersion);
        if (needsGraph) await SeedValidCommunicationsGraphAsync(fixture);

        var failure = await Assert.ThrowsAsync<SqliteException>(() =>
            ExecuteWithProviderFunctionsAsync(fixture, invalidSql));

        Assert.Equal(19, failure.SqliteErrorCode);
        Assert.Equal(275, failure.SqliteExtendedErrorCode);
        Assert.Contains(expectedDiagnostic, failure.Message, StringComparison.Ordinal);
        Assert.Equal(1, await fixture.ScalarAsync(verificationSql));
    }

    private static async Task SeedValidCommunicationsGraphAsync(Task20Fixture fixture)
    {
        var options = new DbContextOptionsBuilder<BinTrackerDbContext>()
            .UseSqlite(fixture.Database.ConnectionString)
            .AddInterceptors(SqliteUtf16Length.ConnectionInterceptor.Instance).Options;
        await using (var db = new BinTrackerDbContext(options))
        {
            db.UserAccounts.Add(new()
            {
                Username = "check-operator", DisplayName = "Check Operator",
                PasswordHash = "x", PasswordSalt = "x", Role = UserRole.Operator,
                IsActive = true, AuthorizationRevision = 1, CreatedUtc = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        const string seedSql = """
        INSERT OR IGNORE INTO CommunicationUserPermissions
            (UserId,CanPrepareManual,CanApproveScheduled,Revision,UpdatedByUserId,UpdatedByUsername,UpdatedUtc)
        SELECT Id,1,1,1,Id,Username,'2026-09-05T01:00:00Z'
        FROM UserAccounts ORDER BY Id LIMIT 1;
        INSERT INTO CommunicationRuns
            (Id,Kind,State,BusinessDate,ScopeKey,CycleKey,OneOffCustomerId,Revision,CreatedUtc,UpdatedUtc,
             InitiatedByUserId,InitiatedByUsername,InitiatedByDisplayName,InitiatedByAuthorizationRevision,
             InitiatedSessionId,InitiatedClientInstanceId,InitiatedDeviceName,
             CancelledByUserId,CancelledByUsername,CancelledByAuthorizationRevision,CancelledUtc)
        SELECT 'check-run',0,0,'2026-09-05','check-scope','check-cycle',NULL,1,
               '2026-09-05T01:00:00Z','2026-09-05T01:00:00Z',Id,Username,DisplayName,AuthorizationRevision,
               'check-session','check-client','check-device',NULL,NULL,NULL,NULL
        FROM UserAccounts ORDER BY Id LIMIT 1;
        INSERT INTO CommunicationRunRevisions
            (RunId,Revision,PreparedUtc,PreparedByUserId,PreparedByUsername,PreparedByDisplayName,
             PreparedByAuthorizationRevision,PreparedSessionId,PreparedClientInstanceId,PreparedDeviceName,
             SettingsRevision,TemplateSetVersion,SourceFingerprint,MessageCount,EligibleCount,BlockedCount,SkippedCount)
        SELECT 'check-run',1,'2026-09-05T01:00:00Z',Id,Username,DisplayName,AuthorizationRevision,
               'check-session','check-client','check-device',1,1,
               '0000000000000000000000000000000000000000000000000000000000000000',0,0,0,0
        FROM UserAccounts ORDER BY Id LIMIT 1;
        INSERT INTO CommunicationMessages (Id,RunId,CustomerId,Channel)
        SELECT 'check-message','check-run',Id,0 FROM Customers ORDER BY Id LIMIT 1;
        INSERT INTO CommunicationMessageRevisions
            (MessageId,RunRevision,Eligibility,ReasonCode,CustomerRevision,CustomerCode,CustomerName,
             CustomerType,CustomerIsActive,Destination,Subject,Body,TemplateId,TemplateVersion,ContentFingerprint)
        SELECT 'check-message',1,0,NULL,Revision,CustomerCode,Name,0,1,
               'customer@example.test','subject','body','template',1,
               '1111111111111111111111111111111111111111111111111111111111111111'
        FROM Customers ORDER BY Id LIMIT 1;
        INSERT INTO CommunicationMessageBalances
            (MessageId,RunRevision,ContainerTypeId,ContainerTypeName,Quantity)
        SELECT 'check-message',1,Id,Name,1 FROM ContainerTypes ORDER BY Id LIMIT 1;
        INSERT INTO CommunicationApprovalDecisions
            (Id,RunId,RunRevision,Channel,ClientOperationId,ListFingerprint,ApprovedByUserId,
             ApprovedByUsername,ApprovedByDisplayName,ApprovedByAuthorizationRevision,
             ApprovedSessionId,ApprovedClientInstanceId,ApprovedDeviceName,ApprovedUtc)
        SELECT 'check-approval','check-run',1,0,'check-approval-operation',
               '2222222222222222222222222222222222222222222222222222222222222222',
               Id,Username,DisplayName,AuthorizationRevision,'check-session','check-client','check-device',
               '2026-09-05T01:00:00Z'
        FROM UserAccounts ORDER BY Id LIMIT 1;
        INSERT INTO CommunicationCommandReceipts
            (ClientOperationId,Kind,RequestFingerprint,RunId,ExpectedRevision,ResultRevision,ResultCode,
             ResultApprovalId,ResultPayload,ActorUserId,ActorUsername,ActorAuthorizationRevision,CreatedUtc)
        SELECT 'check-receipt',0,
               '3333333333333333333333333333333333333333333333333333333333333333',
               'check-run',1,1,0,NULL,NULL,Id,Username,AuthorizationRevision,'2026-09-05T01:00:00Z'
        FROM UserAccounts ORDER BY Id LIMIT 1;
        INSERT INTO CommunicationAttempts
            (Id,MessageId,ApprovalId,ContentFingerprint,SubmissionKey,AttemptNumber,SubmissionStartedUtc)
        VALUES ('check-attempt','check-message','check-approval',
            '1111111111111111111111111111111111111111111111111111111111111111',
            'check-submission',1,'2026-09-05T01:00:00Z');
        """;
        await using var connection = SqliteUtf16Length.CreateConnection(fixture.Database.ConnectionString);
        await connection.OpenAsync();
        var statements = seedSql.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        for (var i = 0; i < statements.Length; i++)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = statements[i];
            try { await command.ExecuteNonQueryAsync(); }
            catch (SqliteException ex)
            {
                throw new InvalidOperationException($"Valid Communications seed statement {i + 1} failed.", ex);
            }
        }
    }

    private static async Task ExecuteWithProviderFunctionsAsync(Task20Fixture fixture, string sql)
    {
        await using var connection = SqliteUtf16Length.CreateConnection(fixture.Database.ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<Task20Fixture> Schema18FixtureAsync()
    {
        var fixture = await Task20Fixture.CreateAsync();
        await Assert.ThrowsAsync<StartupDatabaseException>(() => fixture.Coordinator(
            checkpoint: phase => phase == StartupDatabasePhase.Schema19Preflight
                ? Task.FromException(new InvalidOperationException("stop at schema18"))
                : Task.CompletedTask).StartAsync());
        Assert.Equal(18, await fixture.ScalarAsync("SELECT Version FROM SchemaVersion WHERE Id=1;"));
        return fixture;
    }

    private static string BackupDirectory(Task20Fixture fixture)
    {
        var path = new SqliteConnectionStringBuilder(fixture.Database.ConnectionString).DataSource;
        return Path.Combine(Directory.GetParent(Path.GetDirectoryName(path)!)!.FullName, "startup-backups");
    }

    private static async Task AssertTargetRejectedAsync(Task20Fixture fixture, string expected)
    {
        await using var connection = SqliteUtf16Length.CreateConnection(fixture.Database.ConnectionString);
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            SqliteSchema19Preflight.ValidateTargetAsync(connection, transaction, CancellationToken.None));
        Assert.Equal(expected, error.Message);
    }

    private static async Task AddOperatorWithoutPermissionAsync(Task20Fixture fixture)
    {
        var options = new DbContextOptionsBuilder<BinTrackerDbContext>()
            .UseSqlite(fixture.Database.ConnectionString)
            .AddInterceptors(SqliteUtf16Length.ConnectionInterceptor.Instance).Options;
        await using var db = new BinTrackerDbContext(options);
        db.UserAccounts.Add(new()
        {
            Username = "missing-permission", DisplayName = "Missing Permission",
            PasswordHash = "x", PasswordSalt = "x", Role = UserRole.Operator,
            IsActive = true, AuthorizationRevision = 1, CreatedUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }

    private sealed class FailureInjector(Schema19MigrationCheckpoint checkpoint) : ISchema19FailureInjector
    {
        internal Exception Error { get; } = new InvalidOperationException("schema19 injected failure");
        public void ThrowIfRequested(Schema19MigrationCheckpoint current)
        {
            if (current == checkpoint) throw Error;
        }
    }

    private sealed class CancellationInjector : ISchema19FailureInjector
    {
        public void ThrowIfRequested(Schema19MigrationCheckpoint current)
        {
            if (current == Schema19MigrationCheckpoint.AfterAuthorizationColumn)
                throw new OperationCanceledException("schema19 cancellation");
        }
    }
}
