using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using BinTracker.Core;
using Microsoft.Data.Sqlite;

namespace BinTracker.Data;

internal enum Schema19MigrationCheckpoint
{
    BeforeSchemaMutation,
    AfterAuthorizationColumn,
    BeforePostflight,
    AfterPostflightBeforePublication
}

internal interface ISchema19FailureInjector
{
    void ThrowIfRequested(Schema19MigrationCheckpoint checkpoint);
}

internal sealed class NoSchema19FailureInjector : ISchema19FailureInjector
{
    internal static NoSchema19FailureInjector Instance { get; } = new();
    private NoSchema19FailureInjector() { }
    public void ThrowIfRequested(Schema19MigrationCheckpoint checkpoint) { }
}

internal sealed record Schema19PreflightResult(
    string DatabasePath,
    string FileIdentity,
    IReadOnlyDictionary<string, long> TableRowCounts);

internal sealed record VerifiedSchema19Backup(
    string BackupPath,
    string ManifestPath,
    string BackupSha256,
    string SourceFileIdentity);

internal sealed record Schema19BackupManifest(
    int FormatVersion,
    string Purpose,
    string Provider,
    string SourceDatabasePath,
    string SourcePathIdentityHash,
    string SourceFileIdentity,
    int SourceSchemaVersion,
    string BackupFileName,
    string BackupSha256,
    IReadOnlyDictionary<string, long> TableRowCounts,
    DateTime CreatedUtc);

internal static class SqliteSchema19Definition
{
    internal const int SourceSchemaVersion = 18;
    internal const int TargetSchemaVersion = 19;

    internal static readonly string[] Tables =
    [
        "CommunicationSettings", "CommunicationUserPermissions", "CommunicationRuns",
        "CommunicationActiveCycles", "CommunicationRunRevisions", "CommunicationMessages",
        "CommunicationMessageRevisions", "CommunicationMessageBalances",
        "CommunicationApprovalDecisions", "CommunicationMessageApprovalBindings",
        "CommunicationCommandReceipts", "CommunicationAttempts"
    ];

