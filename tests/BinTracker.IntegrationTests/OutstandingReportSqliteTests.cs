using BinTracker.Core;
using BinTracker.Data;
using BinTracker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BinTracker.IntegrationTests;

public sealed class OutstandingReportSqliteTests
{
    [Fact]
    public async Task As_of_date_excludes_future_movements_and_keeps_containers_separate()
    {
        await using var scope =
            await CreateScopeAsync();

        var factory = scope.ServiceProvider
            .GetRequiredService<
                IDbContextFactory<BinTrackerDbContext>>();

        int customerId;
        await using (var db =
                     await factory.CreateDbContextAsync())
        {
            var customer = new Customer
            {
                CustomerCode = "AEGIR",
                Name = "AEGIR",
                CustomerType = CustomerType.Account,
                IsActive = true
            };

            db.Customers.Add(customer);
            await db.SaveChangesAsync();
            customerId = customer.Id;
        }

        // Blue: 10 OUT - 3 IN = 7 as at 10 Aug; Yellow remains separate.
        await SaveSingleAsync(scope, new(2026, 8, 5), MovementType.Out, customerId, 1, 10);
        await SaveSingleAsync(scope, new(2026, 8, 10), MovementType.In, customerId, 1, 3);
        await SaveSingleAsync(scope, new(2026, 8, 9), MovementType.Out, customerId, 3, 4);
        // Future relative to the report date; must not appear.
        await SaveSingleAsync(scope, new(2026, 8, 11), MovementType.Out, customerId, 1, 100);

        var service = scope.ServiceProvider
            .GetRequiredService<IOutstandingReportService>();

        var result = await service.QueryAsync(
            new OutstandingReportQuery(
                new DateOnly(2026, 8, 10)));

        Assert.Equal(2, result.Rows.Count);

        var blue = Assert.Single(
            result.Rows,
            x => x.ContainerTypeId == 1);
        Assert.Equal(7, blue.Balance);
        Assert.Equal(
            new DateOnly(2026, 8, 10),
            blue.LastMovementDate);

        var yellow = Assert.Single(
            result.Rows,
            x => x.ContainerTypeId == 3);
        Assert.Equal(4, yellow.Balance);

        Assert.Equal(
            new[] { 1, 3 },
            result.Rows
                .Where(x => x.CustomerCode == "AEGIR")
                .Select(x => x.ContainerTypeId)
                .ToArray());

        Assert.DoesNotContain(
            result.Rows,
            x => x.Balance == 107);
    }

    [Fact]
    public async Task Credits_are_hidden_by_default_and_optional_when_requested()
    {
        await using var scope =
            await CreateScopeAsync();

        var factory = scope.ServiceProvider
            .GetRequiredService<
                IDbContextFactory<BinTrackerDbContext>>();

        int customerId;
        await using (var db =
                     await factory.CreateDbContextAsync())
        {
            var customer = new Customer
            {
                CustomerCode = "CREDIT",
                Name = "Credit Customer",
                CustomerType = CustomerType.CashCod,
                IsActive = true
            };

            db.Customers.Add(customer);
            await db.SaveChangesAsync();
            customerId = customer.Id;
        }

        await SaveSingleAsync(scope, new(2026, 8, 10), MovementType.In, customerId, 1, 5);

        var service = scope.ServiceProvider
            .GetRequiredService<IOutstandingReportService>();

        var defaultResult = await service.QueryAsync(
            new OutstandingReportQuery(
                new DateOnly(2026, 8, 10)));

        Assert.Empty(defaultResult.Rows);

        var withCredits = await service.QueryAsync(
            new OutstandingReportQuery(
                new DateOnly(2026, 8, 10),
                BalanceFilter: OutstandingBalanceFilter.AllNonZero));

        var row = Assert.Single(withCredits.Rows);
        Assert.Equal(-5, row.Balance);
        Assert.Equal("5 CREDIT", row.PositionText);

        var creditsOnly = await service.QueryAsync(
            new OutstandingReportQuery(
                new DateOnly(2026, 8, 10),
                BalanceFilter: OutstandingBalanceFilter.CreditsOnly));

        var creditRow = Assert.Single(creditsOnly.Rows);
        Assert.Equal(-5, creditRow.Balance);
        Assert.Equal(0, creditsOnly.OutstandingPositionCount);
        Assert.Equal(1, creditsOnly.CreditPositionCount);
    }

