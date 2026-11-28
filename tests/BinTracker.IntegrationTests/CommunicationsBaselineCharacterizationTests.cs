using BinTracker.Core;
using BinTracker.Data;
using BinTracker.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace BinTracker.IntegrationTests;

public sealed class CommunicationsBaselineCharacterizationTests
{
    [Fact]
    public async Task New_customer_defaults_are_enabled_and_saved_preferences_survive_later_edits()
    {
        var draft = new CustomerEditModel();
        Assert.True(draft.AllowEmailReminders);
        Assert.True(draft.AllowSmsReminders);
        Assert.False(draft.ReminderOptOut);

        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var services = new ServiceCollection();
        services.AddDbContextFactory<BinTrackerDbContext>(options => options.UseSqlite(connection));
        services.AddBinTrackerServices();

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<BinTrackerDbContext>>();
        var session = scope.ServiceProvider.GetRequiredService<UserSession>();

        await using (var db = await factory.CreateDbContextAsync())
        {
            await db.Database.EnsureCreatedAsync();
            await DatabaseSetup.InitializeSqliteAsync(db);
            var actor = new UserAccount
            {
                Username = "communications-characterization",
                DisplayName = "Communications Characterization",
                PasswordHash = "x",
                PasswordSalt = "x",
                Role = UserRole.Operator,
                IsActive = true
            };
            db.UserAccounts.Add(actor);
            await db.SaveChangesAsync();
            session.SignIn(actor);
        }

        var customers = scope.ServiceProvider.GetRequiredService<ICustomerService>();
        draft.CustomerCode = "COMM-BASE";
        draft.Name = "Communications Baseline";
        draft.AllowEmailReminders = false;
        draft.AllowSmsReminders = true;
        draft.ReminderOptOut = true;
        var id = await customers.SaveAsync(draft);

        var saved = Assert.IsType<CustomerEditModel>(await customers.GetAsync(id));
        Assert.False(saved.AllowEmailReminders);
        Assert.True(saved.AllowSmsReminders);
        Assert.True(saved.ReminderOptOut);
        var revision = saved.Revision;

        saved.Name = "Communications Baseline Renamed";
        await customers.SaveAsync(saved);
        var edited = Assert.IsType<CustomerEditModel>(await customers.GetAsync(id));
        Assert.True(edited.Revision > revision);
        Assert.False(edited.AllowEmailReminders);
        Assert.True(edited.AllowSmsReminders);
        Assert.True(edited.ReminderOptOut);
    }

    [Fact]
    public async Task Current_schema19_revalidates_account_and_settings_authority_without_replaying_upgrade()
    {
        await using var fixture = await Task20Fixture.CreateAsync();
        using (var first = await fixture.Coordinator().StartAsync())
            Assert.Equal(19, first.SchemaVersion);

        using var second = await fixture.Coordinator().StartAsync();
        Assert.Equal(StartupDatabaseState.Schema19ValidationRequired, second.InitialState);
        Assert.Equal(19, second.SchemaVersion);
        Assert.Equal(1, await fixture.ScalarAsync("SELECT COUNT(*) FROM ApplicationSettings WHERE Id=1;"));
        Assert.Equal(1, await fixture.ScalarAsync(
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='UserAccounts';"));
    }
}