    internal const string CreateSql = """
        CREATE TABLE CommunicationSettings (
            Id INTEGER NOT NULL CONSTRAINT PK_CommunicationSettings PRIMARY KEY,
            Revision INTEGER NOT NULL CONSTRAINT CK_CommunicationSettings_Revision CHECK (Revision >= 1),
            DefaultChannels INTEGER NOT NULL CONSTRAINT CK_CommunicationSettings_DefaultChannels CHECK (DefaultChannels BETWEEN 0 AND 3),
            Mode INTEGER NOT NULL CONSTRAINT CK_CommunicationSettings_Mode CHECK (Mode BETWEEN 0 AND 2),
            ScheduleDay INTEGER NOT NULL CONSTRAINT CK_CommunicationSettings_ScheduleDay CHECK (ScheduleDay BETWEEN 0 AND 6),
            ScheduleLocalTime TEXT NOT NULL,
            TimeZoneId TEXT NOT NULL CONSTRAINT CK_CommunicationSettings_TimeZone CHECK (bintracker_utf16_length(TimeZoneId) <= 100),
            EmailProvider INTEGER NOT NULL CONSTRAINT CK_CommunicationSettings_EmailProvider CHECK (EmailProvider BETWEEN 0 AND 3),
            SmsProvider INTEGER NOT NULL CONSTRAINT CK_CommunicationSettings_SmsProvider CHECK (SmsProvider BETWEEN 0 AND 1),
            TemplateSetVersion INTEGER NOT NULL CONSTRAINT CK_CommunicationSettings_Template CHECK (TemplateSetVersion >= 1),
            UpdatedByUserId INTEGER NULL,
            UpdatedByUsername TEXT NOT NULL CONSTRAINT CK_CommunicationSettings_Updater CHECK (bintracker_utf16_length(UpdatedByUsername) <= 100),
            UpdatedUtc TEXT NOT NULL,
            CONSTRAINT CK_CommunicationSettings_Id CHECK (Id = 1),
            CONSTRAINT FK_CommunicationSettings_UserAccounts_UpdatedByUserId FOREIGN KEY (UpdatedByUserId) REFERENCES UserAccounts (Id) ON DELETE RESTRICT
        );
        CREATE TABLE CommunicationUserPermissions (
            UserId INTEGER NOT NULL CONSTRAINT PK_CommunicationUserPermissions PRIMARY KEY,
            CanPrepareManual INTEGER NOT NULL CONSTRAINT CK_CommunicationUserPermissions_Manual CHECK (CanPrepareManual IN (0,1)),
            CanApproveScheduled INTEGER NOT NULL CONSTRAINT CK_CommunicationUserPermissions_Scheduled CHECK (CanApproveScheduled IN (0,1)),
            Revision INTEGER NOT NULL CONSTRAINT CK_CommunicationUserPermissions_Revision CHECK (Revision >= 1),
            UpdatedByUserId INTEGER NOT NULL,
            UpdatedByUsername TEXT NOT NULL CONSTRAINT CK_CommunicationUserPermissions_Updater CHECK (bintracker_utf16_length(UpdatedByUsername) <= 100),
            UpdatedUtc TEXT NOT NULL,
            CONSTRAINT FK_CommunicationUserPermissions_UserAccounts_UserId FOREIGN KEY (UserId) REFERENCES UserAccounts (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationUserPermissions_UserAccounts_UpdatedByUserId FOREIGN KEY (UpdatedByUserId) REFERENCES UserAccounts (Id) ON DELETE RESTRICT
        );
        CREATE TABLE CommunicationRuns (
            Id TEXT NOT NULL CONSTRAINT PK_CommunicationRuns PRIMARY KEY,
            Kind INTEGER NOT NULL CONSTRAINT CK_CommunicationRuns_Kind CHECK (Kind BETWEEN 0 AND 3),
            State INTEGER NOT NULL CONSTRAINT CK_CommunicationRuns_State CHECK (State BETWEEN 0 AND 3),
            BusinessDate TEXT NOT NULL,
            ScopeKey TEXT NOT NULL CONSTRAINT CK_CommunicationRuns_Scope CHECK (bintracker_utf16_length(ScopeKey) BETWEEN 1 AND 120),
            CycleKey TEXT NOT NULL CONSTRAINT CK_CommunicationRuns_Cycle CHECK (bintracker_utf16_length(CycleKey) BETWEEN 1 AND 160),
            OneOffCustomerId INTEGER NULL,
            Revision INTEGER NOT NULL CONSTRAINT CK_CommunicationRuns_Revision CHECK (Revision >= 1),
            CreatedUtc TEXT NOT NULL, UpdatedUtc TEXT NOT NULL,
            InitiatedByUserId INTEGER NOT NULL,
            InitiatedByUsername TEXT NOT NULL, InitiatedByDisplayName TEXT NOT NULL,
            InitiatedByAuthorizationRevision INTEGER NOT NULL CHECK (InitiatedByAuthorizationRevision >= 1),
            InitiatedSessionId TEXT NOT NULL, InitiatedClientInstanceId TEXT NOT NULL, InitiatedDeviceName TEXT NOT NULL,
            CancelledByUserId INTEGER NULL, CancelledByUsername TEXT NULL,
            CancelledByAuthorizationRevision INTEGER NULL, CancelledUtc TEXT NULL,
            CONSTRAINT CK_CommunicationRuns_OneOff CHECK ((Kind = 3 AND OneOffCustomerId IS NOT NULL) OR (Kind <> 3 AND OneOffCustomerId IS NULL)),
            CONSTRAINT CK_CommunicationRuns_Cancellation CHECK ((CancelledUtc IS NULL AND CancelledByUserId IS NULL AND CancelledByUsername IS NULL AND CancelledByAuthorizationRevision IS NULL) OR (State = 2 AND CancelledUtc IS NOT NULL AND CancelledByUserId IS NOT NULL AND CancelledByUsername IS NOT NULL AND CancelledByAuthorizationRevision IS NOT NULL)),
            CONSTRAINT FK_CommunicationRuns_Customers_OneOffCustomerId FOREIGN KEY (OneOffCustomerId) REFERENCES Customers (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationRuns_UserAccounts_InitiatedByUserId FOREIGN KEY (InitiatedByUserId) REFERENCES UserAccounts (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationRuns_UserAccounts_CancelledByUserId FOREIGN KEY (CancelledByUserId) REFERENCES UserAccounts (Id) ON DELETE RESTRICT
        );
        CREATE UNIQUE INDEX IX_CommunicationRuns_ScopeKey_CycleKey_Kind ON CommunicationRuns (ScopeKey, CycleKey, Kind);
        CREATE TABLE CommunicationActiveCycles (
            ScopeKey TEXT NOT NULL CONSTRAINT PK_CommunicationActiveCycles PRIMARY KEY,
            RunId TEXT NOT NULL, CycleKey TEXT NOT NULL, AcquiredUtc TEXT NOT NULL,
            CONSTRAINT FK_CommunicationActiveCycles_CommunicationRuns_RunId FOREIGN KEY (RunId) REFERENCES CommunicationRuns (Id) ON DELETE RESTRICT
        );
        CREATE UNIQUE INDEX IX_CommunicationActiveCycles_RunId ON CommunicationActiveCycles (RunId);
        CREATE TABLE CommunicationRunRevisions (
            RunId TEXT NOT NULL, Revision INTEGER NOT NULL CHECK (Revision >= 1), PreparedUtc TEXT NOT NULL,
            PreparedByUserId INTEGER NOT NULL, PreparedByUsername TEXT NOT NULL, PreparedByDisplayName TEXT NOT NULL,
            PreparedByAuthorizationRevision INTEGER NOT NULL CHECK (PreparedByAuthorizationRevision >= 1),
            PreparedSessionId TEXT NOT NULL, PreparedClientInstanceId TEXT NOT NULL, PreparedDeviceName TEXT NOT NULL,
            SettingsRevision INTEGER NOT NULL CHECK (SettingsRevision >= 1), TemplateSetVersion INTEGER NOT NULL CHECK (TemplateSetVersion >= 1),
            SourceFingerprint TEXT NOT NULL CHECK (length(SourceFingerprint) = 64),
            MessageCount INTEGER NOT NULL CHECK (MessageCount >= 0), EligibleCount INTEGER NOT NULL CHECK (EligibleCount >= 0),
            BlockedCount INTEGER NOT NULL CHECK (BlockedCount >= 0), SkippedCount INTEGER NOT NULL CHECK (SkippedCount >= 0),
            CONSTRAINT PK_CommunicationRunRevisions PRIMARY KEY (RunId, Revision),
            CONSTRAINT FK_CommunicationRunRevisions_CommunicationRuns_RunId FOREIGN KEY (RunId) REFERENCES CommunicationRuns (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationRunRevisions_UserAccounts_PreparedByUserId FOREIGN KEY (PreparedByUserId) REFERENCES UserAccounts (Id) ON DELETE RESTRICT
        );
        CREATE TABLE CommunicationMessages (
            Id TEXT NOT NULL CONSTRAINT PK_CommunicationMessages PRIMARY KEY, RunId TEXT NOT NULL,
            CustomerId INTEGER NOT NULL, Channel INTEGER NOT NULL CHECK (Channel BETWEEN 0 AND 1),
            CONSTRAINT FK_CommunicationMessages_CommunicationRuns_RunId FOREIGN KEY (RunId) REFERENCES CommunicationRuns (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationMessages_Customers_CustomerId FOREIGN KEY (CustomerId) REFERENCES Customers (Id) ON DELETE RESTRICT
        );
        CREATE UNIQUE INDEX IX_CommunicationMessages_RunId_CustomerId_Channel ON CommunicationMessages (RunId, CustomerId, Channel);
        CREATE TABLE CommunicationMessageRevisions (
            MessageId TEXT NOT NULL, RunRevision INTEGER NOT NULL, Eligibility INTEGER NOT NULL CHECK (Eligibility BETWEEN 0 AND 3),
            ReasonCode TEXT NULL, CustomerRevision INTEGER NOT NULL, CustomerCode TEXT NOT NULL, CustomerName TEXT NOT NULL,
            CustomerType INTEGER NOT NULL CHECK (CustomerType BETWEEN 0 AND 1), CustomerIsActive INTEGER NOT NULL CHECK (CustomerIsActive IN (0,1)),
            Destination TEXT NOT NULL, Subject TEXT NOT NULL, Body TEXT NOT NULL, TemplateId TEXT NOT NULL,
            TemplateVersion INTEGER NOT NULL CHECK (TemplateVersion >= 1), ContentFingerprint TEXT NOT NULL CHECK (length(ContentFingerprint) = 64),
            CONSTRAINT PK_CommunicationMessageRevisions PRIMARY KEY (MessageId, RunRevision),
            CONSTRAINT FK_CommunicationMessageRevisions_CommunicationMessages_MessageId FOREIGN KEY (MessageId) REFERENCES CommunicationMessages (Id) ON DELETE RESTRICT
        );
        CREATE TABLE CommunicationMessageBalances (
            MessageId TEXT NOT NULL, RunRevision INTEGER NOT NULL, ContainerTypeId INTEGER NOT NULL,
            ContainerTypeName TEXT NOT NULL, Quantity INTEGER NOT NULL CHECK (Quantity <> 0),
            CONSTRAINT PK_CommunicationMessageBalances PRIMARY KEY (MessageId, RunRevision, ContainerTypeId),
            CONSTRAINT FK_CommunicationMessageBalances_MessageRevision FOREIGN KEY (MessageId, RunRevision) REFERENCES CommunicationMessageRevisions (MessageId, RunRevision) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationMessageBalances_ContainerTypes FOREIGN KEY (ContainerTypeId) REFERENCES ContainerTypes (Id) ON DELETE RESTRICT
        );
        CREATE TABLE CommunicationApprovalDecisions (
            Id TEXT NOT NULL CONSTRAINT PK_CommunicationApprovalDecisions PRIMARY KEY, RunId TEXT NOT NULL,
            RunRevision INTEGER NOT NULL, Channel INTEGER NOT NULL CHECK (Channel BETWEEN 0 AND 1),
            ClientOperationId TEXT NOT NULL, ListFingerprint TEXT NOT NULL CHECK (length(ListFingerprint) = 64),
            ApprovedByUserId INTEGER NOT NULL, ApprovedByUsername TEXT NOT NULL, ApprovedByDisplayName TEXT NOT NULL,
            ApprovedByAuthorizationRevision INTEGER NOT NULL CHECK (ApprovedByAuthorizationRevision >= 1),
            ApprovedSessionId TEXT NOT NULL, ApprovedClientInstanceId TEXT NOT NULL, ApprovedDeviceName TEXT NOT NULL,
            ApprovedUtc TEXT NOT NULL,
            CONSTRAINT FK_CommunicationApprovalDecisions_RunRevision FOREIGN KEY (RunId, RunRevision) REFERENCES CommunicationRunRevisions (RunId, Revision) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationApprovalDecisions_UserAccounts FOREIGN KEY (ApprovedByUserId) REFERENCES UserAccounts (Id) ON DELETE RESTRICT
        );
        CREATE UNIQUE INDEX IX_CommunicationApprovalDecisions_ClientOperationId ON CommunicationApprovalDecisions (ClientOperationId);
        CREATE TABLE CommunicationMessageApprovalBindings (
            ApprovalId TEXT NOT NULL, MessageId TEXT NOT NULL, ContentFingerprint TEXT NOT NULL CHECK (length(ContentFingerprint) = 64),
            CONSTRAINT PK_CommunicationMessageApprovalBindings PRIMARY KEY (ApprovalId, MessageId),
            CONSTRAINT FK_CommunicationMessageApprovalBindings_Approval FOREIGN KEY (ApprovalId) REFERENCES CommunicationApprovalDecisions (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationMessageApprovalBindings_Message FOREIGN KEY (MessageId) REFERENCES CommunicationMessages (Id) ON DELETE RESTRICT
        );
        CREATE TABLE CommunicationCommandReceipts (
            ClientOperationId TEXT NOT NULL CONSTRAINT PK_CommunicationCommandReceipts PRIMARY KEY,
            Kind INTEGER NOT NULL CHECK (Kind BETWEEN 0 AND 5), RequestFingerprint TEXT NOT NULL CHECK (length(RequestFingerprint) = 64),
            RunId TEXT NULL, ExpectedRevision INTEGER NULL, ResultRevision INTEGER NULL,
            ResultCode INTEGER NOT NULL CHECK (ResultCode BETWEEN 0 AND 2), ResultApprovalId TEXT NULL,
            ResultPayload TEXT NULL CHECK (ResultPayload IS NULL OR bintracker_utf16_length(ResultPayload) <= 2000),
            ActorUserId INTEGER NOT NULL, ActorUsername TEXT NOT NULL, ActorAuthorizationRevision INTEGER NOT NULL CHECK (ActorAuthorizationRevision >= 1), CreatedUtc TEXT NOT NULL,
            CONSTRAINT FK_CommunicationCommandReceipts_Run FOREIGN KEY (RunId) REFERENCES CommunicationRuns (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationCommandReceipts_Approval FOREIGN KEY (ResultApprovalId) REFERENCES CommunicationApprovalDecisions (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationCommandReceipts_User FOREIGN KEY (ActorUserId) REFERENCES UserAccounts (Id) ON DELETE RESTRICT
        );
        CREATE TABLE CommunicationAttempts (
            Id TEXT NOT NULL CONSTRAINT PK_CommunicationAttempts PRIMARY KEY, MessageId TEXT NOT NULL, ApprovalId TEXT NOT NULL,
            ContentFingerprint TEXT NOT NULL CHECK (length(ContentFingerprint) = 64), SubmissionKey TEXT NOT NULL,
            AttemptNumber INTEGER NOT NULL CHECK (AttemptNumber >= 1), SubmissionStartedUtc TEXT NOT NULL,
            CONSTRAINT FK_CommunicationAttempts_Message FOREIGN KEY (MessageId) REFERENCES CommunicationMessages (Id) ON DELETE RESTRICT,
            CONSTRAINT FK_CommunicationAttempts_Approval FOREIGN KEY (ApprovalId) REFERENCES CommunicationApprovalDecisions (Id) ON DELETE RESTRICT
        );
        CREATE UNIQUE INDEX IX_CommunicationAttempts_SubmissionKey ON CommunicationAttempts (SubmissionKey);
        CREATE UNIQUE INDEX IX_CommunicationAttempts_MessageId_AttemptNumber ON CommunicationAttempts (MessageId, AttemptNumber);
        """;