    [Fact]
    public async Task Search_container_and_inactive_filters_are_applied()
    {
        await using var scope =
            await CreateScopeAsync();

        var factory = scope.ServiceProvider
            .GetRequiredService<
                IDbContextFactory<BinTrackerDbContext>>();

        int activeId;
        int inactiveId;
        await using (var db =
                     await factory.CreateDbContextAsync())
        {
            var active = new Customer
            {
                CustomerCode = "ALPHA",
                Name = "Alpha Customer",
                CustomerType = CustomerType.Account,
                IsActive = true
            };
            var inactive = new Customer
            {
                CustomerCode = "BETA",
                Name = "Beta Customer",
                CustomerType = CustomerType.Account,
                IsActive = true
            };

            db.Customers.AddRange(active, inactive);
            await db.SaveChangesAsync();
            activeId = active.Id;
            inactiveId = inactive.Id;
        }

        await SaveSingleAsync(scope, new(2026, 8, 1), MovementType.Out, activeId, 1, 2);
        await SaveSingleAsync(scope, new(2026, 8, 1), MovementType.Out, activeId, 3, 3);
        await SaveSingleAsync(scope, new(2026, 8, 1), MovementType.Out, inactiveId, 1, 4);
        await using (var db = await factory.CreateDbContextAsync())
        {
            (await db.Customers.SingleAsync(x => x.Id == inactiveId)).IsActive = false;
            await db.SaveChangesAsync();
        }

        var service = scope.ServiceProvider
            .GetRequiredService<IOutstandingReportService>();

        var result = await service.QueryAsync(
            new OutstandingReportQuery(
                new DateOnly(2026, 8, 2),
                CustomerSearch: "alp",
                ContainerTypeId: 1,
                IncludeInactiveCustomers: false));

        var row = Assert.Single(result.Rows);
        Assert.Equal("ALPHA", row.CustomerCode);
        Assert.Equal(1, row.ContainerTypeId);
        Assert.Equal(2, row.Balance);
    }

    [Fact]
    public async Task Metadata_order_totals_inactive_and_zero_semantics_are_preserved()
    {
        await using var scope = await CreateScopeAsync();
        var factory = scope.ServiceProvider
            .GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();
        var asOfDate = new DateOnly(2026, 8, 10);

        int alphaId;
        int zuluId;
        await using (var db = await factory.CreateDbContextAsync())
        {
            var alpha = new Customer
            {
                CustomerCode = "ALPHA-01",
                Name = "Alpha Customer",
                CustomerType = CustomerType.CashCod,
                IsActive = true
            };
            var zulu = new Customer
            {
                CustomerCode = "ZULU-01",
                Name = "Zulu Customer",
                CustomerType = CustomerType.Account,
                IsActive = true
            };
            db.Customers.AddRange(alpha, zulu);
            await db.SaveChangesAsync();
            alphaId = alpha.Id;
            zuluId = zulu.Id;
        }

        await SaveSingleAsync(scope, new(2026, 8, 8), MovementType.Out, alphaId, 2, 2);
        await SaveSingleAsync(scope, new(2026, 8, 9), MovementType.In, alphaId, 2, 4);
        await SaveSingleAsync(scope, new(2026, 8, 7), MovementType.Out, alphaId, 1, 4);
        await SaveSingleAsync(scope, new(2026, 8, 6), MovementType.Out, alphaId, 3, 3);
        await SaveSingleAsync(scope, new(2026, 8, 10), MovementType.In, alphaId, 3, 3);
        await SaveSingleAsync(scope, new(2026, 8, 5), MovementType.Out, zuluId, 1, 1);
        await using (var db = await factory.CreateDbContextAsync())
        {
            (await db.Customers.SingleAsync(x => x.Id == alphaId)).IsActive = false;
            (await db.ContainerTypes.SingleAsync(x => x.Id == 2)).IsActive = false;
            await db.SaveChangesAsync();
        }

        var service = scope.ServiceProvider.GetRequiredService<IOutstandingReportService>();
        var result = await service.QueryAsync(new OutstandingReportQuery(
            asOfDate,
            BalanceFilter: OutstandingBalanceFilter.AllNonZero));

        Assert.Equal(asOfDate, result.AsOfDate);
        Assert.Equal(OutstandingBalanceFilter.AllNonZero, result.BalanceFilter);
        Assert.Equal(2, result.OutstandingPositionCount);
        Assert.Equal(1, result.CreditPositionCount);
        Assert.Collection(
            result.Rows,
            row => Assert.Equal(
                ("ALPHA-01", "Alpha Customer", CustomerType.CashCod, false,
                    1, "Blue Bin", 1, 4, new DateOnly(2026, 8, 7)),
                (row.CustomerCode, row.CustomerName, row.CustomerType, row.IsActive,
                    row.ContainerTypeId, row.ContainerType, row.ContainerDisplayOrder,
                    row.Balance, row.LastMovementDate)),
            row => Assert.Equal(
                ("ALPHA-01", "Alpha Customer", CustomerType.CashCod, false,
                    2, "Small Bin", 2, -2, new DateOnly(2026, 8, 9)),
                (row.CustomerCode, row.CustomerName, row.CustomerType, row.IsActive,
                    row.ContainerTypeId, row.ContainerType, row.ContainerDisplayOrder,
                    row.Balance, row.LastMovementDate)),
            row => Assert.Equal(
                ("ZULU-01", "Zulu Customer", CustomerType.Account, true,
                    1, "Blue Bin", 1, 1, new DateOnly(2026, 8, 5)),
                (row.CustomerCode, row.CustomerName, row.CustomerType, row.IsActive,
                    row.ContainerTypeId, row.ContainerType, row.ContainerDisplayOrder,
                    row.Balance, row.LastMovementDate)));
        Assert.DoesNotContain(result.Rows, row => row.ContainerTypeId == 3);

        Assert.Collection(
            result.ContainerTotals,
            total => Assert.Equal(
                (1, "Blue Bin", 1, 5, 0, 2),
                (total.ContainerTypeId, total.ContainerType, total.DisplayOrder,
                    total.OutstandingQuantity, total.CreditQuantity, total.PositionCount)),
            total => Assert.Equal(
                (2, "Small Bin", 2, 0, 2, 1),
                (total.ContainerTypeId, total.ContainerType, total.DisplayOrder,
                    total.OutstandingQuantity, total.CreditQuantity, total.PositionCount)));

        var activeOnly = await service.QueryAsync(new OutstandingReportQuery(
            asOfDate,
            BalanceFilter: OutstandingBalanceFilter.AllNonZero,
            IncludeInactiveCustomers: false));
        Assert.Equal("ZULU-01", Assert.Single(activeOnly.Rows).CustomerCode);
    }

