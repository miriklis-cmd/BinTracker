using BinTracker.Core;
using BinTracker.Data;
using BinTracker.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography;
using System.Text.Json;
using Xunit;

namespace BinTracker.IntegrationTests;

public sealed class ImportExecutionSqliteTests
{
    [Fact]
    public async Task Type_mismatch_repair_rejects_conflicting_match_and_executes_only_against_exact_customer()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"bintracker-import-{Guid.NewGuid():N}.xlsx");
        await File.WriteAllBytesAsync(temp, "kay-type-repair"u8.ToArray());

        try
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var services = new ServiceCollection();
            services.AddDbContextFactory<BinTrackerDbContext>(options => options.UseSqlite(connection));
            services.AddBinTrackerServices();
            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();
            int kayId;
            int secondId;

            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();
                await DatabaseSetup.InitializeSqliteAsync(db);
                var admin = new UserAccount
                {
                    Username = "admin",
                    DisplayName = "Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };
                var kay = new Customer
                {
                    CustomerCode = "KAY",
                    Name = "KAY",
                    CustomerType = CustomerType.CashCod,
                    IsActive = true
                };
                var second = new Customer
                {
                    CustomerCode = "SECOND",
                    Name = "Second Customer",
                    CustomerType = CustomerType.Account,
                    IsActive = true
                };
                db.AddRange(admin, kay, second);
                await db.SaveChangesAsync();
                kayId = kay.Id;
                secondId = second.Id;
                scope.ServiceProvider.GetRequiredService<UserSession>().SignIn(admin);
            }

            var service = scope.ServiceProvider.GetRequiredService<IImportExecutionService>();
            var source = await SourceAsync(temp);
            var preflight = await service.PreflightAsync(source);
            var key = ImportReviewIssueResolutions.CustomerKey("KAY");
            var resolutions = new ImportReviewIssueResolutions(
                new Dictionary<string, ImportTypeMismatchResolution>
                {
                    [key] = new("KAY", kayId, CustomerType.CashCod)
                },
                new Dictionary<string, ImportSourceConflictResolution>(),
                new Dictionary<string, ImportMissingBroughtForwardResolution>());
            var request = new ImportExecutionRequest(
                source,
                preflight.Source.Sha256,
                Analysis(new ImportSnapshotCandidate(
                    "Update Account", "KAY", CustomerType.Account, null,
                    Out: 2, In: 0, BroughtForward: 0, ExcelTotal: 2, SourceRow: "12")),
                [new ImportWorksheetMapping("Update Account", ImportWorksheetRole.Source, "")],
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportExistingCustomerDecision>(StringComparer.OrdinalIgnoreCase)
                {
                    ["KAY"] = new(
                        "KAY", ImportExistingCustomerDecisionAction.OverrideMatch,
                        secondId, "SECOND", "Second Customer")
                },
                new DateOnly(2026, 8, 13),
                ClientOperationId: Guid.NewGuid(),
                IssueResolutions: resolutions);

            var conflict = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ExecuteAsync(request));
            Assert.Contains("conflicts with the exact reviewed customer", conflict.Message);

            var corrected = request with
            {
                ClientOperationId = Guid.NewGuid(),
                ExistingCustomerDecisions = new Dictionary<string, ImportExistingCustomerDecision>(
                    StringComparer.OrdinalIgnoreCase)
                {
                    ["KAY"] = new(
                        "KAY", ImportExistingCustomerDecisionAction.AcceptMatch,
                        kayId, "KAY", "KAY")
                }
            };

            await using (var changedType = await factory.CreateDbContextAsync())
            {
                var kay = await changedType.Customers.SingleAsync(x => x.Id == kayId);
                kay.CustomerType = CustomerType.Account;
                await changedType.SaveChangesAsync();
            }
            var stale = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ExecuteAsync(corrected));
            Assert.Contains("no longer has the exact reviewed ID and saved type", stale.Message);

            await using (var restoredType = await factory.CreateDbContextAsync())
            {
                var kay = await restoredType.Customers.SingleAsync(x => x.Id == kayId);
                kay.CustomerType = CustomerType.CashCod;
                await restoredType.SaveChangesAsync();
            }
            var result = await service.ExecuteAsync(corrected);

            await using var verify = await factory.CreateDbContextAsync();
            var movements = await verify.BinMovements
                .Where(x => x.ImportRunId == result.ImportRunId)
                .ToListAsync();
            Assert.NotEmpty(movements);
            Assert.All(movements, x => Assert.Equal(kayId, x.CustomerId));
            Assert.DoesNotContain(movements, x => x.CustomerId == secondId);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    [Fact]
    public async Task Completed_pre_alpha28_request_replays_with_legacy_fingerprint_and_changed_resolution_fails_closed()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"bintracker-import-{Guid.NewGuid():N}.xlsx");
        await File.WriteAllBytesAsync(temp, "legacy-replay-source"u8.ToArray());

        try
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var services = new ServiceCollection();
            services.AddDbContextFactory<BinTrackerDbContext>(options => options.UseSqlite(connection));
            services.AddBinTrackerServices();
            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();
            var source = await SourceAsync(temp);
            var sourceSha = Convert.ToHexString(SHA256.HashData(source.Content));
            var operationId = Guid.NewGuid();
            var request = new ImportExecutionRequest(
                source,
                sourceSha,
                Analysis(),
                [new ImportWorksheetMapping("Update Account", ImportWorksheetRole.Source, "")],
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportExistingCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                new DateOnly(2026, 8, 13),
                ClientOperationId: operationId);
            var legacyFingerprint = LegacyRequestFingerprint(request, sourceSha);

            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();
                var admin = new UserAccount
                {
                    Username = "admin",
                    DisplayName = "Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };
                db.UserAccounts.Add(admin);
                db.ImportRuns.Add(new ImportRun
                {
                    ClientOperationId = operationId,
                    ClientRequestFingerprint = legacyFingerprint,
                    SourceFileName = source.FileName,
                    SourceClientPath = source.ClientPath ?? source.FileName,
                    SourceSha256 = sourceSha,
                    SourceLength = source.Length,
                    SourceLastWriteUtc = source.ClientLastWriteUtc,
                    CutoverDate = request.CutoverDate,
                    Status = "Completed",
                    CompletedUtc = DateTime.UtcNow,
                    CreatedCustomers = 2,
                    MovementCount = 3,
                    Username = "admin",
                    SessionId = "legacy"
                });
                await db.SaveChangesAsync();
                scope.ServiceProvider.GetRequiredService<UserSession>().SignIn(admin);
            }

            var service = scope.ServiceProvider.GetRequiredService<IImportExecutionService>();
            var replay = await service.ExecuteAsync(request);
            Assert.Equal(2, replay.CreatedCustomers);
            Assert.Equal(3, replay.MovementCount);

            var emptyResolutionReplay = await service.ExecuteAsync(request with
            {
                IssueResolutions = ImportReviewIssueResolutions.Empty
            });
            Assert.Equal(replay.ImportRunId, emptyResolutionReplay.ImportRunId);

            var balanceKey = ImportReviewIssueResolutions.BalanceKey(
                "LEGACY", "Update Account", "12");
            var changed = request with
            {
                IssueResolutions = new ImportReviewIssueResolutions(
                    new Dictionary<string, ImportTypeMismatchResolution>(),
                    new Dictionary<string, ImportSourceConflictResolution>(),
                    new Dictionary<string, ImportMissingBroughtForwardResolution>
                    {
                        [balanceKey] = new(
                            "LEGACY", "Update Account", "12", 0, "Changed payload")
                    })
            };
            var conflict = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ExecuteAsync(changed));
            Assert.Contains("already used for a different import request", conflict.Message);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    [Fact]
    public async Task Verified_missing_brought_forward_zero_is_revalidated_and_persisted_with_reason()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"bintracker-import-{Guid.NewGuid():N}.xlsx");
        await File.WriteAllBytesAsync(temp, "verified-zero-source"u8.ToArray());

        try
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var services = new ServiceCollection();
            services.AddDbContextFactory<BinTrackerDbContext>(options => options.UseSqlite(connection));
            services.AddBinTrackerServices();
            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();

            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();
                var admin = new UserAccount
                {
                    Username = "admin",
                    DisplayName = "Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };
                db.UserAccounts.Add(admin);
                await db.SaveChangesAsync();
                scope.ServiceProvider.GetRequiredService<UserSession>().SignIn(admin);
            }

            var service = scope.ServiceProvider.GetRequiredService<IImportExecutionService>();
            var source = await SourceAsync(temp);
            var preflight = await service.PreflightAsync(source);
            var analysis = Analysis(new ImportSnapshotCandidate(
                "Update Account", "ZERO", CustomerType.Account, null,
                Out: 0, In: 0, BroughtForward: null, ExcelTotal: 0, SourceRow: "12"));
            var balanceKey = ImportReviewIssueResolutions.BalanceKey(
                "ZERO", "Update Account", "12");
            var resolutions = new ImportReviewIssueResolutions(
                new Dictionary<string, ImportTypeMismatchResolution>(),
                new Dictionary<string, ImportSourceConflictResolution>(),
                new Dictionary<string, ImportMissingBroughtForwardResolution>
                {
                    [balanceKey] = new(
                        "ZERO", "Update Account", "12", 0,
                        "Verified against signed opening schedule")
                });

            var result = await service.ExecuteAsync(new ImportExecutionRequest(
                source,
                preflight.Source.Sha256,
                analysis,
                [new ImportWorksheetMapping("Update Account", ImportWorksheetRole.Source, "")],
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(StringComparer.OrdinalIgnoreCase)
                {
                    ["ZERO"] = new("ZERO", "Zero Customer", ImportCustomerDecisionAction.Create)
                },
                new Dictionary<string, ImportExistingCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                new DateOnly(2026, 8, 13),
                ClientOperationId: Guid.NewGuid(),
                IssueResolutions: resolutions));

            Assert.Equal(0, result.OpeningAdjustmentMovements);
            await using var verify = await factory.CreateDbContextAsync();
            var run = await verify.ImportRuns.SingleAsync(x => x.Id == result.ImportRunId);
            var json = Assert.IsType<string>(run.OpeningReconciliationChangesJson);
            Assert.Contains("\"BroughtForwardWasVerified\":true", json);
            Assert.Contains("Verified against signed opening schedule", json);
            Assert.Contains("\"SourceWorksheet\":\"Update Account\"", json);
            Assert.Contains("\"ExcelBroughtForward\":0", json);
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    [Fact]
    public async Task ExecuteAsync_creates_customer_and_atomic_cutover_movements()
    {
        var temp = Path.Combine(
            Path.GetTempPath(),
            $"bintracker-import-{Guid.NewGuid():N}.xlsx");

        await File.WriteAllBytesAsync(
            temp,
            "not-a-real-workbook-but-valid-fingerprint-input"u8.ToArray());

        try
        {
            await using var connection =
                new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var services = new ServiceCollection();
            services.AddDbContextFactory<BinTrackerDbContext>(
                options => options.UseSqlite(connection));
            services.AddBinTrackerServices();

            await using var provider =
                services.BuildServiceProvider();

            await using var scope =
                provider.CreateAsyncScope();

            var factory = scope.ServiceProvider
                .GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();

            await using (var db =
                await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();

                var admin = new UserAccount
                {
                    Username = "admin",
                    DisplayName = "Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };

                db.UserAccounts.Add(admin);
                await db.SaveChangesAsync();

                scope.ServiceProvider
                    .GetRequiredService<UserSession>()
                    .SignIn(admin);
            }

            var service = scope.ServiceProvider
                .GetRequiredService<IImportExecutionService>();

            var preflight = await service.PreflightAsync(await SourceAsync(temp));

            var analysis = Analysis(
                new ImportSnapshotCandidate(
                    "Update Account",
                    "NewCo",
                    CustomerType.Account,
                    null,
                    Out: 2,
                    In: 1,
                    BroughtForward: 10,
                    ExcelTotal: 11,
                    SourceRow: "12"));

            var result = await service.ExecuteAsync(
                new ImportExecutionRequest(
                    await SourceAsync(temp),
                    preflight.Source.Sha256,
                    analysis,
                    [
                        new ImportWorksheetMapping(
                            "Update Account",
                            ImportWorksheetRole.Source,
                            "")
                    ],
                    new Dictionary<string, int>(
                        StringComparer.OrdinalIgnoreCase),
                    new Dictionary<string, ImportCustomerDecision>(
                        StringComparer.OrdinalIgnoreCase)
                    {
                        ["NewCo"] = new(
                            "NewCo",
                            "New Company",
                            ImportCustomerDecisionAction.Create)
                    },
                    new Dictionary<string, ImportExistingCustomerDecision>(
                        StringComparer.OrdinalIgnoreCase),
                    new DateOnly(2026, 8, 13),
                    ClientOperationId: Guid.NewGuid()));

            Assert.Equal(1, result.CreatedCustomers);
            Assert.Equal(1, result.OpeningAdjustmentMovements);
            Assert.Equal(1, result.OutMovements);
            Assert.Equal(1, result.InMovements);
            Assert.Equal(3, result.MovementCount);

            await using var verify =
                await factory.CreateDbContextAsync();

            var customer = await verify.Customers
                .SingleAsync(x => x.CustomerCode == "NEWCO");

            Assert.Equal("New Company", customer.Name);

            var movements = await verify.BinMovements
                .Where(x => x.CustomerId == customer.Id)
                .OrderBy(x => x.Id)
                .ToListAsync();

            Assert.Equal(3, movements.Count);
            Assert.All(
                movements,
                movement =>
                    Assert.Equal(
                        result.ImportRunId,
                        movement.ImportRunId));

            Assert.Contains(
                movements,
                x =>
                    x.Source == MovementSource.Adjustment &&
                    x.MovementType == MovementType.Out &&
                    x.Quantity == 10);
            Assert.Contains(
                movements,
                x =>
                    x.Source == MovementSource.ExcelImport &&
                    x.MovementType == MovementType.Out &&
                    x.Quantity == 2);
            Assert.Contains(
                movements,
                x =>
                    x.Source == MovementSource.ExcelImport &&
                    x.MovementType == MovementType.In &&
                    x.Quantity == 1);

            var balance = movements.Sum(x =>
                x.MovementType == MovementType.Out
                    ? x.Quantity
                    : -x.Quantity);

            Assert.Equal(11, balance);

            var run = await verify.ImportRuns.SingleAsync();
            Assert.Equal("Completed", run.Status);
            Assert.Equal(1, run.CreatedCustomers);
            Assert.Equal(3, run.MovementCount);
            Assert.Equal(result.ImportRunId, run.Id);
            var reconciliationJson = Assert.IsType<string>(
                run.OpeningReconciliationChangesJson);
            Assert.False(string.IsNullOrWhiteSpace(reconciliationJson));
            Assert.Contains(
                "\"PreviousBinTrackerBalance\":0",
                reconciliationJson);
            Assert.Contains(
                "\"ExcelBroughtForward\":10",
                reconciliationJson);
            Assert.Contains(
                "\"ExcelTarget\":11",
                reconciliationJson);
            Assert.Contains(
                "\"OpeningAdjustment\":10",
                reconciliationJson);

            var audit = await verify.AuditEvents.SingleAsync(
                x => x.Action == "EXCEL_IMPORT_COMPLETED");
            Assert.Equal("ImportRun", audit.EntityType);
            Assert.Equal(result.ImportRunId.ToString(), audit.EntityId);
            Assert.True(audit.Succeeded);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    [Fact]
    public async Task Forced_failure_after_database_save_rolls_back_entire_import()
    {
        var temp = Path.Combine(
            Path.GetTempPath(),
            $"bintracker-import-rollback-{Guid.NewGuid():N}.xlsx");

        await File.WriteAllBytesAsync(
            temp,
            "rollback-fingerprint-input"u8.ToArray());

        try
        {
            await using var connection =
                new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var services = new ServiceCollection();

            services.AddDbContextFactory<BinTrackerDbContext>(
                options => options.UseSqlite(connection));

            services.AddBinTrackerServices();

            // Last registration wins for single-service resolution.
            services.AddSingleton<IImportExecutionFailureInjector>(
                new ThrowingImportExecutionFailureInjector(
                    ImportExecutionFailurePoint.AfterDatabaseSaveBeforeCommit));

            await using var provider =
                services.BuildServiceProvider();

            await using var scope =
                provider.CreateAsyncScope();

            var factory = scope.ServiceProvider
                .GetRequiredService<
                    IDbContextFactory<BinTrackerDbContext>>();

            await using (var db =
                await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();

                var admin = new UserAccount
                {
                    Username = "admin",
                    DisplayName = "Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };

                db.UserAccounts.Add(admin);
                await db.SaveChangesAsync();

                scope.ServiceProvider
                    .GetRequiredService<UserSession>()
                    .SignIn(admin);
            }

            await using (var baseline =
                await factory.CreateDbContextAsync())
            {
                Assert.Equal(0, await baseline.Customers.CountAsync());
                Assert.Equal(0, await baseline.BinMovements.CountAsync());
                Assert.Equal(0, await baseline.ImportRuns.CountAsync());
                Assert.DoesNotContain(
                    await baseline.AuditEvents.ToListAsync(),
                    x => x.Action == "EXCEL_IMPORT_COMPLETED");
            }

            var service = scope.ServiceProvider
                .GetRequiredService<IImportExecutionService>();

            var preflight =
                await service.PreflightAsync(await SourceAsync(temp));

            var request = new ImportExecutionRequest(
                await SourceAsync(temp),
                preflight.Source.Sha256,
                Analysis(
                    new ImportSnapshotCandidate(
                        "Update Account",
                        "RollbackCo",
                        CustomerType.Account,
                        null,
                        Out: 2,
                        In: 1,
                        BroughtForward: 10,
                        ExcelTotal: 11,
                        SourceRow: "12")),
                [
                    new ImportWorksheetMapping(
                        "Update Account",
                        ImportWorksheetRole.Source,
                        "")
                ],
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(
                    StringComparer.OrdinalIgnoreCase)
                {
                    ["RollbackCo"] = new(
                        "RollbackCo",
                        "Rollback Company",
                        ImportCustomerDecisionAction.Create)
                },
                new Dictionary<
                    string,
                    ImportExistingCustomerDecision>(
                    StringComparer.OrdinalIgnoreCase),
                new DateOnly(2026, 8, 13),
                ClientOperationId: Guid.NewGuid());

            var ex =
                await Assert.ThrowsAsync<
                    ImportExecutionInjectedFailureException>(
                    () => service.ExecuteAsync(request));

            Assert.Equal(
                ImportExecutionFailurePoint
                    .AfterDatabaseSaveBeforeCommit,
                ex.Point);

            // The injected failure happens only after ImportRun, new customer,
            // movements and completion audit have all been SaveChanges'd into
            // the transaction. None may survive transaction disposal.
            await using var verify =
                await factory.CreateDbContextAsync();

            Assert.Equal(
                0,
                await verify.Customers.CountAsync());

            Assert.Equal(
                0,
                await verify.BinMovements.CountAsync());

            Assert.Equal(
                0,
                await verify.ImportRuns.CountAsync());

            Assert.DoesNotContain(
                await verify.AuditEvents.ToListAsync(),
                x => x.Action == "EXCEL_IMPORT_COMPLETED");

            // Because the failed run left no completed fingerprint behind,
            // preflight must still permit a retry of the exact same source.
            var retryPreflight =
                await service.PreflightAsync(await SourceAsync(temp));

            Assert.True(retryPreflight.CanProceed);
            Assert.False(
                retryPreflight.ExactWorkbookPreviouslyImported);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    [Fact]
    public async Task Representable_net_succeeds_and_unrepresentable_adjustment_rolls_back_all_state()
    {
        var validFile = Path.Combine(
            Path.GetTempPath(),
            $"bintracker-import-cancelled-overflow-{Guid.NewGuid():N}.xlsx");
        var overflowFile = Path.Combine(
            Path.GetTempPath(),
            $"bintracker-import-unrepresentable-{Guid.NewGuid():N}.xlsx");
        await File.WriteAllBytesAsync(validFile, "cancelled-overflow-input"u8.ToArray());
        await File.WriteAllBytesAsync(overflowFile, "unrepresentable-input"u8.ToArray());

        try
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var services = new ServiceCollection();
            services.AddDbContextFactory<BinTrackerDbContext>(
                options => options.UseSqlite(connection));
            services.AddBinTrackerServices();

            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var factory = scope.ServiceProvider
                .GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();

            int validCustomerId;
            int overflowCustomerId;
            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();
                await DatabaseSetup.InitializeSqliteAsync(db);
                var admin = new UserAccount
                {
                    Username = "overflow-admin",
                    DisplayName = "Overflow Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };
                var validCustomer = new Customer
                {
                    CustomerCode = "VALID-NET",
                    Name = "Valid Net Customer",
                    CustomerType = CustomerType.Account
                };
                var overflowCustomer = new Customer
                {
                    CustomerCode = "OVERFLOW",
                    Name = "Overflow Customer",
                    CustomerType = CustomerType.Account
                };
                db.AddRange(admin, validCustomer, overflowCustomer);
                await db.SaveChangesAsync();
                validCustomerId = validCustomer.Id;
                overflowCustomerId = overflowCustomer.Id;
                scope.ServiceProvider.GetRequiredService<UserSession>().SignIn(admin);
            }

            var service = scope.ServiceProvider.GetRequiredService<IImportExecutionService>();
            var validSource = await SourceAsync(validFile);
            var validPreflight = await service.PreflightAsync(validSource);
            var validResult = await service.ExecuteAsync(new ImportExecutionRequest(
                validSource,
                validPreflight.Source.Sha256,
                Analysis(new ImportSnapshotCandidate(
                    "Update Account", "Valid-Net", CustomerType.Account, null,
                    Out: 1, In: 1, BroughtForward: int.MaxValue,
                    ExcelTotal: int.MaxValue, SourceRow: "12")),
                [new ImportWorksheetMapping(
                    "Update Account", ImportWorksheetRole.Source, "")],
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportExistingCustomerDecision>(
                    StringComparer.OrdinalIgnoreCase)
                {
                    ["Valid-Net"] = new(
                        "Valid-Net",
                        ImportExistingCustomerDecisionAction.AcceptMatch,
                        validCustomerId,
                        "VALID-NET",
                        "Valid Net Customer")
                },
                new DateOnly(2026, 8, 13),
                ClientOperationId: Guid.NewGuid()));

            await using (var verifyValid = await factory.CreateDbContextAsync())
            {
                var net = await verifyValid.BinMovements
                    .Where(x => x.ImportRunId == validResult.ImportRunId)
                    .SumAsync(x => x.MovementType == MovementType.Out
                        ? (long)x.Quantity
                        : -(long)x.Quantity);
                Assert.Equal(int.MaxValue, net);
            }

            var overflowSource = await SourceAsync(overflowFile);
            var overflowPreflight = await service.PreflightAsync(overflowSource);
            var overflowRequest = new ImportExecutionRequest(
                overflowSource,
                overflowPreflight.Source.Sha256,
                Analysis(new ImportSnapshotCandidate(
                    "Update Account", "Overflow", CustomerType.Account, null,
                    Out: 1, In: 1, BroughtForward: int.MinValue,
                    ExcelTotal: int.MinValue, SourceRow: "13")),
                [new ImportWorksheetMapping(
                    "Update Account", ImportWorksheetRole.Source, "")],
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportExistingCustomerDecision>(
                    StringComparer.OrdinalIgnoreCase)
                {
                    ["Overflow"] = new(
                        "Overflow",
                        ImportExistingCustomerDecisionAction.AcceptMatch,
                        overflowCustomerId,
                        "OVERFLOW",
                        "Overflow Customer")
                },
                new DateOnly(2026, 8, 14),
                ClientOperationId: Guid.NewGuid());

            await Assert.ThrowsAsync<OverflowException>(() =>
                service.ExecuteAsync(overflowRequest));

            await using var verify = await factory.CreateDbContextAsync();
            Assert.Single(await verify.ImportRuns.ToListAsync());
            Assert.Equal(3, await verify.BinMovements.CountAsync());
            Assert.Empty(await verify.MovementBatches.ToListAsync());
            Assert.Single(await verify.AuditEvents
                .Where(x => x.Action == "EXCEL_IMPORT_COMPLETED")
                .ToListAsync());
            Assert.DoesNotContain(await verify.ImportRuns.ToListAsync(),
                x => x.SourceFileName == Path.GetFileName(overflowFile));
            Assert.Equal(2, await verify.Customers.CountAsync());
            Assert.Equal(1, await verify.UserAccounts.CountAsync());
        }
        finally
        {
            if (File.Exists(validFile))
                File.Delete(validFile);
            if (File.Exists(overflowFile))
                File.Delete(overflowFile);
        }
    }

    [Fact]
    public async Task Import_provenance_is_relational_and_non_import_movements_remain_unlinked()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var services = new ServiceCollection();

        services.AddDbContextFactory<BinTrackerDbContext>(
            options => options.UseSqlite(connection));

        services.AddBinTrackerServices();

        await using var provider =
            services.BuildServiceProvider();

        await using var scope =
            provider.CreateAsyncScope();

        var factory = scope.ServiceProvider
            .GetRequiredService<
                IDbContextFactory<BinTrackerDbContext>>();

        await using var db =
            await factory.CreateDbContextAsync();

        await db.Database.EnsureCreatedAsync();
        await DatabaseSetup.InitializeSqliteAsync(db);

        var customer = new Customer
        {
            CustomerCode = "MANUAL",
            Name = "Manual Customer",
            CustomerType = CustomerType.Account
        };

        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        db.BinMovements.Add(new BinMovement
        {
            MovementDate = new DateOnly(2026, 8, 13),
            MovementType = MovementType.Out,
            Source = MovementSource.Manual,
            CustomerId = customer.Id,
            ContainerTypeId = 1,
            Quantity = 1,
            CreatedBy = "tester"
        });

        await db.SaveChangesAsync();

        var movement =
            await db.BinMovements
                .AsNoTracking()
                .SingleAsync();

        Assert.Null(movement.ImportRunId);
    }

    [Fact]
    public async Task Changed_workbook_same_cutover_replaces_only_prior_import_movements()
    {
        var firstFile = Path.Combine(
            Path.GetTempPath(),
            $"bintracker-replace-a-{Guid.NewGuid():N}.xlsx");
        var correctedFile = Path.Combine(
            Path.GetTempPath(),
            $"bintracker-replace-b-{Guid.NewGuid():N}.xlsx");

        await File.WriteAllBytesAsync(firstFile, "first-workbook"u8.ToArray());
        await File.WriteAllBytesAsync(correctedFile, "corrected-workbook"u8.ToArray());

        try
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var services = new ServiceCollection();
            services.AddDbContextFactory<BinTrackerDbContext>(
                options => options.UseSqlite(connection));
            services.AddBinTrackerServices();

            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();

            var factory = scope.ServiceProvider
                .GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();

            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();
                await DatabaseSetup.InitializeSqliteAsync(db);

                var admin = new UserAccount
                {
                    Username = "admin",
                    DisplayName = "Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };
                db.UserAccounts.Add(admin);
                await db.SaveChangesAsync();
                scope.ServiceProvider.GetRequiredService<UserSession>().SignIn(admin);
            }

            var service = scope.ServiceProvider.GetRequiredService<IImportExecutionService>();
            var cutover = new DateOnly(2026, 8, 14);

            var firstPreflight = await service.PreflightAsync(await SourceAsync(firstFile), cutover);
            var firstResult = await service.ExecuteAsync(
                new ImportExecutionRequest(
                    await SourceAsync(firstFile),
                    firstPreflight.Source.Sha256,
                    Analysis(new ImportSnapshotCandidate(
                        "Update Account", "ReplaceCo", CustomerType.Account, null,
                        Out: 1, In: 0, BroughtForward: 10, ExcelTotal: 11, SourceRow: "12")),
                    [new ImportWorksheetMapping("Update Account", ImportWorksheetRole.Source, "")],
                    new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase),
                    new Dictionary<string, ImportCustomerDecision>(StringComparer.OrdinalIgnoreCase)
                    {
                        ["ReplaceCo"] = new(
                            "ReplaceCo", "Replace Company",
                            ImportCustomerDecisionAction.Create)
                    },
                    new Dictionary<string, ImportExistingCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                    cutover,
                    ClientOperationId: Guid.NewGuid()));

            int customerId;
            await using (var db = await factory.CreateDbContextAsync())
            {
                var customer = await db.Customers.SingleAsync(x => x.CustomerCode == "REPLACECO");
                customerId = customer.Id;

                db.BinMovements.AddRange(
                    new BinMovement
                    {
                        MovementDate = cutover,
                        MovementType = MovementType.Out,
                        Source = MovementSource.Manual,
                        CustomerId = customer.Id,
                        ContainerTypeId = 1,
                        Quantity = 2,
                        CreatedBy = "admin"
                    },
                    new BinMovement
                    {
                        MovementDate = cutover.AddDays(1),
                        MovementType = MovementType.Out,
                        Source = MovementSource.Manual,
                        CustomerId = customer.Id,
                        ContainerTypeId = 1,
                        Quantity = 4,
                        CreatedBy = "admin"
                    });
                await db.SaveChangesAsync();
            }

            // Step 4 UI must supply the cutover date to preflight. Without
            // it, the backend execution guard would reject the import later
            // but the UI could not surface Replace/Correct beforehand.
            var correctedPreflight =
                await service.PreflightAsync(
                    await SourceAsync(correctedFile),
                    cutover);

            Assert.True(correctedPreflight.CanProceed);
            Assert.True(correctedPreflight.RequiresReplacement);
            Assert.False(
                correctedPreflight.ExactWorkbookPreviouslyImported);
            Assert.Equal(
                firstResult.ImportRunId,
                correctedPreflight.PreviousCutoverRun!.ImportRunId);

            var correctedRequest = new ImportExecutionRequest(
                await SourceAsync(correctedFile),
                correctedPreflight.Source.Sha256,
                Analysis(new ImportSnapshotCandidate(
                    "Update Account", "ReplaceCo", CustomerType.Account, null,
                    Out: 2, In: 0, BroughtForward: 10, ExcelTotal: 12, SourceRow: "12")),
                [new ImportWorksheetMapping("Update Account", ImportWorksheetRole.Source, "")],
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportExistingCustomerDecision>(StringComparer.OrdinalIgnoreCase)
                {
                    ["ReplaceCo"] = new ImportExistingCustomerDecision(
                        "ReplaceCo",
                        ImportExistingCustomerDecisionAction.AcceptMatch,
                        customerId,
                        "REPLACECO",
                        "Replace Company")
                },
                cutover,
                ImportExecutionMode.ReplacePreviousCutover,
                firstResult.ImportRunId,
                Guid.NewGuid());

            var sameCutoverNewImport = correctedRequest with
            {
                Mode = ImportExecutionMode.NewImport,
                PreviousImportRunId = null,
                ClientOperationId = Guid.NewGuid()
            };
            var sameCutoverFailure = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ExecuteAsync(sameCutoverNewImport));
            Assert.Contains("Replace/Correct", sameCutoverFailure.Message);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CompareReplacementAsync(correctedRequest with
                {
                    Mode = ImportExecutionMode.NewImport
                }));
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CompareReplacementAsync(correctedRequest with
                {
                    PreviousImportRunId = null
                }));

            var session = scope.ServiceProvider.GetRequiredService<UserSession>();
            await using (var db = await factory.CreateDbContextAsync())
            {
                var user = new UserAccount
                {
                    Username = "operator",
                    DisplayName = "Operator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Operator,
                    IsActive = true
                };
                db.UserAccounts.Add(user);
                await db.SaveChangesAsync();
                session.SignIn(user);
            }

            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.CompareReplacementAsync(correctedRequest));
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
                service.ExecuteAsync(correctedRequest));

            await using (var db = await factory.CreateDbContextAsync())
            {
                session.SignIn(await db.UserAccounts.SingleAsync(x => x.Username == "admin"));
            }

            int runCountBeforeComparison;
            int movementCountBeforeComparison;
            int auditCountBeforeComparison;
            await using (var db = await factory.CreateDbContextAsync())
            {
                runCountBeforeComparison = await db.ImportRuns.CountAsync();
                movementCountBeforeComparison = await db.BinMovements.CountAsync();
                auditCountBeforeComparison = await db.AuditEvents.CountAsync();
            }

            var comparison = await service.CompareReplacementAsync(correctedRequest);

            var difference = Assert.Single(comparison.Differences);
            Assert.Equal(1, comparison.ChangedPositionCount);
            Assert.Equal(firstResult.ImportRunId, comparison.PreviousRun.ImportRunId);
            Assert.Equal(cutover, comparison.PreviousRun.CutoverDate);
            Assert.Equal(2, comparison.PreviousMovementCount);
            Assert.Equal(2, comparison.ProposedMovementCount);
            Assert.Equal("REPLACECO", difference.CustomerCode);
            Assert.Equal("Blue Bin", difference.Container);
            Assert.Equal(11, difference.PreviousNetEffect);
            Assert.Equal(12, difference.ProposedNetEffect);
            Assert.Equal(1, difference.Difference);
            Assert.Null(scope.ServiceProvider.GetService<IOperationalMovementProjectionAuthority>());
            await using (var command = connection.CreateCommand())
            {
                command.CommandText =
                    "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='LogicalMovementBatches';";
                Assert.Equal(0L, Convert.ToInt64(await command.ExecuteScalarAsync()));
            }

            await using (var db = await factory.CreateDbContextAsync())
            {
                Assert.Equal(runCountBeforeComparison, await db.ImportRuns.CountAsync());
                Assert.Equal(movementCountBeforeComparison, await db.BinMovements.CountAsync());
                Assert.Equal(auditCountBeforeComparison, await db.AuditEvents.CountAsync());

                var previousRun = await db.ImportRuns.SingleAsync(x => x.Id == firstResult.ImportRunId);
                previousRun.Status = "Replaced";
                await db.SaveChangesAsync();
            }

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.CompareReplacementAsync(correctedRequest));
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.ExecuteAsync(correctedRequest));

            await using (var db = await factory.CreateDbContextAsync())
            {
                var previousRun = await db.ImportRuns.SingleAsync(x => x.Id == firstResult.ImportRunId);
                previousRun.Status = "Completed";
                await db.SaveChangesAsync();
            }

            var correctedResult = await service.ExecuteAsync(correctedRequest);

            await using var verify = await factory.CreateDbContextAsync();

            var oldRun = await verify.ImportRuns.SingleAsync(x => x.Id == firstResult.ImportRunId);
            var newRun = await verify.ImportRuns.SingleAsync(x => x.Id == correctedResult.ImportRunId);

            Assert.Equal("Replaced", oldRun.Status);
            Assert.Null(oldRun.CurrentCutoverDate);
            Assert.Equal(cutover, newRun.CurrentCutoverDate);
            Assert.Equal(firstResult.ImportRunId, newRun.ReplacesImportRunId);
            Assert.False(string.IsNullOrWhiteSpace(newRun.CorrectionChangesJson));
            Assert.Contains(
                "\"Difference\":1",
                newRun.CorrectionChangesJson);

            Assert.Equal(
                0,
                await verify.BinMovements.CountAsync(
                    x => x.ImportRunId == firstResult.ImportRunId));

            Assert.True(
                await verify.BinMovements.AnyAsync(
                    x => x.ImportRunId == correctedResult.ImportRunId));

            var manualMovements = await verify.BinMovements
                .Where(x => x.Source == MovementSource.Manual)
                .OrderBy(x => x.MovementDate)
                .ToListAsync();

            Assert.Equal(2, manualMovements.Count);
            Assert.All(
                manualMovements,
                x => Assert.Null(x.ImportRunId));
            Assert.Equal(2, manualMovements[0].Quantity);
            Assert.Equal(4, manualMovements[1].Quantity);

            var finalBalance = await verify.BinMovements
                .Where(x =>
                    x.CustomerId == customerId &&
                    x.ContainerTypeId == 1)
                .SumAsync(x =>
                    x.MovementType == MovementType.Out
                        ? x.Quantity
                        : -x.Quantity);

            // Corrected workbook position 12 + same-day Manual 2 +
            // next-day Manual 4.
            Assert.Equal(18, finalBalance);

            await using var schemaCommand = connection.CreateCommand();
            schemaCommand.CommandText =
                "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='LogicalMovementBatches';";
            Assert.Equal(0L, Convert.ToInt64(await schemaCommand.ExecuteScalarAsync()));
        }
        finally
        {
            if (File.Exists(firstFile)) File.Delete(firstFile);
            if (File.Exists(correctedFile)) File.Delete(correctedFile);
        }
    }

    [Fact]
    public async Task New_import_reconciliation_uses_the_whole_raw_ledger_without_a_cutover_boundary()
    {
        var temp = Path.Combine(
            Path.GetTempPath(),
            $"bintracker-import-all-dates-{Guid.NewGuid():N}.xlsx");

        await File.WriteAllBytesAsync(temp, "all-dates-source"u8.ToArray());

        try
        {
            await using var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var services = new ServiceCollection();
            services.AddDbContextFactory<BinTrackerDbContext>(
                options => options.UseSqlite(connection));
            services.AddBinTrackerServices();

            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();
            var factory = scope.ServiceProvider
                .GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();

            int customerId;
            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();
                await DatabaseSetup.InitializeSqliteAsync(db);

                var admin = new UserAccount
                {
                    Username = "admin",
                    DisplayName = "Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };
                var customer = new Customer
                {
                    CustomerCode = "EXISTING",
                    Name = "Existing Customer",
                    CustomerType = CustomerType.Account,
                    IsActive = true
                };
                db.AddRange(admin, customer);
                await db.SaveChangesAsync();
                customerId = customer.Id;

                db.BinMovements.Add(new BinMovement
                {
                    MovementDate = new DateOnly(2026, 8, 20),
                    MovementType = MovementType.Out,
                    Source = MovementSource.Manual,
                    CustomerId = customerId,
                    ContainerTypeId = 1,
                    Quantity = 3,
                    CreatedBy = "admin"
                });
                await db.SaveChangesAsync();
                scope.ServiceProvider.GetRequiredService<UserSession>().SignIn(admin);
            }

            var service = scope.ServiceProvider.GetRequiredService<IImportExecutionService>();
            var source = await SourceAsync(temp);
            var preflight = await service.PreflightAsync(source);
            var result = await service.ExecuteAsync(new ImportExecutionRequest(
                source,
                preflight.Source.Sha256,
                Analysis(new ImportSnapshotCandidate(
                    "Update Account", "Existing", CustomerType.Account, null,
                    Out: 2, In: 0, BroughtForward: 10, ExcelTotal: 12, SourceRow: "12")),
                [new ImportWorksheetMapping("Update Account", ImportWorksheetRole.Source, "")],
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportExistingCustomerDecision>(StringComparer.OrdinalIgnoreCase)
                {
                    ["Existing"] = new(
                        "Existing",
                        ImportExistingCustomerDecisionAction.AcceptMatch,
                        customerId,
                        "EXISTING",
                        "Existing Customer")
                },
                new DateOnly(2026, 8, 14),
                ClientOperationId: Guid.NewGuid()));

            Assert.Equal(1, result.OpeningAdjustmentMovements);
            await using var verify = await factory.CreateDbContextAsync();
            var adjustment = await verify.BinMovements.SingleAsync(
                x => x.ImportRunId == result.ImportRunId &&
                     x.Source == MovementSource.Adjustment);
            Assert.Equal(7, adjustment.Quantity);
            Assert.Equal(MovementType.Out, adjustment.MovementType);

            var run = await verify.ImportRuns.SingleAsync(x => x.Id == result.ImportRunId);
            Assert.Contains(
                "\"PreviousBinTrackerBalance\":3",
                Assert.IsType<string>(run.OpeningReconciliationChangesJson));
        }
        finally
        {
            if (File.Exists(temp)) File.Delete(temp);
        }
    }

    [Fact]
    public async Task Exact_completed_workbook_is_blocked_on_second_execute()
    {
        var temp = Path.Combine(
            Path.GetTempPath(),
            $"bintracker-import-{Guid.NewGuid():N}.xlsx");

        await File.WriteAllBytesAsync(
            temp,
            "same-source"u8.ToArray());

        try
        {
            await using var connection =
                new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();

            var services = new ServiceCollection();
            services.AddDbContextFactory<BinTrackerDbContext>(
                options => options.UseSqlite(connection));
            services.AddBinTrackerServices();

            await using var provider =
                services.BuildServiceProvider();
            await using var scope =
                provider.CreateAsyncScope();

            var factory = scope.ServiceProvider
                .GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();

            await using (var db =
                await factory.CreateDbContextAsync())
            {
                await db.Database.EnsureCreatedAsync();

                var admin = new UserAccount
                {
                    Username = "admin",
                    DisplayName = "Administrator",
                    PasswordHash = "x",
                    PasswordSalt = "x",
                    Role = UserRole.Administrator,
                    IsActive = true
                };

                db.UserAccounts.Add(admin);
                await db.SaveChangesAsync();

                scope.ServiceProvider
                    .GetRequiredService<UserSession>()
                    .SignIn(admin);
            }

            var service = scope.ServiceProvider
                .GetRequiredService<IImportExecutionService>();

            var preflight = await service.PreflightAsync(await SourceAsync(temp));

            var request = new ImportExecutionRequest(
                await SourceAsync(temp),
                preflight.Source.Sha256,
                Analysis(
                    new ImportSnapshotCandidate(
                        "Update Account",
                        "NewCo",
                        CustomerType.Account,
                        null,
                        Out: 0,
                        In: 0,
                        BroughtForward: 1,
                        ExcelTotal: 1,
                        SourceRow: "12")),
                [
                    new ImportWorksheetMapping(
                        "Update Account",
                        ImportWorksheetRole.Source,
                        "")
                ],
                new Dictionary<string, int>(
                    StringComparer.OrdinalIgnoreCase),
                new Dictionary<string, ImportCustomerDecision>(
                    StringComparer.OrdinalIgnoreCase)
                {
                    ["NewCo"] = new(
                        "NewCo",
                        "New Company",
                        ImportCustomerDecisionAction.Create)
                },
                new Dictionary<string, ImportExistingCustomerDecision>(
                    StringComparer.OrdinalIgnoreCase),
                new DateOnly(2026, 8, 13),
                ClientOperationId: Guid.NewGuid());

            var first = await service.ExecuteAsync(request);

            // A network/client retry of the same command must be idempotent.
            var retry = await service.ExecuteAsync(request);
            Assert.Equal(first.ImportRunId, retry.ImportRunId);

            var changedPayload = request with
            {
                Mappings =
                [
                    new ImportWorksheetMapping(
                        "Update Account",
                        ImportWorksheetRole.Source,
                        "Different exclusion reason")
                ]
            };

            var payloadConflict = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ExecuteAsync(changedPayload));
            Assert.Contains("different import request", payloadConflict.Message);

            // A genuinely new command using the same exact source is not a retry
            // and must remain blocked by the database-backed source-hash invariant.
            var newOperation = request with
            {
                ClientOperationId = Guid.NewGuid()
            };

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ExecuteAsync(newOperation));

            Assert.Contains(
                "already been imported",
                ex.Message,
                StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    private sealed class ThrowingImportExecutionFailureInjector(
        ImportExecutionFailurePoint failurePoint)
        : IImportExecutionFailureInjector
    {
        public Task ReachAsync(
            ImportExecutionFailurePoint point,
            CancellationToken cancellationToken = default)
        {
            if (point == failurePoint)
            {
                throw new ImportExecutionInjectedFailureException(
                    point);
            }

            return Task.CompletedTask;
        }
    }

    private sealed class ImportExecutionInjectedFailureException(
        ImportExecutionFailurePoint point)
        : Exception(
            $"Injected import failure at {point}.")
    {
        public ImportExecutionFailurePoint Point { get; } =
            point;
    }

    private static ExcelImportAnalysis Analysis(
        params ImportSnapshotCandidate[] snapshots)
    {
        var customers = snapshots
            .Select(x => new ImportCustomerCandidate(
                x.Worksheet,
                x.CustomerCode,
                x.CustomerType,
                "A1"))
            .ToArray();

        return new ExcelImportAnalysis(
            new ImportSourceDocument(
                "test.xlsx",
                new byte[] { 1 },
                "test.xlsx"),
            [
                new ImportWorksheetAnalysis(
                    "Update Account",
                    10,
                    7,
                    1,
                    customers.Length,
                    "Detected")
            ],
            customers,
            snapshots,
            []);
    }

    private static string LegacyRequestFingerprint(
        ImportExecutionRequest request,
        string sourceSha256)
    {
        static object[] Ordered<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> values)
            where TKey : notnull => values
                .OrderBy(x => x.Key?.ToString(), StringComparer.Ordinal)
                .Select(x => (object)new { Key = x.Key, Value = x.Value })
                .ToArray();

        var canonical = JsonSerializer.Serialize(new
        {
            SourceSha256 = sourceSha256.ToUpperInvariant(),
            request.CutoverDate,
            request.Mode,
            request.PreviousImportRunId,
            Mappings = request.Mappings
                .OrderBy(x => x.Worksheet, StringComparer.Ordinal)
                .ThenBy(x => x.Role)
                .Select(x => new { x.Worksheet, x.Role, x.Reason })
                .ToArray(),
            ContainerTokenMappings = Ordered(request.ContainerTokenMappings),
            CustomerDecisions = Ordered(request.CustomerDecisions),
            ExistingCustomerDecisions = Ordered(request.ExistingCustomerDecisions)
        });

        return Convert.ToHexString(
            SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(canonical)));
    }

    private static async Task<ImportSourceDocument> SourceAsync(string path)
    {
        var info = new FileInfo(path);
        return new ImportSourceDocument(
            info.Name,
            await File.ReadAllBytesAsync(path),
            info.FullName,
            info.LastWriteTimeUtc);
    }

}