    // Only the referenced base keys are declared here. Every schema19 capability
    // remains sourced from CreateSql, the same provider DDL used by migration.
    internal const string CapabilityReferenceSql = """
        CREATE TABLE UserAccounts (Id INTEGER NOT NULL PRIMARY KEY);
        CREATE TABLE Customers (Id INTEGER NOT NULL PRIMARY KEY);
        CREATE TABLE ContainerTypes (Id INTEGER NOT NULL PRIMARY KEY);
        """ + CreateSql;
}

internal sealed class SqliteSchema19Preflight
{
    internal async Task<Schema19PreflightResult> InspectAsync(string databasePath, CancellationToken token = default)
    {
        var path = SqliteMigrationPath.NormalizeExistingDatabase(databasePath);
        await using var connection = SqliteUtf16Length.CreateConnection(SqliteStartupInspection.ConnectionString(path));
        await connection.OpenAsync(token);
        await using var transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable, deferred: true);
        await ValidateSourceAsync(connection, transaction, token);
        return new(path, WindowsFileIdentity.Get(path),
            await SqliteSchema18Preflight.ReadTableCountsAsync(connection, transaction, token));
    }

    internal static async Task ValidateSourceAsync(SqliteConnection connection, SqliteTransaction transaction, CancellationToken token)
    {
        await SqliteSchema18Preflight.ValidateTargetAsync(connection, transaction, token);
        var tables = await SqliteStartupInspection.StringsAsync(connection, transaction,
            "SELECT name FROM sqlite_master WHERE type='table';", token);
        if (SqliteSchema19Definition.Tables.Any(tables.Contains))
            throw new InvalidOperationException("SCHEMA19_PARTIAL_TABLE_STATE");
        if (await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction,
                "SELECT COUNT(*) FROM pragma_table_info('UserAccounts') WHERE name='AuthorizationRevision';", token) != 0)
            throw new InvalidOperationException("SCHEMA19_PARTIAL_AUTHORIZATION_STATE");
    }

    internal static async Task ValidateTargetAsync(SqliteConnection connection, SqliteTransaction transaction, CancellationToken token)
    {
        if (await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction,
                "SELECT Version FROM SchemaVersion WHERE Id=1;", token) != SqliteSchema19Definition.TargetSchemaVersion)
            throw new InvalidOperationException("SCHEMA19_TARGET_VERSION_INVALID");
        // Schema 19 is additive. Revalidate every schema-18 integrity guard at the
        // published version so an upgrade cannot mask a weakened predecessor.
        await SqliteSchema18Preflight.ValidateTargetAsync(
            connection, transaction, token, SqliteSchema19Definition.TargetSchemaVersion);
        var tables = await SqliteStartupInspection.StringsAsync(connection, transaction,
            "SELECT name FROM sqlite_master WHERE type='table';", token);
        if (SqliteSchema19Definition.Tables.Any(table => !tables.Contains(table)))
            throw new InvalidOperationException("SCHEMA19_TARGET_TABLE_MISSING");
        await SqliteSchema17Capabilities.ValidateRequiredDefinitionAsync(
            connection, transaction, SqliteSchema19Definition.CapabilityReferenceSql,
            SqliteSchema19Definition.Tables, "SCHEMA19_STRUCTURAL_CAPABILITY_MISSING", token);
        if (await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction,
                "SELECT COUNT(*) FROM pragma_table_info('UserAccounts') WHERE name='AuthorizationRevision' AND [notnull]=1;", token) != 1 ||
            await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction,
                "SELECT COUNT(*) FROM UserAccounts WHERE AuthorizationRevision < 1;", token) != 0)
            throw new InvalidOperationException("SCHEMA19_AUTHORIZATION_REVISION_INVALID");
        if (await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction,
                "SELECT COUNT(*) FROM CommunicationSettings WHERE Id=1;", token) != 1 ||
            await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction,
                "SELECT COUNT(*) FROM CommunicationSettings;", token) != 1)
            throw new InvalidOperationException("SCHEMA19_SETTINGS_INVALID");
        if (await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction, """
                SELECT COUNT(*) FROM UserAccounts u
                LEFT JOIN CommunicationUserPermissions p ON p.UserId=u.Id
                WHERE u.Role=1 AND p.UserId IS NULL;
                """, token) != 0)
            throw new InvalidOperationException("SCHEMA19_OPERATOR_PERMISSION_MISSING");
        if (await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction, """
                SELECT COUNT(*) FROM CommunicationActiveCycles a
                JOIN CommunicationRuns r ON r.Id=a.RunId
                WHERE r.Kind NOT IN (1,2) OR r.State IN (2,3) OR r.ScopeKey<>a.ScopeKey OR r.CycleKey<>a.CycleKey;
                """, token) != 0)
            throw new InvalidOperationException("SCHEMA19_ACTIVE_CYCLE_INVALID");
        if (await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction, """
                SELECT COUNT(*) FROM CommunicationMessageApprovalBindings b
                JOIN CommunicationApprovalDecisions a ON a.Id=b.ApprovalId
                JOIN CommunicationMessages m ON m.Id=b.MessageId
                WHERE a.RunId<>m.RunId OR a.Channel<>m.Channel OR NOT EXISTS (
                    SELECT 1 FROM CommunicationMessageRevisions mr
                    WHERE mr.MessageId=b.MessageId AND mr.RunRevision=a.RunRevision AND mr.ContentFingerprint=b.ContentFingerprint);
                """, token) != 0)
            throw new InvalidOperationException("SCHEMA19_APPROVAL_BINDING_INVALID");
        if (await SqliteSchema18Preflight.ScalarInt64Async(connection, transaction,
                "SELECT COUNT(*) FROM pragma_foreign_key_check;", token) != 0)
            throw new InvalidOperationException("SCHEMA19_FOREIGN_KEYS_INVALID");
    }
}

