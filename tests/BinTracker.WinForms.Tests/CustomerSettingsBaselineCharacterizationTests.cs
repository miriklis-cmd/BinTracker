using System.Reflection;
using BinTracker.Core;
using BinTracker.Services;
using BinTracker.WinForms;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BinTracker.WinForms.Tests;

public sealed class CustomerSettingsBaselineCharacterizationTests
{
    [Theory]
    [InlineData(8)]
    [InlineData(999)]
    public void Customer_destination_selects_the_requested_id_or_leaves_the_editor_empty(int id)
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var customers = new EditableCustomerService { InactiveCustomerId = 8 };
            var warnings = new List<string>();
            using var view = new CustomersView(customers, Session(clock), new EmptyStatementService(), clock,
                null, null, null, (_, _, _) => UnsavedChangesChoice.Cancel,
                (_, message, _) => warnings.Add(message), new RecordingOneOffInteraction(), id);
            if (id == 8)
            {
                AssertEditorCustomer(view, customers.CustomerB);
                Assert.Empty(warnings);
            }
            else
            {
                var grid = Descendants(view).OfType<DataGridView>().Single(x => x.Columns.Contains("Id"));
                Assert.Empty(grid.SelectedRows.Cast<DataGridViewRow>());
                Assert.Contains("no longer available", Assert.Single(warnings), StringComparison.Ordinal);
            }
        });
    }

    [Fact]
    public void One_off_dirty_guard_preserves_save_discard_cancel_and_failed_save()
    {
        var cases = new[]
        {
            (UnsavedChangesChoice.Save, SaveFails: false, ExpectedCanContinue: true, ExpectedSaveCount: 1),
            (UnsavedChangesChoice.Save, SaveFails: true, ExpectedCanContinue: false, ExpectedSaveCount: 1),
            (UnsavedChangesChoice.Discard, SaveFails: false, ExpectedCanContinue: true, ExpectedSaveCount: 0),
            (UnsavedChangesChoice.Cancel, SaveFails: false, ExpectedCanContinue: false, ExpectedSaveCount: 0)
        };
        foreach (var testCase in cases)
            RunSta(() =>
            {
                var clock = new FixedClock();
                var session = Session(clock);
                var customers = new EditableCustomerService { SaveFails = testCase.SaveFails };
                var warnings = new List<string>();
                using var view = new CustomersView(customers, session, new EmptyStatementService(), clock,
                    communicationSettings: null, communications: null, openCommunicationHistory: null,
                    (_, _, _) => testCase.Item1,
                    (_, message, _) => warnings.Add(message),
                    new RecordingOneOffInteraction());
                var reload = typeof(CustomersView).GetMethod("ReloadAsync",
                    BindingFlags.Instance | BindingFlags.NonPublic)!;
                Assert.IsAssignableFrom<Task>(reload.Invoke(view, new object?[] { customers.Customer.Id, false }))
                    .GetAwaiter().GetResult();
                var name = Assert.IsType<TextBox>(typeof(CustomersView)
                    .GetField("name", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(view));
                name.Text = "Unsaved changed name";

                Assert.Equal(testCase.ExpectedCanContinue, view.ConfirmCanLeaveAsync().GetAwaiter().GetResult());
                Assert.Equal(testCase.ExpectedSaveCount, customers.SaveCount);
                Assert.Equal(testCase.SaveFails, warnings.Count == 1);
            });
    }

    [Fact]
    public void One_off_flow_stops_before_planning_cancels_without_approval_and_binds_exact_review()
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var service = new RecordingCommunicationService();
            var interaction = new RecordingOneOffInteraction();
            var flow = new OneOffReminderFlow(service, clock, interaction);

            Assert.Equal(OneOffReminderOutcome.StoppedBeforePlanning,
                flow.RunAsync(7, () => Task.FromResult(false), owner: null).GetAwaiter().GetResult());
            Assert.Equal(0, service.PrepareCount);

            interaction.Cancel = true;
            Assert.Equal(OneOffReminderOutcome.Cancelled,
                flow.RunAsync(7, () => Task.FromResult(true), owner: null).GetAwaiter().GetResult());
            Assert.NotNull(service.CancelRequest);
            Assert.Null(service.ApproveRequest);

            service.ResetCommands();
            interaction.Cancel = false;
            Assert.Equal(OneOffReminderOutcome.Confirmed,
                flow.RunAsync(7, () => Task.FromResult(true), owner: null).GetAwaiter().GetResult());
            var approval = Assert.IsType<ApproveCommunicationRunRequest>(service.ApproveRequest);
            Assert.Equal(service.RunId, approval.RunId);
            Assert.Equal(service.Revision, approval.ExpectedRevision);
            Assert.Equal(CommunicationChannel.Email, approval.Channel);
            Assert.Equal(service.Identity, interaction.LastReviewedIdentity);
            Assert.Equal(service.Preview.Body, interaction.LastPreview!.Body);
            Assert.True(interaction.ConfirmedShown);

            service.ResetCommands();
            interaction.Reset();
            service.ReturnReviewChanged = true;
            Assert.Equal(OneOffReminderOutcome.ReviewChanged,
                flow.RunAsync(7, () => Task.FromResult(true), owner: null).GetAwaiter().GetResult());
            Assert.True(interaction.ReviewChangedShown);
            Assert.False(interaction.ConfirmedShown);
        });
    }

    [Fact]
    public void Saving_before_one_off_reloads_authoritative_revision_for_the_next_customer_save()
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var customers = new EditableCustomerService();
            var communications = new RecordingCommunicationService();
            var interaction = new RecordingOneOffInteraction { Cancel = true };
            var warnings = new List<string>();
            using var view = new CustomersView(customers, Session(clock), new EmptyStatementService(), clock,
                communicationSettings: null, communications, openCommunicationHistory: null,
                (_, _, _) => UnsavedChangesChoice.Save,
                (_, message, _) => warnings.Add(message), interaction);
            Reload(view, customers.Customer.Id);
            Editor(view, "name").Text = "  Updated before one-off  ";

            InvokeTask(view, "OneOffAsync");

            Assert.Equal(1, communications.PrepareCount);
            Assert.NotNull(communications.CancelRequest);
            Assert.Equal(1, customers.SaveCount);
            Assert.Equal(4, SelectedRevision(view));
            Assert.Equal("Updated before one-off", Editor(view, "name").Text);

            Editor(view, "notes").Text = "saved after review";
            Assert.True(InvokeTask<bool>(view, "SaveAsync"));
            Assert.Equal(2, customers.SaveCount);
            Assert.Equal(5, SelectedRevision(view));
            Assert.Equal("saved after review", customers.Customer.Notes);
            Assert.Empty(warnings);
        });
    }

    [Fact]
    public void Discard_before_one_off_restores_saved_fields_without_persisting_or_remaining_dirty()
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var customers = new EditableCustomerService();
            var communications = new RecordingCommunicationService();
            var interaction = new RecordingOneOffInteraction { Cancel = true };
            var promptCount = 0;
            using var view = new CustomersView(customers, Session(clock), new EmptyStatementService(), clock,
                communicationSettings: null, communications, openCommunicationHistory: null,
                (_, _, _) =>
                {
                    promptCount++;
                    return UnsavedChangesChoice.Discard;
                },
                (_, _, _) => throw new Xunit.Sdk.XunitException("Discard must not produce a save warning."),
                interaction);
            Reload(view, customers.Customer.Id);
            Editor(view, "name").Text = "Discarded editor value";

            InvokeTask(view, "OneOffAsync");

            Assert.Equal(1, communications.PrepareCount);
            Assert.NotNull(communications.CancelRequest);
            Assert.Equal(0, customers.SaveCount);
            Assert.Equal("Saved customer", customers.Customer.Name);
            Assert.Equal("Saved customer", Editor(view, "name").Text);
            Assert.True(view.ConfirmCanLeaveAsync().GetAwaiter().GetResult());
            Assert.Equal(1, promptCount);
        });
    }

    [Fact]
    public void Dirty_customer_navigation_save_reaches_destination_and_subsequent_save_updates_only_destination()
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var customers = new EditableCustomerService();
            using var view = View(customers, clock, UnsavedChangesChoice.Save);
            Reload(view, customers.Customer.Id);
            Editor(view, "name").Text = "  Saved A during navigation  ";

            Navigate(view, customers.CustomerB.Id);

            AssertEditorCustomer(view, customers.CustomerB);
            Assert.Equal("Saved A during navigation", customers.Customer.Name);
            Assert.Equal([customers.Customer.Id], customers.SavedIds);

            Editor(view, "notes").Text = "B only";
            Assert.True(InvokeTask<bool>(view, "SaveAsync"));
            AssertEditorCustomer(view, customers.CustomerB);
            Assert.Equal("B only", customers.CustomerB.Notes);
            Assert.Null(customers.Customer.Notes);
            Assert.Equal([customers.Customer.Id, customers.CustomerB.Id], customers.SavedIds);
        });
    }

    [Fact]
    public void Dirty_customer_navigation_discard_reaches_destination_without_saving_source()
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var customers = new EditableCustomerService();
            using var view = View(customers, clock, UnsavedChangesChoice.Discard);
            Reload(view, customers.Customer.Id);
            Editor(view, "name").Text = "Discarded A during navigation";

            Navigate(view, customers.CustomerB.Id);

            AssertEditorCustomer(view, customers.CustomerB);
            Assert.Equal("Saved customer", customers.Customer.Name);
            Assert.Empty(customers.SavedIds);

            Editor(view, "notes").Text = "B after discard";
            Assert.True(InvokeTask<bool>(view, "SaveAsync"));
            AssertEditorCustomer(view, customers.CustomerB);
            Assert.Equal("B after discard", customers.CustomerB.Notes);
            Assert.Null(customers.Customer.Notes);
            Assert.Equal([customers.CustomerB.Id], customers.SavedIds);
        });
    }

    [Fact]
    public void Dirty_customer_navigation_cancel_or_failed_save_remains_consistently_on_source()
    {
        foreach (var testCase in new[]
                 {
                     (Choice: UnsavedChangesChoice.Cancel, SaveFails: false, ExpectedSaveAttempts: 0),
                     (Choice: UnsavedChangesChoice.Save, SaveFails: true, ExpectedSaveAttempts: 1)
                 })
            RunSta(() =>
            {
                var clock = new FixedClock();
                var customers = new EditableCustomerService { SaveFails = testCase.SaveFails };
                var warnings = new List<string>();
                using var view = View(customers, clock, testCase.Choice, warnings);
                Reload(view, customers.Customer.Id);
                Editor(view, "name").Text = "Unsaved A";

                Navigate(view, customers.CustomerB.Id);

                Assert.Equal(customers.Customer.Id, SelectedCustomerId(view));
                Assert.Equal(customers.Customer.Id, SelectedGridCustomerId(view));
                Assert.Equal(customers.Customer.Revision, SelectedRevision(view));
                Assert.Equal("Unsaved A", Editor(view, "name").Text);
                Assert.Equal(testCase.ExpectedSaveAttempts, customers.SaveCount);
                Assert.Empty(customers.SavedIds);
                Assert.Null(customers.CustomerB.Notes);
                Assert.Equal(testCase.SaveFails ? 1 : 0, warnings.Count);
            });
    }

    [Fact]
    public void In_flight_stale_selection_does_not_override_a_newer_customer_selection()
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var customers = new EditableCustomerService();
            using var view = View(customers, clock, UnsavedChangesChoice.Cancel);
            Reload(view, customers.Customer.Id);
            customers.BlockNextGet(customers.CustomerB.Id);
            SynchronizationContext.SetSynchronizationContext(null);

            SelectGridCustomer(view, customers.CustomerB.Id);
            var staleSelection = BeginSelectionChanged(view);
            SelectGridCustomer(view, customers.Customer.Id);
            BeginSelectionChanged(view).GetAwaiter().GetResult();
            customers.ReleaseBlockedGet();
            staleSelection.GetAwaiter().GetResult();

            AssertEditorCustomer(view, customers.Customer);
            Assert.Empty(customers.SavedIds);
        });
    }

    [Fact]
    public void One_off_review_form_displays_exact_persisted_content_and_positive_itemised_balances()
    {
        RunSta(() =>
        {
            var service = new RecordingCommunicationService();
            using var form = new OneOffReminderReviewForm([service.Preview]);
            var text = Descendants(form).OfType<TextBox>().Single().Text;
            Assert.Contains(service.Preview.RunId.ToString(), text);
            Assert.Contains(service.Preview.MessageId.ToString(), text);
            Assert.Contains(service.Preview.Body, text);
            var grid = Descendants(form).OfType<DataGridView>().Single();
            Assert.Single(grid.Rows.Cast<DataGridViewRow>());
            Assert.Equal("Blue Bin", grid.Rows[0].Cells[0].Value);
            Assert.Equal(5L, grid.Rows[0].Cells[1].Value);
            Assert.DoesNotContain(grid.Rows.Cast<DataGridViewRow>(), x => Equals(x.Cells[1].Value, -2L));
        });
    }

    [Fact]
    public void Customer_editor_keeps_compact_actions_defaults_and_all_dirty_navigation_guards()
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var session = new UserSession(clock);
            session.SignIn(new UserAccount
            {
                Id = 7,
                Username = "operator",
                DisplayName = "Operator",
                Role = UserRole.Operator,
                IsActive = true
            });
            using var view = new CustomersView(
                new EmptyCustomerService(), session, new EmptyStatementService(), clock);

            var buttons = Descendants(view).OfType<Button>().Select(x => x.Text).ToArray();
            Assert.Contains("Save Customer", buttons);
            Assert.Contains("Customer Statement", buttons);
            Assert.Contains("+ New Customer", buttons);
            Assert.Contains("More", buttons);
            Assert.DoesNotContain("Deactivate", buttons);

            var draft = Assert.IsAssignableFrom<Task>(typeof(CustomersView)
                .GetMethod("NewCustomerAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(view, null));
            draft.GetAwaiter().GetResult();
            var checks = Descendants(view).OfType<CheckBox>()
                .ToDictionary(x => x.Text, x => x.Checked, StringComparer.Ordinal);
            Assert.True(checks["Email reminders"]);
            Assert.True(checks["SMS reminders"]);
            Assert.False(checks["Do not send automatic reminders"]);

            var source = File.ReadAllText(FindSource("CustomersView.cs"));
            Assert.Contains("if(await ConfirmCanLeaveAsync())\n                await NewCustomerAsync();", Normalize(source));
            Assert.Contains("targetId != selectedId && HasUnsavedChanges()", source);
            Assert.Contains("HasUnsavedChanges() && !await ConfirmCanLeaveAsync()", source);
            Assert.Contains("SearchChangedAsync", source);
            Assert.Contains("IncludeInactiveChangedAsync", source);
            Assert.Contains("Deactivate / Reactivate", source);
            Assert.Contains("One-off Reminder Preview", source);
            Assert.Contains("Communication History", source);
        });
    }

    [Fact]
    public void Settings_inventory_and_import_modal_behavior_are_retained()
    {
        var mainSource = File.ReadAllText(FindSource("MainForm.cs"));
        var settingsSource = File.ReadAllText(FindSource("CommunicationSettingsForm.cs"));
        var source = mainSource + settingsSource;
        foreach (var action in new[]
                 {
                     "My Profile", "Manage Users", "Business Information", "Import Excel",
                     "Import History", "Audit Trail", "Developer Tools"
                 })
            Assert.Contains(action, source);

        Assert.Contains("session.Role == UserRole.Administrator", settingsSource);
        Assert.Contains("using var form = new ExcelImportForm", mainSource);
        Assert.Contains("form.ShowDialog(this);", mainSource);
        Assert.Contains("ConfirmCanLeaveCurrentPageAsync", mainSource);
        Assert.Contains("await activeCustomersView.ConfirmCanLeaveAsync()", mainSource);
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }

    private static void Reload(CustomersView view, int customerId) =>
        Assert.IsAssignableFrom<Task>(typeof(CustomersView)
            .GetMethod("ReloadAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(view, new object?[] { customerId, false })).GetAwaiter().GetResult();

    private static CustomersView View(EditableCustomerService customers, IBusinessClock clock,
        UnsavedChangesChoice choice, List<string>? warnings = null) =>
        new(customers, Session(clock), new EmptyStatementService(), clock,
            communicationSettings: null, communications: null, openCommunicationHistory: null,
            (_, _, _) => choice,
            (_, message, _) => warnings?.Add(message),
            new RecordingOneOffInteraction());

    private static void Navigate(CustomersView view, int customerId)
    {
        SelectGridCustomer(view, customerId);
        BeginSelectionChanged(view).GetAwaiter().GetResult();
    }

    private static Task BeginSelectionChanged(CustomersView view) =>
        Assert.IsAssignableFrom<Task>(typeof(CustomersView)
            .GetMethod("SelectionChangedAsync", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(view, null));

    private static void SelectGridCustomer(CustomersView view, int customerId)
    {
        var suppress = typeof(CustomersView)
            .GetField("suppressSelectionChanged", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var grid = Assert.IsType<DataGridView>(typeof(CustomersView)
            .GetField("customerGrid", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(view));
        suppress.SetValue(view, true);
        try
        {
            grid.ClearSelection();
            var row = Assert.Single(grid.Rows.Cast<DataGridViewRow>(),
                x => Convert.ToInt32(x.Cells[0].Value) == customerId);
            row.Selected = true;
            grid.CurrentCell = row.Cells[1];
        }
        finally
        {
            suppress.SetValue(view, false);
        }
    }

    private static void AssertEditorCustomer(CustomersView view, CustomerEditModel expected)
    {
        Assert.Equal(expected.Id, SelectedCustomerId(view));
        Assert.Equal(expected.Id, SelectedGridCustomerId(view));
        Assert.Equal(expected.Revision, SelectedRevision(view));
        Assert.Equal(expected.CustomerCode, Editor(view, "code").Text);
        Assert.Equal(expected.Name, Editor(view, "name").Text);
        Assert.Equal(expected.Notes ?? string.Empty, Editor(view, "notes").Text);
    }

    private static int SelectedCustomerId(CustomersView view) =>
        Assert.IsType<int>(typeof(CustomersView)
            .GetField("selectedId", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(view));

    private static int SelectedGridCustomerId(CustomersView view)
    {
        var grid = Assert.IsType<DataGridView>(typeof(CustomersView)
            .GetField("customerGrid", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(view));
        return Convert.ToInt32(Assert.Single(grid.SelectedRows.Cast<DataGridViewRow>()).Cells[0].Value);
    }

    private static TextBox Editor(CustomersView view, string name) =>
        Assert.IsType<TextBox>(typeof(CustomersView)
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(view));

    private static long SelectedRevision(CustomersView view) =>
        Assert.IsType<long>(typeof(CustomersView)
            .GetField("selectedRevision", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(view));

    private static void InvokeTask(CustomersView view, string methodName) =>
        Assert.IsAssignableFrom<Task>(typeof(CustomersView)
            .GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(view, null)).GetAwaiter().GetResult();

    private static T InvokeTask<T>(CustomersView view, string methodName) =>
        InvokeTask<T>(view, typeof(CustomersView)
            .GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic)!);

    private static T InvokeTask<T>(CustomersView view, MethodInfo method)
    {
        var arguments = method.GetParameters().Select(_ => Type.Missing).ToArray();
        return Assert.IsAssignableFrom<Task<T>>(method.Invoke(view, arguments)).GetAwaiter().GetResult();
    }

    private static void RunSta(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception exception) { error = exception; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null) throw new TargetInvocationException(error);
    }

    private static string FindSource(string fileName)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "src", "BinTracker.WinForms", fileName);
            if (File.Exists(candidate)) return candidate;
            directory = directory.Parent;
        }

        throw new FileNotFoundException(fileName);
    }

    private static string Normalize(string value) => value.Replace("\r\n", "\n", StringComparison.Ordinal);

    private sealed class FixedClock : IBusinessClock
    {
        public DateTime UtcNow => new(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc);
        public DateTime LocalNow => UtcNow;
        public DateOnly Today => DateOnly.FromDateTime(UtcNow);
        public string TimeZoneId => "UTC";
    }

    private static UserSession Session(IBusinessClock clock)
    {
        var session = new UserSession(clock);
        session.SignIn(new UserAccount
        {
            Id = 7,
            Username = "operator",
            DisplayName = "Operator",
            Role = UserRole.Operator,
            IsActive = true
        });
        return session;
    }

    private sealed class EmptyStatementService : ICustomerStatementReportService
    {
        public Task<byte[]> BuildPdfAsync(int customerId, DateOnly fromDate, DateOnly toDate,
            CancellationToken cancellationToken = default) => Task.FromResult(Array.Empty<byte>());
    }

    private sealed class EmptyCustomerService : ICustomerService
    {
        public Task<IReadOnlyList<CustomerListRow>> SearchAsync(string? query, bool includeInactive,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CustomerListRow>>([]);
        public Task<CustomerEditModel?> GetAsync(int id, CancellationToken cancellationToken = default) =>
            Task.FromResult<CustomerEditModel?>(null);
        public Task<int> SaveAsync(CustomerEditModel model, CancellationToken cancellationToken = default) =>
            Task.FromResult(model.Id);
        public Task SetActiveAsync(int id, bool active, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<CustomerBalanceRow>> GetBalancesAsync(int customerId,
            CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<CustomerBalanceRow>>([]);
        public Task<IReadOnlyList<CustomerMovementRow>> GetRecentMovementsAsync(int customerId, int limit = 100,
            CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<CustomerMovementRow>>([]);
        public Task<CustomerStatementData> GetStatementAsync(int customerId, DateOnly fromDate, DateOnly toDate,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    private sealed class EditableCustomerService : ICustomerService
    {
        private readonly Dictionary<int, CustomerEditModel> customers;
        private TaskCompletionSource<CustomerEditModel?>? blockedGet;
        private int? blockedCustomerId;

        public EditableCustomerService()
        {
            customers = new[]
            {
                new CustomerEditModel
                {
                    Id = 7, Revision = 3, CustomerCode = "C007", Name = "Saved customer",
                    CustomerType = CustomerType.Account, Email = "saved@example.test",
                    MobileNumber = "0400000000", AllowEmailReminders = true, AllowSmsReminders = true
                },
                new CustomerEditModel
                {
                    Id = 8, Revision = 11, CustomerCode = "C008", Name = "Destination customer",
                    CustomerType = CustomerType.CashCod, Email = "destination@example.test",
                    MobileNumber = "0411111111", AllowEmailReminders = true, AllowSmsReminders = false
                }
            }.ToDictionary(x => x.Id);
        }

        public CustomerEditModel Customer => Clone(customers[7]);
        public CustomerEditModel CustomerB => Clone(customers[8]);
        public bool SaveFails { get; init; }
        public int? InactiveCustomerId { get; init; }
        public int SaveCount { get; private set; }
        public List<int> SavedIds { get; } = [];

        public Task<IReadOnlyList<CustomerListRow>> SearchAsync(string? query, bool includeInactive,
            CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<CustomerListRow>>(
            customers.Values.Where(x => includeInactive || x.Id != InactiveCustomerId).OrderBy(x => x.Id).Select(x =>
                new CustomerListRow(x.Id, x.Name, x.CustomerCode, x.CustomerType, x.Id != InactiveCustomerId, 5)).ToArray());
        public Task<CustomerEditModel?> GetAsync(int id, CancellationToken cancellationToken = default)
        {
            if (id == blockedCustomerId && blockedGet is not null)
                return blockedGet.Task;
            return Task.FromResult<CustomerEditModel?>(
                customers.TryGetValue(id, out var customer) ? Clone(customer) : null);
        }
        public Task<int> SaveAsync(CustomerEditModel model, CancellationToken cancellationToken = default)
        {
            SaveCount++;
            if (SaveFails)
                return Task.FromException<int>(new InvalidOperationException("validation failed"));
            if (!customers.TryGetValue(model.Id, out var persisted) || model.Revision != persisted.Revision)
                return Task.FromException<int>(new DbUpdateConcurrencyException("stale customer revision"));
            var customer = Clone(model);
            customer.CustomerCode = customer.CustomerCode.Trim().ToUpperInvariant();
            customer.Name = customer.Name.Trim();
            customer.ContactName = Clean(customer.ContactName);
            customer.Phone = Clean(customer.Phone);
            customer.MobileNumber = Clean(customer.MobileNumber);
            customer.Email = Clean(customer.Email);
            customer.Address = Clean(customer.Address);
            customer.Notes = Clean(customer.Notes);
            customer.Revision++;
            customers[customer.Id] = customer;
            SavedIds.Add(customer.Id);
            return Task.FromResult(customer.Id);
        }
        public Task SetActiveAsync(int id, bool active, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<CustomerBalanceRow>> GetBalancesAsync(int customerId,
            CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<CustomerBalanceRow>>([]);
        public Task<IReadOnlyList<CustomerMovementRow>> GetRecentMovementsAsync(int customerId, int limit = 100,
            CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<CustomerMovementRow>>([]);
        public Task<CustomerStatementData> GetStatementAsync(int customerId, DateOnly fromDate, DateOnly toDate,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public void BlockNextGet(int customerId)
        {
            blockedCustomerId = customerId;
            blockedGet = new();
        }

        public void ReleaseBlockedGet()
        {
            var customerId = blockedCustomerId ?? throw new InvalidOperationException("No customer read is blocked.");
            var completion = blockedGet ?? throw new InvalidOperationException("No customer read is blocked.");
            blockedCustomerId = null;
            blockedGet = null;
            completion.SetResult(Clone(customers[customerId]));
        }

        private static string? Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static CustomerEditModel Clone(CustomerEditModel value) => new()
        {
            Id = value.Id, Revision = value.Revision, CustomerCode = value.CustomerCode,
            Name = value.Name, CustomerType = value.CustomerType, ContactName = value.ContactName,
            Phone = value.Phone, MobileNumber = value.MobileNumber, Email = value.Email,
            Address = value.Address, Notes = value.Notes, IsActive = value.IsActive,
            AllowEmailReminders = value.AllowEmailReminders,
            AllowSmsReminders = value.AllowSmsReminders, ReminderOptOut = value.ReminderOptOut
        };
    }

    private sealed class RecordingOneOffInteraction : IOneOffReminderInteraction
    {
        public bool Cancel { get; set; }
        public bool ReviewChangedShown { get; private set; }
        public bool ConfirmedShown { get; private set; }
        public CommunicationRecordIdentity? LastReviewedIdentity { get; private set; }
        public CommunicationPreview? LastPreview { get; private set; }

        public CommunicationRecordIdentity? Review(IWin32Window? owner, IReadOnlyList<CommunicationPreview> previews)
        {
            LastPreview = Assert.Single(previews);
            LastReviewedIdentity = new(LastPreview.RunId, LastPreview.RunRevision, LastPreview.MessageId);
            return Cancel ? null : LastReviewedIdentity;
        }

        public void ShowNoEligibleChannel(IWin32Window? owner, CommunicationRunDetail detail) =>
            throw new Xunit.Sdk.XunitException("Expected an eligible channel.");
        public void ShowReviewChanged(IWin32Window? owner) => ReviewChangedShown = true;
        public void ShowConfirmed(IWin32Window? owner, CommunicationPreview preview) => ConfirmedShown = true;

        public void Reset()
        {
            ReviewChangedShown = false;
            ConfirmedShown = false;
            LastReviewedIdentity = null;
            LastPreview = null;
        }
    }

    private sealed class RecordingCommunicationService : ICommunicationService
    {
        public Guid RunId { get; } = Guid.Parse("70000000-0000-0000-0000-000000000001");
        public Guid MessageId { get; } = Guid.Parse("70000000-0000-0000-0000-000000000002");
        public long Revision => 4;
        public CommunicationRecordIdentity Identity => new(RunId, Revision, MessageId);
        public CommunicationPreview Preview => new(RunId, MessageId, Revision, CommunicationRunKind.OneOff,
            CommunicationRunState.ReviewRequired, new DateOnly(2026, 11, 20),
            new DateTime(2026, 11, 20, 1, 2, 3, DateTimeKind.Utc), 7, "C007", "Saved customer",
            CommunicationChannel.Email, CommunicationEligibilityState.Eligible, null,
            "saved@example.test", "Persisted subject", "EXACT PERSISTED BODY", "draft-email-v1", 1,
            new string('A', 64), [new(1, "Blue Bin", 5), new(2, "Small Bin", -2)]);
        public int PrepareCount { get; private set; }
        public ApproveCommunicationRunRequest? ApproveRequest { get; private set; }
        public CancelCommunicationRunRequest? CancelRequest { get; private set; }
        public bool ReturnReviewChanged { get; set; }

        public Task<CommunicationCommandResult> PrepareAsync(PrepareCommunicationRunRequest request,
            CancellationToken cancellationToken = default)
        {
            PrepareCount++;
            Assert.Equal(CommunicationRunKind.OneOff, request.Kind);
            Assert.Equal(7, request.OneOffCustomerId);
            return Task.FromResult(new CommunicationCommandResult(
                CommunicationCommandResultCode.Applied, RunId, Revision));
        }
        public Task<CommunicationRunDetail> GetRunAsync(Guid runId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new CommunicationRunDetail(
                new(RunId, CommunicationRunKind.OneOff, CommunicationRunState.ReviewRequired,
                    new DateOnly(2026, 11, 20), Revision, 1, 1, 0, 0, "Operator", DateTime.UtcNow, true),
                [new(MessageId, 7, "C007", "Saved customer", CommunicationChannel.Email,
                    CommunicationEligibilityState.Eligible, null, "saved@example.test", new string('A', 64),
                    false, Preview.Balances)],
                new(null, 1, 0, 0, 0, 0, [])));
        public Task<CommunicationPreview> GetPreviewAsync(CommunicationRecordIdentity identity,
            CancellationToken cancellationToken = default)
        {
            Assert.Equal(Identity, identity);
            return Task.FromResult(Preview);
        }
        public Task<CommunicationCommandResult> ApproveAsync(ApproveCommunicationRunRequest request,
            CancellationToken cancellationToken = default)
        {
            ApproveRequest = request;
            return Task.FromResult(ReturnReviewChanged
                ? new CommunicationCommandResult(CommunicationCommandResultCode.ReviewChanged, RunId, Revision + 1)
                : new CommunicationCommandResult(CommunicationCommandResultCode.Applied, RunId, Revision, Guid.NewGuid()));
        }
        public Task<CommunicationCommandResult> RefreshAsync(RefreshCommunicationRunRequest request,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> CancelAsync(CancelCommunicationRunRequest request,
            CancellationToken cancellationToken = default)
        {
            CancelRequest = request;
            return Task.FromResult(new CommunicationCommandResult(
                CommunicationCommandResultCode.Applied, RunId, Revision + 1));
        }
        public Task<IReadOnlyList<CommunicationRunSummary>> GetRunsAsync(CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetHistoryAsync(int? customerId = null,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetNeedsAttentionAsync(int? customerId = null,
            CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public void ResetCommands()
        {
            ApproveRequest = null;
            CancelRequest = null;
            ReturnReviewChanged = false;
        }
    }
}