    [Fact]
    public async Task Balance_narrowing_overflow_fails_closed()
    {
        await using var scope = await CreateScopeAsync();
        var factory = scope.ServiceProvider
            .GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();

        int customerId;
        await using (var db = await factory.CreateDbContextAsync())
        {
            var customer = new Customer
            {
                CustomerCode = "OVERFLOW",
                Name = "Overflow Customer",
                IsActive = true
            };
            db.Customers.Add(customer);
            await db.SaveChangesAsync();
            customerId = customer.Id;
        }

        await SaveBatchAsync(scope, new(2026, 8, 10), customerId, 1, int.MaxValue);
        await SaveBatchAsync(scope, new(2026, 8, 10), customerId, 1, 1);

        var service = scope.ServiceProvider.GetRequiredService<IOutstandingReportService>();
        await Assert.ThrowsAsync<OverflowException>(() => service.QueryAsync(
            new OutstandingReportQuery(
                new DateOnly(2026, 8, 10),
                BalanceFilter: OutstandingBalanceFilter.AllNonZero)));
    }

    private static Task<SaveSingleMovementResult> SaveSingleAsync(
        TestScope scope,
        DateOnly date,
        MovementType direction,
        int customerId,
        int containerTypeId,
        int quantity) =>
        scope.ServiceProvider.GetRequiredService<IMovementService>().SaveSingleAsync(new(
            Guid.NewGuid(), date, direction, customerId, containerTypeId, quantity,
            "outstanding report test", null));

    private static Task<SaveMovementBatchResult> SaveBatchAsync(
        TestScope scope,
        DateOnly date,
        int customerId,
        int containerTypeId,
        int quantity) =>
        scope.ServiceProvider.GetRequiredService<IMovementService>().SaveBatchAsync(new(
            Guid.NewGuid(), date, MovementType.Out, "outstanding report overflow",
            [new(customerId, containerTypeId, quantity, null, null)]));

    private static async Task<TestScope> CreateScopeAsync()
    {
        var root = Path.Combine(
            Path.GetTempPath(),
            $"BinTracker-outstanding-{Guid.NewGuid():N}");
        var databasePath = Path.Combine(root, "active", "BinTracker.db");
        Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);

        var services = new ServiceCollection();
        services.AddBinTrackerData(new DatabaseSettings
        {
            Provider = DatabaseProvider.Sqlite,
            ConnectionString = $"Data Source={databasePath};Cache=Shared;Pooling=False"
        }, Path.Combine(root, "backups"), Path.Combine(root, "locks"),
            Path.Combine(root, "control", "pending-database-operation.json"));
        services.AddBinTrackerServices();
        services.AddTestAuthenticatedUserContext(UserRole.Operator);

        var provider = services.BuildServiceProvider();
        var session = await DatabaseSetup.InitializeAsync(provider);
        var scope = provider.CreateAsyncScope();
        return new(root, provider, session, scope);
    }

    private sealed class TestScope(
        string root,
        ServiceProvider provider,
        StartupDatabaseSession session,
        AsyncServiceScope scope) : IAsyncDisposable
    {
        public IServiceProvider ServiceProvider => scope.ServiceProvider;

        public async ValueTask DisposeAsync()
        {
            await scope.DisposeAsync();
            session.Dispose();
            await provider.DisposeAsync();
            if (Directory.Exists(root))
                Directory.Delete(root, recursive: true);
        }
    }
}