internal sealed class SqliteSchema19BackupService(TimeProvider? timeProvider = null)
{
    private const string Purpose = "PreCommunicationsSchema19UpgradeRecovery";
    private readonly TimeProvider timeProvider = timeProvider ?? TimeProvider.System;

    internal async Task<VerifiedSchema19Backup> CreateVerifiedAsync(IDatabaseUpgradeLease lease,
        string backupDirectory, Schema19PreflightResult expected, CancellationToken token)
    {
        if (!lease.PendingOperationCheckPassed || lease.DatabaseFileIdentity != expected.FileIdentity)
            throw new InvalidOperationException("SCHEMA19_BACKUP_LEASE_INVALID");
        var source = SqliteMigrationPath.NormalizeExistingDatabase(lease.DatabasePath);
        var directory = Path.GetFullPath(backupDirectory);
        Directory.CreateDirectory(directory);
        directory = SqliteMigrationPath.NormalizeExistingDirectory(directory);
        if (SqliteMigrationPath.IsSameOrChildDirectory(source, directory))
            throw new InvalidOperationException("SCHEMA19_BACKUP_LOCATION_INVALID");
        var stamp = timeProvider.GetUtcNow().UtcDateTime;
        var backup = Path.Combine(directory, $"BinTracker-pre-communications-v18-{stamp:yyyyMMddTHHmmssfffZ}-{Guid.NewGuid():N}.db");
        using (new FileStream(backup, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None)) { }
        await using (var sourceConnection = SqliteUtf16Length.CreateConnection(SqliteStartupInspection.ConnectionString(source)))
        await using (var backupConnection = SqliteUtf16Length.CreateConnection(SqliteStartupInspection.ConnectionString(backup, false)))
        {
            await sourceConnection.OpenAsync(token);
            await backupConnection.OpenAsync(token);
            sourceConnection.BackupDatabase(backupConnection);
        }
        await SqliteStartupInspection.RequireEquivalentAsync(source, backup, token);
        var verified = await new SqliteSchema19Preflight().InspectAsync(backup, token);
        if (!SameCounts(expected.TableRowCounts, verified.TableRowCounts))
            throw new InvalidOperationException("SCHEMA19_BACKUP_COUNTS_MISMATCH");
        var hash = await SqliteMigrationPath.Sha256FileAsync(backup, token);
        var manifestPath = backup + ".manifest.json";
        var manifest = new Schema19BackupManifest(1, Purpose, "SQLite", source,
            SqliteMigrationPath.IdentityHash(source), expected.FileIdentity, 18, Path.GetFileName(backup), hash,
            verified.TableRowCounts, stamp);
        await using (var stream = new FileStream(manifestPath, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                         4096, FileOptions.Asynchronous | FileOptions.WriteThrough))
            await JsonSerializer.SerializeAsync(stream, manifest, cancellationToken: token);
        var result = new VerifiedSchema19Backup(backup, manifestPath, hash, expected.FileIdentity);
        await VerifyAsync(result, source, token);
        return result;
    }

    internal static async Task VerifyAsync(VerifiedSchema19Backup backup, string source, CancellationToken token)
    {
        if (!File.Exists(backup.BackupPath) || !File.Exists(backup.ManifestPath) ||
            WindowsFileIdentity.Get(source) != backup.SourceFileIdentity)
            throw new InvalidOperationException("SCHEMA19_BACKUP_EVIDENCE_MISSING");
        await using var stream = new FileStream(backup.ManifestPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var manifest = await JsonSerializer.DeserializeAsync<Schema19BackupManifest>(stream, cancellationToken: token)
            ?? throw new InvalidOperationException("SCHEMA19_BACKUP_MANIFEST_INVALID");
        var actualHash = await SqliteMigrationPath.Sha256FileAsync(backup.BackupPath, token);
        if (manifest.FormatVersion != 1 || manifest.Purpose != Purpose || manifest.Provider != "SQLite" ||
            manifest.SourceSchemaVersion != 18 || manifest.SourceDatabasePath != source ||
            manifest.SourcePathIdentityHash != SqliteMigrationPath.IdentityHash(source) ||
            manifest.SourceFileIdentity != backup.SourceFileIdentity ||
            manifest.BackupFileName != Path.GetFileName(backup.BackupPath) ||
            !FixedHashEquals(manifest.BackupSha256, actualHash) || !FixedHashEquals(backup.BackupSha256, actualHash))
            throw new InvalidOperationException("SCHEMA19_BACKUP_MANIFEST_INVALID");
        var verified = await new SqliteSchema19Preflight().InspectAsync(backup.BackupPath, token);
        if (!SameCounts(manifest.TableRowCounts, verified.TableRowCounts))
            throw new InvalidOperationException("SCHEMA19_BACKUP_MANIFEST_INVALID");
    }

    private static bool SameCounts(IReadOnlyDictionary<string, long> left, IReadOnlyDictionary<string, long> right) =>
        left.Count == right.Count && left.OrderBy(x => x.Key, StringComparer.Ordinal)
            .SequenceEqual(right.OrderBy(x => x.Key, StringComparer.Ordinal));
    private static bool FixedHashEquals(string left, string right) =>
        CryptographicOperations.FixedTimeEquals(Convert.FromHexString(left), Convert.FromHexString(right));
}

internal sealed class SqliteSchema19Migrator(ISchema19FailureInjector? failureInjector = null,
    TimeProvider? timeProvider = null)
{
    private readonly ISchema19FailureInjector failureInjector = failureInjector ?? NoSchema19FailureInjector.Instance;
    private readonly TimeProvider timeProvider = timeProvider ?? TimeProvider.System;
    internal Action? AfterCommit { get; init; }

    internal async Task MigrateAsync(IDatabaseUpgradeLease lease, Schema19PreflightResult preflight,
        VerifiedSchema19Backup backup, CancellationToken token)
    {
        if (!lease.PendingOperationCheckPassed || lease.DatabaseFileIdentity != preflight.FileIdentity)
            throw new InvalidOperationException("SCHEMA19_MIGRATION_PREREQUISITES_INVALID");
        await SqliteSchema19BackupService.VerifyAsync(backup, lease.DatabasePath, token);
        await using var connection = SqliteUtf16Length.CreateConnection(SqliteStartupInspection.ConnectionString(lease.DatabasePath, false));
        await connection.OpenAsync(token);
        await using var transaction = (SqliteTransaction)await connection.BeginTransactionAsync(token);
        var committed = false;
        try
        {
            await SqliteStartupInspection.RequireEquivalentAsync(connection, transaction, backup.BackupPath, token);
            await SqliteSchema19Preflight.ValidateSourceAsync(connection, transaction, token);
            failureInjector.ThrowIfRequested(Schema19MigrationCheckpoint.BeforeSchemaMutation);
            await NonQueryAsync(connection, transaction,
                "ALTER TABLE UserAccounts ADD COLUMN AuthorizationRevision INTEGER NOT NULL DEFAULT 1 CHECK (AuthorizationRevision >= 1);", token);
            failureInjector.ThrowIfRequested(Schema19MigrationCheckpoint.AfterAuthorizationColumn);
            await NonQueryAsync(connection, transaction, SqliteSchema19Definition.CreateSql, token);
            var utc = timeProvider.GetUtcNow().UtcDateTime.ToString("O", CultureInfo.InvariantCulture);
            await NonQueryAsync(connection, transaction, """
                INSERT INTO CommunicationSettings
                    (Id,Revision,DefaultChannels,Mode,ScheduleDay,ScheduleLocalTime,TimeZoneId,
                     EmailProvider,SmsProvider,TemplateSetVersion,UpdatedByUserId,UpdatedByUsername,UpdatedUtc)
                VALUES (1,1,3,1,5,'13:00:00','Australia/Melbourne',0,0,1,NULL,'migration',$utc);
                """, token, ("$utc", utc));
            await NonQueryAsync(connection, transaction, """
                INSERT INTO CommunicationUserPermissions
                    (UserId,CanPrepareManual,CanApproveScheduled,Revision,UpdatedByUserId,UpdatedByUsername,UpdatedUtc)
                SELECT Id,1,1,1,Id,Username,$utc FROM UserAccounts WHERE Role=1;
                """, token, ("$utc", utc));
            failureInjector.ThrowIfRequested(Schema19MigrationCheckpoint.BeforePostflight);
            await NonQueryAsync(connection, transaction,
                "UPDATE SchemaVersion SET Version=19, UpdatedUtc=$utc WHERE Id=1;", token, ("$utc", utc));
            await SqliteSchema19Preflight.ValidateTargetAsync(connection, transaction, token);
            failureInjector.ThrowIfRequested(Schema19MigrationCheckpoint.AfterPostflightBeforePublication);
            await transaction.CommitAsync(token);
            committed = true;
            AfterCommit?.Invoke();
        }
        catch
        {
            if (!committed) await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static async Task NonQueryAsync(SqliteConnection connection, SqliteTransaction transaction,
        string sql, CancellationToken token, params (string Name, object Value)[] parameters)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
        await command.ExecuteNonQueryAsync(token);
    }
}
