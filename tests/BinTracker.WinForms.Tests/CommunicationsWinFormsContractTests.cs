using System.Reflection;
using System.Runtime.InteropServices;
using BinTracker.Core;
using BinTracker.Data;
using BinTracker.Services;
using BinTracker.WinForms;
using Xunit;

namespace BinTracker.WinForms.Tests;

public sealed class CommunicationsWinFormsContractTests
{
    [Fact]
    public void Reminder_runs_bind_one_customer_row_with_independent_channels_and_no_delivery_date()
    {
        RunSta(() =>
        {
            using var view = new CommunicationsView(new ReviewRequiredRunCommunicationService(),
                new FixedClock(), null, false, null) { Size = new Size(1120, 640) };
            view.CreateControl();
            var tabs = Descendants(view).OfType<TabControl>().Single();
            Assert.Equal(["Reminder Runs", "History", "Needs Attention"],
                tabs.TabPages.Cast<TabPage>().Select(x => x.Text));
            var page = tabs.TabPages[0];
            var labels = Descendants(page).OfType<Label>().Select(x => x.Text).ToArray();
            Assert.Contains(labels, x => x.Contains("Planning and review only", StringComparison.Ordinal));
            Assert.Contains(labels, x => x.Contains("Awaiting approval", StringComparison.Ordinal));
            Assert.Contains(labels, x => x.Contains("1 ready", StringComparison.Ordinal));
            var buttons = Descendants(page).OfType<Button>().Select(x => x.Text).ToArray();
            Assert.Equal(6, buttons.Length);
            Assert.Contains("Prepare manual review", buttons);
            Assert.Contains("Refresh list", buttons);
            Assert.Contains("Preview", buttons);
            Assert.Contains("Approve Email", buttons);
            Assert.Contains("Approve SMS", buttons);
            Assert.Contains("Cancel run", buttons);
            Assert.False(view.AutoScroll);
            var grid = Descendants(page).OfType<DataGridView>().Single();
            Assert.Equal(["Customer", "Outstanding by type", "Last Reminder", "Email", "SMS"],
                grid.Columns.Cast<DataGridViewColumn>().Select(x => x.HeaderText));
            var row = Assert.Single(grid.Rows.Cast<DataGridViewRow>());
            Assert.Equal("Alpha", row.Cells["Customer"].Value);
            Assert.Equal("3 Blue", row.Cells["Balance"].Value);
            Assert.Equal("—", row.Cells["LastReminder"].Value);
            Assert.Contains("Ready", Assert.IsType<string>(row.Cells["Email"].Value));
            Assert.Contains("Missing mobile number", Assert.IsType<string>(row.Cells["Sms"].Value));
            Assert.Equal(DataGridViewSelectionMode.FullRowSelect, grid.SelectionMode);
        });
    }

    [Fact]
    public void Reminder_runs_native_preview_menu_opens_each_saved_channel_without_selecting_text()
    {
        RunSta(() =>
        {
            var service = new ReviewRequiredRunCommunicationService();
            var showAllRequests = 0;
            using var window = new Form { ClientSize = new Size(1120, 640) };
            using var view = new CommunicationsView(service, new FixedClock(), 1, false, null, () => showAllRequests++);
            window.Controls.Add(view);
            window.Show();
            Application.DoEvents();

            var page = Descendants(view).OfType<TabControl>().Single().TabPages[0];
            var grid = Descendants(page).OfType<DataGridView>().Single();
            Assert.Contains(Descendants(page).OfType<Label>(), x => x.Text == "Customer filter: Alpha (AAA)");
            Assert.Contains(Descendants(page).OfType<Label>(), x => x.Text == "Whole run");
            grid.CurrentCell = grid.Rows[0].Cells["Customer"];
            var preview = Descendants(page).OfType<Button>().Single(x => x.Text == "Preview");

            ContextMenuStrip OpenMenu()
            {
                preview.PerformClick();
                var menus = new List<ContextMenuStrip>();
                EnumThreadWindows(GetCurrentThreadId(), (handle, _) =>
                {
                    if (Control.FromHandle(handle) is ContextMenuStrip { Visible: true } menu)
                        menus.Add(menu);
                    return true;
                }, 0);
                return Assert.Single(menus);
            }

            var dismissed = OpenMenu();
            dismissed.Close();
            Assert.False(dismissed.IsDisposed);
            Application.DoEvents();
            Assert.True(dismissed.IsDisposed);
            Assert.Empty(service.PreviewIdentities);

            foreach (var (channel, messageId) in new[]
            {
                ("Email", service.EmailId), ("SMS", service.SmsId),
                ("Email", service.EmailId), ("SMS", service.SmsId)
            })
            {
                var menu = OpenMenu();
                var item = Assert.Single(menu.Items.OfType<ToolStripMenuItem>(), x => x.Text == channel);
                var location = (item.Bounds.Top + item.Height / 2) << 16 | (item.Bounds.Left + item.Width / 2);
                // Dispatch the real mouse messages so WinForms closes the native drop-down as part of the click.
                SendMessage(menu.Handle, 0x0200, 0, location); // WM_MOUSEMOVE
                SendMessage(menu.Handle, 0x0201, 1, location); // WM_LBUTTONDOWN
                SendMessage(menu.Handle, 0x0202, 0, location); // WM_LBUTTONUP
                Assert.False(menu.IsDisposed);
                Application.DoEvents();
                Assert.True(menu.IsDisposed);
                Assert.Equal(new(service.CurrentRunId, 2, messageId), service.PreviewIdentities[^1]);

                var opened = false;
                Exception? failure = null;
                using var inspect = new System.Windows.Forms.Timer { Interval = 15 };
                inspect.Tick += (_, _) =>
                {
                    if (Application.OpenForms.OfType<CommunicationPreviewForm>().SingleOrDefault() is not { } dialog) return;
                    inspect.Stop();
                    opened = true;
                    failure = Record.Exception(() =>
                    {
                        var body = Descendants(dialog).OfType<TextBox>().Single(x => x.AccessibleName == "Saved draft");
                        var expectedHeader = channel == "Email" ? "Recipient: alpha@example.test\r\nSubject: Saved subject" : "Recipient: 0400000000";
                        Assert.Equal(expectedHeader + "\r\n\r\nSaved " + channel + " body", body.Text);
                        Assert.True(body.ReadOnly);
                        Assert.Equal(0, body.SelectionStart);
                        Assert.Equal(0, body.SelectionLength);
                        Assert.True(Descendants(dialog).OfType<Button>().Single(x => x.Text == "Close").Focused);
                        body.Focus();
                        body.Select(0, 9);
                        Assert.Equal("Recipient", body.SelectedText);
                    });
                    dialog.Close();
                };
                inspect.Start();
                service.CompletePreview();
                Application.DoEvents();
                Assert.Null(failure);
                Assert.True(opened);
            }
            Assert.Equal(4, service.PreviewIdentities.Count);
            Descendants(page).OfType<Button>().Single(x => x.Text == "Show all customers").PerformClick();
            Assert.Equal(1, showAllRequests);
        });
    }

    private delegate bool EnumWindowCallback(nint handle, nint parameter);

    [DllImport("user32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumThreadWindows(uint threadId, EnumWindowCallback callback, nint parameter);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern uint GetCurrentThreadId();

    [DllImport("user32.dll", EntryPoint = "SendMessageW", ExactSpelling = true)]
    private static extern nint SendMessage(nint handle, uint message, nint wParam, nint lParam);

    [Fact]
    public void Reminder_runs_target_the_selected_older_run_and_its_loaded_revision()
    {
        RunSta(() =>
        {
            var service = new ReviewRequiredRunCommunicationService(includeOlderRun: true);
            using var view = new CommunicationsView(service, new FixedClock(), null, false, null)
                { Size = new Size(1120, 640) };
            view.CreateControl();
            var page = Descendants(view).OfType<TabControl>().Single().TabPages[0];
            var picker = Descendants(page).OfType<ComboBox>().Single();
            var grid = Descendants(page).OfType<DataGridView>().Single();
            Button Button(string caption) => Descendants(page).OfType<Button>().Single(b => b.Text == caption);

            Assert.Equal(2, picker.Items.Count);
            Assert.NotEqual(Assert.IsType<string>(picker.GetItemText(picker.Items[0])),
                Assert.IsType<string>(picker.GetItemText(picker.Items[1])));
            Assert.Equal("Alpha", grid.Rows[0].Cells["Customer"].Value);
            picker.SelectedIndex = 1;
            Assert.Equal("Older customer", grid.Rows[0].Cells["Customer"].Value);
            Assert.Contains(Descendants(page).OfType<Label>(), label => label.Text == "Revision 4");
            Assert.True(Button("Cancel run").Enabled);

            grid.CurrentCell = grid.Rows[0].Cells["Sms"];
            Button("Preview").PerformClick();
            Assert.Equal(new(service.OlderRunId, 4, service.OlderSmsId), Assert.Single(service.PreviewIdentities));
            Button("Refresh list").PerformClick();
            Assert.Equal((service.OlderRunId, 4L), Assert.Single(service.RefreshTargets));
            Button("Approve Email").PerformClick();
            Button("Approve SMS").PerformClick();
            Assert.Equal([(service.OlderRunId, 5L, CommunicationChannel.Email),
                (service.OlderRunId, 5L, CommunicationChannel.Sms)], service.ApprovalTargets);

            // Completing the previous revision's read must not open a dialog over the refreshed revision.
            service.CompletePreview();
            Application.DoEvents();
            Assert.Equal(1, picker.SelectedIndex);
            Assert.Contains(Descendants(page).OfType<Label>(), label => label.Text == "Revision 5");
        });
    }

    [Fact]
    public void Unavailable_cancelled_snapshot_is_explicit_and_disables_current_run_actions()
    {
        RunSta(() =>
        {
            using var view = new CommunicationsView(new UnavailableSnapshotCommunicationService(),
                new FixedClock(), null, false, null);
            view.CreateControl();
            var page = Descendants(view).OfType<TabControl>().Single().TabPages[0];
            var labels = Descendants(page).OfType<Label>().Select(x => x.Text).ToArray();
            Assert.Contains("Current snapshot unavailable", labels);
            Assert.Contains("Cancelled", labels);
            Assert.Contains("Revision 3", labels);
            Assert.Empty(Descendants(page).OfType<DataGridView>().Single().Rows.Cast<DataGridViewRow>());
            Assert.All(Descendants(page).OfType<Button>().Where(x => x.Text != "Prepare manual review"),
                x => Assert.False(x.Enabled));
        });
    }

    [Fact]
    public void History_links_exact_run_revisions_and_loads_the_selected_draft_on_demand()
    {
        RunSta(() =>
        {
            var service = new ReviewCommunicationService(includeHistoricalRevision: true);
            using var view = new CommunicationsView(service, new FixedClock(), null, true, null)
                { Size = new Size(1120, 640) };
            view.CreateControl();
            var page = Descendants(view).OfType<TabControl>().Single().TabPages[1];
            var grids = Descendants(page).OfType<DataGridView>().ToArray();
            var runs = Assert.Single(grids, x => x.Columns.Contains("Prepared"));
            var messages = Assert.Single(grids, x => x.Columns.Contains("Recipient"));
            Assert.Equal(["Run", "Revision", "Type", "Scheduled", "Prepared", "Sent", "Customers", "Failed", "Attention", "Run status"],
                runs.Columns.Cast<DataGridViewColumn>().Select(x => x.HeaderText));
            Assert.Equal(["Customer", "Channel", "Recipient", "Result", "Detail"],
                messages.Columns.Cast<DataGridViewColumn>().Select(x => x.HeaderText));
            Assert.Equal(2, runs.Rows.Count);
            foreach (DataGridViewRow row in runs.Rows)
            {
                Assert.IsType<DateTime>(row.Cells["Prepared"].Value);
                foreach (var column in new[] { "Scheduled", "Sent", "Failed" })
                    Assert.Equal("—", row.Cells[column].Value);
            }

            runs.Sort(runs.Columns["Prepared"], System.ComponentModel.ListSortDirection.Ascending);
            var sorted = runs.Rows.Cast<DataGridViewRow>().Select(x => (DateTime)x.Cells["Prepared"].Value).ToArray();
            Assert.Equal(sorted.Order(), sorted);
            var historical = Assert.Single(runs.Rows.Cast<DataGridViewRow>(),
                row => Equals(row.Tag, (service.AlphaPrevious.RunId, service.AlphaPrevious.RunRevision)));
            Assert.Equal(service.AlphaPrevious.RunRevision, historical.Cells["Revision"].Value);
            runs.CurrentCell = historical.Cells[0];
            var message = Assert.Single(messages.Rows.Cast<DataGridViewRow>());
            Assert.Equal(service.AlphaPrevious, Assert.IsType<CommunicationHistoryRecord>(message.Tag).Identity);
            Assert.Empty(service.PreviewIdentities);
            var viewDraft = Descendants(page).OfType<Button>().Single(x => x.Text == "View draft");
            Assert.True(viewDraft.Enabled);
            viewDraft.PerformClick();
            Assert.Equal(service.AlphaPrevious, Assert.Single(service.PreviewIdentities));

            // Complete the service read after departure so the dialog does not block the test.
            var current = Assert.Single(runs.Rows.Cast<DataGridViewRow>(),
                row => Equals(row.Tag, (service.Alpha.RunId, service.Alpha.RunRevision)));
            Assert.Equal(service.Alpha.RunRevision, current.Cells["Revision"].Value);
            runs.CurrentCell = current.Cells[0];
            Assert.Equal(2, messages.Rows.Count);
            service.CompletePreview();
            Application.DoEvents();
            Assert.Equal(service.AlphaPrevious, Assert.Single(service.PreviewIdentities));
            Assert.DoesNotContain(runs.Controls.OfType<HScrollBar>(), x => x.Visible);
            Assert.DoesNotContain(messages.Controls.OfType<HScrollBar>(), x => x.Visible);
        });
    }

    [Fact]
    public void Needs_attention_opens_only_the_selected_issue_customer()
    {
        RunSta(() =>
        {
            var service = new ReviewCommunicationService();
            var opened = new List<int>();
            using var view = new CommunicationsView(service, new FixedClock(), null, false, opened.Add)
                { Size = new Size(1120, 640) };
            view.CreateControl();
            var tabs = Descendants(view).OfType<TabControl>().Single();
            tabs.SelectedIndex = 2;
            var page = tabs.TabPages[2];
            var grid = Descendants(page).OfType<DataGridView>().Single();
            Assert.Equal(["Issue", "Customer", "Channel", "Run", "Rev", "State"],
                grid.Columns.Cast<DataGridViewColumn>().Select(x => x.HeaderText));
            var issue = Assert.Single(grid.Rows.Cast<DataGridViewRow>());
            Assert.Contains("Missing mobile number", Assert.IsType<string>(issue.Cells["Issue"].Value));
            Assert.Contains("DESTINATION_MISSING", issue.Cells["Issue"].ToolTipText);
            Assert.Contains(Descendants(page).OfType<Label>(), label => label.Text == "Zulu • SMS");
            Assert.Contains(Descendants(page).OfType<Label>(), label => label.Text.Contains("Revision 2", StringComparison.Ordinal));

            var open = Descendants(page).OfType<Button>().Single(x => x.Text == "Open customer");
            open.PerformClick();
            Assert.Equal(2, Assert.Single(opened));
            Assert.Empty(service.PreviewIdentities);

            var draft = Descendants(page).OfType<Button>().Single(x => x.Text == "View draft");
            Assert.True(draft.Enabled);
            draft.PerformClick();
            Assert.Equal(service.Zulu, Assert.Single(service.PreviewIdentities));
            var channel = Descendants(page).OfType<ComboBox>().Single(x => x.Items.Contains("SMS"));
            channel.SelectedItem = "Email";
            Assert.Empty(grid.Rows.Cast<DataGridViewRow>());
            Assert.False(open.Enabled);
            Assert.False(draft.Enabled);
            service.CompletePreview();
            Application.DoEvents();
            open.PerformClick();
            Assert.Single(opened);
            Assert.DoesNotContain(grid.Controls.OfType<HScrollBar>(), x => x.Visible);
        });
    }

    [Fact]
    public void Review_preview_preserves_persisted_body_and_displays_windows_line_breaks()
    {
        RunSta(() =>
        {
            var service = new ReviewCommunicationService();
            using var form = new CommunicationPreviewForm(service.Preview(service.Alpha));
            var body = Descendants(form).OfType<TextBox>().Single(x => x.AccessibleName == "Saved draft");
            Assert.EndsWith(ReviewCommunicationService.PersistedLfBody.ReplaceLineEndings(Environment.NewLine),
                body.Text, StringComparison.Ordinal);
            Assert.Equal(ReviewCommunicationService.PersistedLfBody, service.Preview(service.Alpha).Body);
            using var oneLine = new CommunicationPreviewForm(service.Preview(service.Alpha) with { Body = "verbatim persisted body" });
            Assert.EndsWith("verbatim persisted body",
                Descendants(oneLine).OfType<TextBox>().Single(x => x.AccessibleName == "Saved draft").Text, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void Communication_reason_presentation_keeps_plain_language_and_raw_diagnostics()
    {
        Assert.Equal("No outstanding containers", CommunicationReasonPresentation.Format(
            CommunicationEligibilityState.Skipped, CommunicationChannel.Email, "NO_POSITIVE_OUTSTANDING"));
        Assert.Equal("No provider configured for this channel", CommunicationReasonPresentation.Format(
            CommunicationEligibilityState.Blocked, CommunicationChannel.Sms, "PROVIDER_SUPPRESSED"));
        Assert.Equal("Missing email address", CommunicationReasonPresentation.Format(
            CommunicationEligibilityState.Blocked, CommunicationChannel.Email, "DESTINATION_MISSING"));
        Assert.Equal("Automatic reminders are turned off", CommunicationReasonPresentation.Format(
            CommunicationEligibilityState.Skipped, CommunicationChannel.Email, "AUTOMATIC_OPT_OUT"));
        Assert.Equal("SMS reminders are turned off", CommunicationReasonPresentation.Format(
            CommunicationEligibilityState.Skipped, CommunicationChannel.Sms, "CHANNEL_OPT_OUT"));
        Assert.Contains("CHANNEL_OPT_OUT",
            CommunicationReasonPresentation.ToolTip("SMS reminders are turned off", "CHANNEL_OPT_OUT"),
            StringComparison.Ordinal);
    }


    [Fact]
    public void Settings_uses_the_approved_menu_embedded_channels_and_plain_language_permissions()
    {
        RunSta(() =>
        {
            var clock = new FixedClock();
            var session = new UserSession(clock);
            session.SignIn(new UserAccount
            {
                Id = 1,
                Username = "admin",
                DisplayName = "Administrator",
                Role = UserRole.Administrator,
                IsActive = true
            });
            var testService = new SettingsCommunicationTestService();
            using var view = (Control)CreateInternal("BinTracker.WinForms.SettingsView",
                session, new SettingsCommunicationService(), testService);
            view.Size = new Size(1120, 640);
            view.CreateControl();
            InvokeAsync(view, "LoadSettingsAsync");

            var root = view.Controls.OfType<TableLayoutPanel>().Single();
            var menu = Assert.IsType<FlowLayoutPanel>(root.GetControlFromPosition(0, 0));
            var businessMenu = menu.Controls.OfType<Button>().Single(button => button.Text == "Business Information");
            Assert.True(businessMenu.ClientSize.Width - businessMenu.Padding.Horizontal >=
                TextRenderer.MeasureText(businessMenu.Text, businessMenu.Font).Width);
            Assert.Equal(Color.White, menu.BackColor);
            Assert.Equal(Color.White, root.GetControlFromPosition(1, 0)!.BackColor);
            Assert.Equal(
                ["My Profile", "Business Information", "Manage Users", "Communications", "Imports", "Audit Trail", "Developer Tools"],
                menu.Controls.Cast<Control>()
                    .Where(x => x is Button)
                    .Select(x => x.Text));
            var communications = menu.Controls.OfType<Button>().Single(x => x.Text == "Communications");
            communications.PerformClick();
            var childMenu = menu.Controls.OfType<FlowLayoutPanel>().Single();
            Assert.True(childMenu.Visible);
            Assert.Equal(["General", "Email", "SMS", "Schedule", "Permissions"],
                childMenu.Controls.OfType<Button>().Select(x => x.Text));
            Assert.Empty(Descendants(view).OfType<TabControl>());

            ShowSettingsPage(view, "General");
            var generalCombos = CurrentPage(view).OfType<ComboBox>().ToArray();
            Assert.Contains(generalCombos, combo => combo.Items.Cast<object>().Any(x => combo.GetItemText(x) == "Email and SMS"));
            Assert.Contains(generalCombos, combo => combo.Items.Cast<object>().Any(x => combo.GetItemText(x) == "Scheduled with approval"));
            Assert.DoesNotContain(generalCombos.SelectMany(combo => combo.Items.Cast<object>().Select(combo.GetItemText)),
                text => text is "Both" or "ScheduledApproval");
            var defaults = generalCombos.Single(combo => combo.Items.Cast<object>().Any(x => combo.GetItemText(x) == "Email and SMS"));
            defaults.SelectedIndex = 1;

            ShowSettingsPage(view, "Email");
            Assert.Equal(1, testService.SettingsStatusReads);
            var emailPage = CurrentPage(view).ToArray();
            var emailProvider = emailPage.OfType<ComboBox>().Single();
            Assert.Equal(["Google Workspace", "Microsoft 365 — unavailable", "Secure SMTP — unavailable", "None"],
                emailProvider.Items.Cast<object>().Select(emailProvider.GetItemText));
            Assert.Contains(emailPage.OfType<Button>(), x => x.Text == "Send test email");
            Assert.Contains(emailPage.OfType<Label>(), x => x.Text == "● Connected" && x.ForeColor == Color.ForestGreen);
            Assert.Contains(emailPage.OfType<Label>(), x => x.Text == "Last test");
            Assert.Contains(emailPage.OfType<Label>(), x => x.Text.Contains("Outcome unknown", StringComparison.Ordinal));
            Assert.Contains(emailPage.OfType<Button>(), x => x.Text == "Acknowledge unknown outcome" && x.Visible);
            Assert.Contains(emailPage.OfType<Label>(), x => x.Text == "OAuth client ID");
            Assert.Contains(emailPage.OfType<Label>(), x => x.Text == "Connection setup");

            ShowSettingsPage(view, "SMS");
            Assert.Equal(2, testService.SettingsStatusReads);
            var smsPage = CurrentPage(view).ToArray();
            var smsProvider = smsPage.OfType<ComboBox>().Single();
            Assert.Equal(["Texto", "None"], smsProvider.Items.Cast<object>().Select(smsProvider.GetItemText));
            Assert.Contains(smsPage.OfType<Button>(), x => x.Text == "Reconnect");
            Assert.Contains(smsPage.OfType<Button>(), x => x.Text == "Send test SMS");
            Assert.Contains(smsPage.OfType<Label>(), x => x.Text == "Reconnect required");

            ShowSettingsPage(view, "General");
            Assert.Equal(1, CurrentPage(view).OfType<ComboBox>()
                .Single(combo => combo.Items.Cast<object>().Any(x => combo.GetItemText(x) == "Email and SMS"))
                .SelectedIndex);
            Assert.Contains("General — Default for new customers", Assert.IsType<SettingsView>(view).GetUnsavedChanges());

            ShowSettingsPage(view, "Permissions");
            InvokeAsync(view, "LoadPermissionsAsync");
            var permissionPage = CurrentPage(view).ToArray();
            var checks = permissionPage.OfType<CheckBox>().ToArray();
            Assert.Contains(checks, x => x.Text == "Prepare manual and one-off reminders" && x.Checked);
            Assert.Contains(checks, x => x.Text == "Approve scheduled runs" && !x.Checked);
            Assert.DoesNotContain(permissionPage.OfType<Label>(), x => x.Text is "True" or "False" or "Revision");
            Assert.Contains(permissionPage.OfType<Button>(), x => x.Text == "Manage users");

            ShowSettingsPage(view, "Imports");
            Assert.Contains(CurrentPage(view).OfType<Button>(), x => x.Text == "Import Excel");
            Assert.Contains(CurrentPage(view).OfType<Button>(), x => x.Text == "Import History");
            Assert.True(view.MinimumSize.Width <= 1280);
            Assert.True(view.MinimumSize.Height <= 720);

            var operatorSession = new UserSession(clock);
            operatorSession.SignIn(new UserAccount
            {
                Id = 2,
                Username = "operator",
                DisplayName = "Operator",
                Role = UserRole.Operator,
                IsActive = true
            });
            using var operatorView = (Control)CreateInternal("BinTracker.WinForms.SettingsView",
                operatorSession, new SettingsCommunicationService(), new SettingsCommunicationTestService());
            operatorView.CreateControl();
            InvokeAsync(operatorView, "LoadSettingsAsync");
            ShowSettingsPage(operatorView, "Manage Users");
            Assert.Contains(CurrentPage(operatorView).OfType<Label>(),
                x => x.Text.Contains("Administrator access is required", StringComparison.Ordinal));
            Assert.DoesNotContain(CurrentPage(operatorView).OfType<Button>(), x => x.Text == "Manage users");
        });
    }

    [Fact]
    public void Permissions_navigation_and_refresh_preserve_edits_until_checkboxes_are_clean()
    {
        RunSta(() =>
        {
            var session = new UserSession(new FixedClock());
            session.SignIn(new UserAccount { Id = 1, Username = "admin", Role = UserRole.Administrator, IsActive = true });
            var service = new SettingsCommunicationService();
            using var view = (Control)CreateInternal("BinTracker.WinForms.SettingsView",
                session, service, new SettingsCommunicationTestService());
            view.Size = new Size(1120, 640);
            view.CreateControl();

            void ClickMenu(string label) => Descendants(view).OfType<Button>().Single(x => x.Text == label).PerformClick();
            CheckBox Manual() => CurrentPage(view).OfType<CheckBox>().Single(x => x.Text == "Prepare manual and one-off reminders");
            CheckBox Scheduled() => CurrentPage(view).OfType<CheckBox>().Single(x => x.Text == "Approve scheduled runs");
            void ClickPage(string label) => CurrentPage(view).OfType<Button>().Single(x => x.Text == label).PerformClick();

            ClickMenu("Communications");
            ClickMenu("Permissions");
            var originalManual = Manual();
            originalManual.Checked = false;
            Scheduled().Checked = true;
            ClickMenu("General");
            ClickMenu("Permissions");
            Assert.Same(originalManual, Manual());
            Assert.False(Manual().Checked);
            Assert.True(Scheduled().Checked);
            Assert.Equal(0, service.PermissionSaveCalls);

            service.OperatorRows = [new(5, "updated operator", UserRole.Operator, true, false, 4, 2)];
            ClickPage("Refresh operators");
            ClickPage("Manage users");
            ClickMenu("Permissions");
            Assert.Same(originalManual, Manual());
            Assert.False(Manual().Checked);
            Assert.True(Scheduled().Checked);

            Manual().Checked = true;
            Scheduled().Checked = false;
            var delayed = new TaskCompletionSource<IReadOnlyList<CommunicationPermissionModel>>();
            service.PendingPermissions = delayed.Task;
            var load = Assert.IsAssignableFrom<Task>(view.GetType().GetMethod("LoadPermissionsAsync",
                BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(view, null));
            Assert.False(load.IsCompleted);
            Scheduled().Checked = true;
            delayed.SetResult(service.OperatorRows);
            Application.DoEvents();
            Assert.True(load.IsCompletedSuccessfully);
            Assert.Same(originalManual, Manual());
            Assert.True(Scheduled().Checked);

            Scheduled().Checked = false;
            service.PendingPermissions = null;
            ClickPage("Refresh operators");
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == "updated operator");
            Assert.NotSame(originalManual, Manual());
            Assert.Equal(0, service.PermissionSaveCalls);
        });
    }

    [Theory]
    [InlineData("Email", "Sender email", "OAuth client ID", "Send test email")]
    [InlineData("SMS", "Registered sender / number", "Texto API key", "Send test SMS")]
    public void Provider_draft_is_visible_before_status_and_writes_only_on_save(string page, string senderField, string setupField, string sendLabel)
    {
        RunSta(() =>
        {
            var session = new UserSession(new FixedClock());
            session.SignIn(new UserAccount { Id = 1, Username = "admin", Role = UserRole.Administrator, IsActive = true });
            var settings = new SettingsCommunicationService();
            var transport = new SettingsCommunicationTestService();
            var pendingStatus = new TaskCompletionSource();
            transport.PendingStatus = pendingStatus.Task;
            using var view = new SettingsView(session, settings, transport) { Size = new Size(920, 500) };
            view.CreateControl();
            InvokeAsync(view, "LoadSettingsAsync");
            Descendants(view).OfType<Button>().Single(x => x.Text == "Communications").PerformClick();
            void ClickMenu(string label) => Descendants(view).OfType<Button>().Single(x => x.Text == label).PerformClick();
            ClickMenu(page);
            var combo = CurrentPage(view).OfType<ComboBox>().Single();
            var save = CurrentPage(view).OfType<Button>().Single(x => x.Text == "Save");
            var host = SettingsPageHost(view);
            Assert.Equal(0, combo.SelectedIndex);
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == senderField);
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == setupField);
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == "Checking connection…");
            Assert.False(save.Enabled);
            Assert.InRange(host.PointToClient(save.PointToScreen(new Point(0, save.Height))).Y, 1, host.ClientSize.Height);
            Assert.Empty(settings.Saves);

            transport.PendingStatus = null;
            pendingStatus.SetResult();
            Application.DoEvents();
            var send = CurrentPage(view).OfType<Button>().Single(x => x.Text == sendLabel);
            var connect = CurrentPage(view).OfType<Button>().Single(x => x.Text == "Reconnect");
            foreach (var action in new[] { connect, send })
                Assert.InRange(host.PointToClient(action.PointToScreen(new Point(0, action.Height))).Y, 1, host.ClientSize.Height);

            var proposed = combo.Items.Count - 1;
            combo.SelectedIndex = proposed;
            Assert.Empty(settings.Saves);
            Assert.DoesNotContain(CurrentPage(view).OfType<Label>(), x => x.Text == setupField);
            Assert.False(connect.Enabled);
            Assert.False(send.Enabled);
            Assert.True(save.Enabled);
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == "Save the provider choice before using connection actions.");
            ClickMenu("General");
            ClickMenu(page);
            Assert.Equal(proposed, combo.SelectedIndex);
            Assert.Empty(settings.Saves);

            var failed = new TaskCompletionSource<CommunicationSettingsModel>();
            settings.PendingSave = failed.Task;
            save.PerformClick();
            Assert.Single(settings.Saves);
            Assert.False(connect.Enabled);
            Assert.False(send.Enabled);
            failed.SetException(new InvalidOperationException("Settings revision changed."));
            Application.DoEvents();
            Assert.Equal(proposed, combo.SelectedIndex);
            Assert.True(save.Enabled);
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text.Contains("Settings revision changed.", StringComparison.Ordinal));
            Assert.Single(settings.Saves);

            combo.SelectedIndex = 0;
            Assert.False(save.Enabled); // The original choice is still confirmed.
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == setupField);
            combo.SelectedIndex = proposed;
            settings.PendingSave = null;
            save.PerformClick();
            Assert.Equal(2, settings.Saves.Count);
            Assert.Equal(proposed, combo.SelectedIndex);
            Assert.False(save.Enabled);
            Assert.False(connect.Enabled);
            Assert.False(send.Enabled);
            var request = settings.Saves[1];
            Assert.Equal(2, request.ExpectedRevision);
            Assert.Equal(CommunicationDefaultChannels.Both, request.DefaultChannels);
            Assert.Equal(page == "Email" ? CommunicationEmailProviderKind.None : CommunicationEmailProviderKind.GmailApi, request.EmailProvider);
            Assert.Equal(page == "SMS" ? CommunicationSmsProviderKind.None : CommunicationSmsProviderKind.Texto, request.SmsProvider);

            using var reopened = new SettingsView(session, settings, transport) { Size = new Size(920, 500) };
            reopened.CreateControl();
            InvokeAsync(reopened, "LoadSettingsAsync");
            ShowSettingsPage(reopened, page);
            Assert.Equal("None", CurrentPage(reopened).OfType<ComboBox>().Single().Text);
            Assert.DoesNotContain(CurrentPage(reopened).OfType<Label>(), x => x.Text == setupField);
            Assert.Equal(2, settings.Saves.Count);
        });
    }

    [Fact]
    public void Administrator_pages_host_existing_controls_and_operator_cannot_construct_them()
    {
        RunSta(() =>
        {
            var stub = new AdministrationSettingsService();
            var factoriesCalled = 0;
            Control Create(Func<Control> factory) { factoriesCalled++; return factory(); }
            var actions = new SettingsWorkflowActions(() => { },
                () => Create(() => new UsersView(stub)),
                () => Create(() => new BusinessInformationView(stub)), () => { }, () => { }, () => { },
                () => Create(() => new DeveloperDatabaseToolsView(stub, () => Task.FromResult(true), () => { })));
            var session = new UserSession(new FixedClock());
            session.SignIn(new UserAccount { Id = 1, Username = "admin", Role = UserRole.Administrator, IsActive = true });
            using var view = new SettingsView(session, new SettingsCommunicationService(), null, actions) { Size = new Size(920, 500) };
            view.CreateControl();
            void Open(Control target, string page) =>
                Descendants(target).OfType<Button>().Single(x => x.Text == page).PerformClick();

            Open(view, "Business Information");
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == "Business Information");
            Assert.Contains(CurrentPage(view).OfType<TextBox>(), x => x.Text == "Sample business");
            Open(view, "Manage Users");
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == "Manage Users");
            Assert.Contains(CurrentPage(view).OfType<DataGridView>().Single().Rows.Cast<DataGridViewRow>(),
                x => Equals(x.Cells["Username"].Value, "sample"));
            Open(view, "Developer Tools");
            Assert.Contains(CurrentPage(view).OfType<Button>(), x => x.Text == "Load Database");
            Assert.Equal(3, factoriesCalled);

            var operatorSession = new UserSession(new FixedClock());
            operatorSession.SignIn(new UserAccount { Id = 2, Username = "operator", Role = UserRole.Operator, IsActive = true });
            using var restricted = new SettingsView(operatorSession, new SettingsCommunicationService(), null, actions);
            restricted.CreateControl();
            foreach (var page in new[] { "Business Information", "Manage Users", "Developer Tools" })
            {
                Open(restricted, page);
                Assert.Contains(CurrentPage(restricted).OfType<Label>(),
                    x => x.Text.Contains("Administrator access is required", StringComparison.Ordinal));
            }
            Assert.Equal(3, factoriesCalled);
        });
    }

    [Theory]
    [InlineData("General", "Save general settings")]
    [InlineData("Schedule", "Save schedule")]
    public void Failed_page_save_keeps_provider_draft_and_allows_pending_channel_status(string page, string saveLabel)
    {
        RunSta(() =>
        {
            var session = new UserSession(new FixedClock());
            session.SignIn(new UserAccount { Id = 1, Username = "admin", Role = UserRole.Administrator, IsActive = true });
            var read = new TaskCompletionSource();
            var save = new TaskCompletionSource<CommunicationSettingsModel>();
            var settings = new SettingsCommunicationService { PendingSave = save.Task };
            var transport = new SettingsCommunicationTestService { PendingStatus = read.Task };
            using var view = new SettingsView(session, settings, transport) { Size = new Size(920, 500) };
            view.CreateControl();
            InvokeAsync(view, "LoadSettingsAsync");
            ShowSettingsPage(view, "Email");
            var status = CurrentPage(view).OfType<Label>().Single(x => x.Text == "Checking connection…");
            var provider = CurrentPage(view).OfType<ComboBox>().Single();
            provider.SelectedIndex = provider.Items.Count - 1;
            ShowSettingsPage(view, page);
            CurrentPage(view).OfType<Button>().Single(x => x.Text == saveLabel).PerformClick();
            Assert.Single(settings.Saves);
            Assert.False(view.ConfirmCanLeaveAsync().GetAwaiter().GetResult());

            transport.PendingStatus = null;
            read.SetResult();
            Application.DoEvents();
            Assert.Equal("● Connected", status.Text); // The read settled while Save was still pending.
            Assert.Equal(1, transport.SettingsStatusReads);
            save.SetException(new InvalidOperationException("Settings revision changed."));
            Application.DoEvents();
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text.Contains("Settings revision changed.", StringComparison.Ordinal));
            Assert.Equal("None", provider.Text);
            Assert.Equal(2, settings.Saves.Single().ExpectedRevision);
            Assert.Equal(CommunicationEmailProviderKind.GmailApi, settings.Saves.Single().EmailProvider);
        });
    }

    [Fact]
    public void Provider_save_invalidates_earlier_status_for_the_same_channel()
    {
        RunSta(() =>
        {
            var session = new UserSession(new FixedClock());
            session.SignIn(new UserAccount { Id = 1, Username = "admin", Role = UserRole.Administrator, IsActive = true });
            var read = new TaskCompletionSource();
            var settings = new SettingsCommunicationService();
            var transport = new SettingsCommunicationTestService { PendingStatus = read.Task };
            using var view = new SettingsView(session, settings, transport);
            view.CreateControl();
            InvokeAsync(view, "LoadSettingsAsync");
            ShowSettingsPage(view, "Email");
            var provider = CurrentPage(view).OfType<ComboBox>().Single();
            provider.SelectedIndex = provider.Items.Count - 1;
            transport.PendingStatus = null;
            CurrentPage(view).OfType<Button>().Single(x => x.Text == "Save").PerformClick();
            read.SetResult();
            Application.DoEvents();
            Assert.DoesNotContain(CurrentPage(view).OfType<Label>(), x => x.Text == "● Connected");
            Assert.Contains(CurrentPage(view).OfType<Label>(), x => x.Text == "No provider is selected.");
            Assert.False(CurrentPage(view).OfType<Button>().Single(x => x.Text == "Connect").Enabled);
            Assert.Equal(2, transport.SettingsStatusReads);
            Assert.Single(settings.Saves);
        });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Developer_restart_checks_departure_before_staging_and_restarts_only_after_completion(bool load)
    {
        RunSta(() =>
        {
            var events = new List<string>();
            var allowed = false;
            var pending = new TaskCompletionSource<string>();
            var stub = new AdministrationSettingsService
            {
                Stage = path =>
                {
                    events.Add(path is null ? "fresh" : "load");
                    return pending.Task;
                }
            };
            using var view = new DeveloperDatabaseToolsView(stub,
                () => { events.Add("departure"); return Task.FromResult(allowed); },
                () => events.Add("restart"));
            Task Run() => view.StageAndRestartAsync(
                () => load ? stub.StageLoadAsync("test.db") : stub.StageFreshAsync(),
                backup => events.Add(backup));
            Assert.True(Run().IsCompletedSuccessfully);
            Assert.Equal(["departure"], events);

            allowed = true;
            var restart = Run();
            Assert.True(view.StagingRestart);
            Assert.Equal(["departure", "departure", load ? "load" : "fresh"], events);
            Assert.False(restart.IsCompleted);
            pending.SetResult("backup");
            Application.DoEvents();
            Assert.True(restart.IsCompletedSuccessfully);
            Assert.False(view.StagingRestart);
            Assert.Equal(["departure", "departure", load ? "load" : "fresh", "backup", "restart"], events);
        });
    }

    [Fact]
    public void Google_connect_clears_stale_feedback_and_success_sets_a_clean_sender_baseline()
    {
        RunSta(() =>
        {
            var transport = new SettingsCommunicationTestService();
            var session = new UserSession(new FixedClock());
            session.SignIn(new UserAccount { Id = 1, Username = "admin", Role = UserRole.Administrator, IsActive = true });
            using var view = new SettingsView(session, new SettingsCommunicationService(), transport);
            view.CreateControl();
            InvokeAsync(view, "LoadSettingsAsync");
            ShowSettingsPage(view, "Email");
            var page = CurrentPage(view).ToArray();
            var fields = page.OfType<TextBox>().ToArray();
            var sender = fields[0];
            var displayName = fields[1];
            var client = fields[3];
            var secret = fields[4];
            var reconnect = page.OfType<Button>().Single(button => button.Text == "Reconnect");
            reconnect.PerformClick();
            Assert.Contains(page.OfType<Label>(), label => label.Text == "Enter the OAuth client ID to continue.");
            client.Text = "test-client";
            Assert.DoesNotContain(page.OfType<Label>(), label => label.Text.StartsWith("Enter the ", StringComparison.Ordinal));
            sender.Text = "admin@example.test";
            displayName.Text = "Accounts";
            secret.Text = "test-secret";
            transport.PendingGoogleConnect = token => Task.Delay(Timeout.Infinite, token);
            reconnect.PerformClick();
            Assert.Contains(page.OfType<Label>(), label => label.Text.Contains("Waiting for Google in your browser", StringComparison.Ordinal));
            Assert.False(view.ConfirmCanLeaveAsync().GetAwaiter().GetResult());
            CurrentPage(view).OfType<Button>().Single(button => button.Text == "Cancel").PerformClick();
            Assert.True(SpinWait.SpinUntil(() =>
            {
                Application.DoEvents();
                return reconnect.Enabled;
            }, TimeSpan.FromSeconds(5)));
            Assert.Contains(page.OfType<Label>(), label => label.Text.StartsWith("Google sign-in cancelled.", StringComparison.Ordinal));

            transport.PendingGoogleConnect = null;
            reconnect.PerformClick();
            Assert.True(view.ConfirmCanLeaveAsync().GetAwaiter().GetResult());
            Assert.Empty(view.GetUnsavedChanges());
            Assert.Equal("Accounts", transport.GoogleInput?.SenderDisplayName);
            Assert.Equal(string.Empty, secret.Text);

            displayName.Text = "Changed accounts";
            Assert.Equal(["Email — Sender display name"], view.GetUnsavedChanges());
            ShowSettingsPage(view, "Schedule");
            var runTime = CurrentPage(view).OfType<DateTimePicker>().Single();
            runTime.Value = runTime.Value.AddHours(1);
            ShowSettingsPage(view, "SMS");
            var apiKey = CurrentPage(view).OfType<TextBox>().Single(field => field.UseSystemPasswordChar);
            apiKey.Text = "private-api-key";
            Assert.Equal(["Schedule — Run time", "Email — Sender display name", "SMS — Texto API key"], view.GetUnsavedChanges());
            ShowSettingsPage(view, "Email");
            Assert.Equal("Changed accounts", displayName.Text);
            displayName.Text = "Accounts";
            Assert.Equal(["Schedule — Run time", "SMS — Texto API key"], view.GetUnsavedChanges());
        });
    }

    private static void ShowSettingsPage(Control view, string page) =>
        view.GetType().GetMethod("ShowPage", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(view, [page]);

    private static Panel SettingsPageHost(Control view) => Assert.IsType<Panel>(
        view.Controls.OfType<TableLayoutPanel>().Single().GetControlFromPosition(1, 0));

    private static IEnumerable<Control> CurrentPage(Control view) =>
        Descendants(SettingsPageHost(view)).Where(x => x.Visible);

    private static void InvokeAsync(Control view, string method) =>
        Assert.IsAssignableFrom<Task>(view.GetType().GetMethod(method,
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(view, null)).GetAwaiter().GetResult();

    private static object CreateInternal(string name, params object?[] arguments)
    {
        var type = typeof(CustomersView).Assembly.GetType(name, throwOnError: true)!;
        return Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null, args: arguments, culture: null)!;
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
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

    private sealed class FixedClock : IBusinessClock
    {
        public DateTime UtcNow => new(2026, 11, 20, 0, 0, 0, DateTimeKind.Utc);
        public DateTime LocalNow => UtcNow;
        public DateOnly Today => DateOnly.FromDateTime(UtcNow);
        public string TimeZoneId => "UTC";
    }

    private sealed class ReviewRequiredRunCommunicationService(bool includeOlderRun = false) : ICommunicationService
    {
        private static readonly Guid RunId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly CommunicationRunSummary Run = new(
            RunId, CommunicationRunKind.Manual, CommunicationRunState.ReviewRequired,
            new DateOnly(2026, 11, 20), 2, 2, 1, 1, 0, "Operator",
            new DateTime(2026, 11, 20, 1, 2, 3, DateTimeKind.Utc), true);
        public Guid CurrentRunId => RunId;
        public Guid EmailId { get; } = Guid.NewGuid();
        public Guid SmsId { get; } = Guid.NewGuid();
        public Guid OlderRunId { get; } = Guid.Parse("30000000-0000-0000-0000-000000000002");
        public Guid OlderSmsId { get; } = Guid.NewGuid();
        public List<CommunicationRecordIdentity> PreviewIdentities { get; } = [];
        public List<(Guid, long)> RefreshTargets { get; } = [];
        public List<(Guid, long, CommunicationChannel)> ApprovalTargets { get; } = [];
        private TaskCompletionSource<CommunicationPreview>? pendingPreview;
        private long olderRunRevision = 4;
        private CommunicationRunSummary OlderRun => Run with { RunId = OlderRunId, Revision = olderRunRevision };

        public Task<IReadOnlyList<CommunicationRunSummary>> GetRunsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationRunSummary>>(includeOlderRun ? [Run, OlderRun] : [Run]);
        public Task<CommunicationRunDetail> GetRunAsync(Guid runId, CancellationToken cancellationToken = default)
        {
            var older = runId == OlderRunId;
            var name = older ? "Older customer" : "Alpha";
            return Task.FromResult(new CommunicationRunDetail(older ? OlderRun : Run,
                [new(EmailId, 1, "AAA", name, CommunicationChannel.Email,
                     CommunicationEligibilityState.Eligible, null, "alpha@example.test", "", false, [new(1, "Blue", 3)]),
                 new(older ? OlderSmsId : SmsId, 1, "AAA", name, CommunicationChannel.Sms,
                     CommunicationEligibilityState.Blocked, "DESTINATION_MISSING", "", "", false, [new(1, "Blue", 3)])],
                new(null, 2, 0, 0, 0, 0, [])));
        }
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetHistoryAsync(int? customerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationHistoryRecord>>([]);
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetNeedsAttentionAsync(int? customerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationHistoryRecord>>([]);
        public Task<CommunicationPreview> GetPreviewAsync(CommunicationRecordIdentity identity, CancellationToken cancellationToken = default)
        {
            PreviewIdentities.Add(identity);
            pendingPreview = new();
            return pendingPreview.Task;
        }
        public void CompletePreview()
        {
            var selected = PreviewIdentities[^1];
            var email = selected.MessageId == EmailId;
            pendingPreview!.SetResult(new(selected.RunId, selected.MessageId, selected.RunRevision, Run.Kind,
                Run.State, Run.BusinessDate, Run.UpdatedUtc, 1, "AAA", "Alpha",
                email ? CommunicationChannel.Email : CommunicationChannel.Sms, CommunicationEligibilityState.Eligible,
                null, email ? "alpha@example.test" : "0400000000", email ? "Saved subject" : "",
                email ? "Saved Email body" : "Saved SMS body", "draft-v1", 1, "", []));
        }
        public Task<CommunicationCommandResult> PrepareAsync(PrepareCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> RefreshAsync(RefreshCommunicationRunRequest request, CancellationToken cancellationToken = default)
        {
            RefreshTargets.Add((request.RunId, request.ExpectedRevision));
            return Task.FromResult(new CommunicationCommandResult(CommunicationCommandResultCode.Applied, request.RunId, ++olderRunRevision));
        }
        public Task<CommunicationCommandResult> ApproveAsync(ApproveCommunicationRunRequest request, CancellationToken cancellationToken = default)
        {
            ApprovalTargets.Add((request.RunId, request.ExpectedRevision, request.Channel));
            return Task.FromResult(new CommunicationCommandResult(CommunicationCommandResultCode.Applied, request.RunId, olderRunRevision));
        }
        public Task<CommunicationCommandResult> CancelAsync(CancelCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    private sealed class UnavailableSnapshotCommunicationService : ICommunicationService
    {
        private static readonly Guid RunId = Guid.Parse("20000000-0000-0000-0000-000000000001");
        private static readonly CommunicationRunSummary Run = new(
            RunId, CommunicationRunKind.Manual, CommunicationRunState.Cancelled,
            new DateOnly(2026, 11, 20), 3, 0, 0, 0, 0, "Operator",
            new DateTime(2026, 11, 20, 1, 2, 3, DateTimeKind.Utc), false);

        public Task<IReadOnlyList<CommunicationRunSummary>> GetRunsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationRunSummary>>([Run]);
        public Task<CommunicationRunDetail> GetRunAsync(Guid runId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new CommunicationRunDetail(Run, [], new(null, 0, 0, 0, 0, 0, [])));
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetHistoryAsync(int? customerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationHistoryRecord>>([]);
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetNeedsAttentionAsync(int? customerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationHistoryRecord>>([]);
        public Task<CommunicationPreview> GetPreviewAsync(CommunicationRecordIdentity identity, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> PrepareAsync(PrepareCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> RefreshAsync(RefreshCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> ApproveAsync(ApproveCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> CancelAsync(CancelCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    private sealed class ReviewCommunicationService : ICommunicationService
    {
        public const string PersistedLfBody =
            "SENDING IS UNAVAILABLE\n\nCustomer: Abundance\nOutstanding containers:\n- Blue Bin: 3";
        private readonly Guid runId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        private readonly bool includeHistoricalRevision;
        public CommunicationRecordIdentity Alpha { get; }
        public CommunicationRecordIdentity AlphaPrevious { get; }
        public CommunicationRecordIdentity Zulu { get; }
        public List<CommunicationRecordIdentity> PreviewIdentities { get; } = [];
        private TaskCompletionSource<CommunicationPreview>? pendingPreview;

        public ReviewCommunicationService(bool includeHistoricalRevision = false)
        {
            this.includeHistoricalRevision = includeHistoricalRevision;
            Alpha = new(runId, 2, Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"));
            AlphaPrevious = new(runId, 1, Alpha.MessageId);
            Zulu = new(runId, 2, Guid.Parse("00000000-0000-0000-0000-000000000001"));
        }

        private IReadOnlyList<CommunicationHistoryRecord> History
        {
            get
            {
                var records = new List<CommunicationHistoryRecord>
                {
                    Record(Alpha, "AAA", "Alpha", CommunicationChannel.Email,
                        CommunicationRecordState.ReviewRequired, CommunicationEligibilityState.Eligible, null)
                };
                if (includeHistoricalRevision)
                    records.Add(Record(AlphaPrevious, "AAA", "Alpha", CommunicationChannel.Email,
                        CommunicationRecordState.ReviewRequired, CommunicationEligibilityState.Eligible, null));
                records.Add(Record(Zulu, "ZZZ", "Zulu", CommunicationChannel.Sms,
                    CommunicationRecordState.Blocked, CommunicationEligibilityState.Blocked, "DESTINATION_MISSING"));
                return records;
            }
        }

        private CommunicationRunSummary Run => new(runId, CommunicationRunKind.Manual, CommunicationRunState.ReviewRequired,
            new DateOnly(2026, 11, 20), 2, 2, 1, 1, 0, "Operator", new FixedClock().UtcNow, true);
        public Task<IReadOnlyList<CommunicationRunSummary>> GetRunsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationRunSummary>>([Run]);
        public Task<CommunicationRunDetail> GetRunAsync(Guid runId, CancellationToken cancellationToken = default) =>
            Task.FromResult(new CommunicationRunDetail(Run, [], new(null, 0, 0, 0, 0, 0, [])));
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetHistoryAsync(int? customerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(History);
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetNeedsAttentionAsync(int? customerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationHistoryRecord>>(History
                .Where(x => x.Eligibility is CommunicationEligibilityState.Blocked or CommunicationEligibilityState.Held)
                .ToArray());
        public Task<CommunicationPreview> GetPreviewAsync(CommunicationRecordIdentity identity, CancellationToken cancellationToken = default)
        {
            PreviewIdentities.Add(identity);
            pendingPreview = new();
            return pendingPreview.Task;
        }
        public void CompletePreview() => pendingPreview!.SetResult(Preview(PreviewIdentities[^1]));
        public CommunicationPreview Preview(CommunicationRecordIdentity identity)
        {
            var record = Assert.Single(History, x => x.Identity == identity);
            return new CommunicationPreview(
                identity.RunId, identity.MessageId, identity.RunRevision, record.RunKind, record.RunState,
                record.BusinessDate, record.PreparedUtc, record.CustomerId, record.CustomerCode,
                record.CustomerName, record.Channel, record.Eligibility, record.ReasonCode,
                record.Destination, "Persisted subject", PersistedLfBody, "draft-v1", 1, new string('A', 64), []);
        }
        public Task<CommunicationCommandResult> PrepareAsync(PrepareCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> RefreshAsync(RefreshCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> ApproveAsync(ApproveCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> CancelAsync(CancelCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        private CommunicationHistoryRecord Record(
            CommunicationRecordIdentity identity, string code, string name, CommunicationChannel channel,
            CommunicationRecordState state, CommunicationEligibilityState eligibility, string? reason) =>
            new(identity, CommunicationRunKind.Manual,
                CommunicationRunState.ReviewRequired,
                new DateOnly(2026, 11, 20),
                new DateTime(2026, 11, 20, (int)identity.RunRevision + 2, 0, 0, DateTimeKind.Utc),
                code == "AAA" ? 1 : 2, code, name, channel, state, eligibility, reason,
                channel == CommunicationChannel.Email ? "alpha@example.test" : string.Empty);
    }

    private sealed class SettingsCommunicationService : ICommunicationSettingsService
    {
        private CommunicationSettingsModel? saved;
        public IReadOnlyList<CommunicationPermissionModel> OperatorRows { get; set; } =
            [new(5, "operator", UserRole.Operator, true, false, 3, 1)];
        public Task<IReadOnlyList<CommunicationPermissionModel>>? PendingPermissions { get; set; }
        public Task<CommunicationSettingsModel>? PendingSave { get; set; }
        public List<SaveCommunicationSettingsRequest> Saves { get; } = [];
        public int PermissionSaveCalls { get; private set; }

        public Task<CommunicationSettingsModel> GetAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(saved ?? new CommunicationSettingsModel(
                2, CommunicationDefaultChannels.Both, CommunicationMode.ScheduledApproval,
                DayOfWeek.Friday, new TimeOnly(13, 0), "Australia/Sydney",
                CommunicationEmailProviderKind.GmailApi, CommunicationSmsProviderKind.Texto, 1));

        public Task<IReadOnlyList<CommunicationPermissionModel>> GetPermissionsAsync(CancellationToken cancellationToken = default) =>
            PendingPermissions ?? Task.FromResult(OperatorRows);

        public Task<CommunicationSettingsModel> SaveAsync(SaveCommunicationSettingsRequest request, CancellationToken cancellationToken = default)
        {
            Saves.Add(request);
            return PendingSave ?? Task.FromResult(saved = new CommunicationSettingsModel(
                request.ExpectedRevision + 1, request.DefaultChannels, request.Mode,
                request.ScheduleDay, request.ScheduleLocalTime, request.TimeZoneId,
                request.EmailProvider, request.SmsProvider, 2));
        }

        public Task<CommunicationPermissionModel> SavePermissionAsync(SaveCommunicationPermissionRequest request, CancellationToken cancellationToken = default)
        {
            PermissionSaveCalls++;
            return Task.FromResult(new CommunicationPermissionModel(
                request.UserId, "operator", UserRole.Operator, request.CanPrepareManual,
                request.CanApproveScheduled, request.ExpectedRevision + 1, 1));
        }

        public Task<NewCustomerCommunicationDefaults> GetNewCustomerDefaultsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new NewCustomerCommunicationDefaults(true, true));
    }

    private sealed class AdministrationSettingsService : IUserService, IBusinessInformationService, IDeveloperDatabaseToolsService
    {
        public Func<string?, Task<string>>? Stage { get; init; }
        public Task<IReadOnlyList<UserAdministrationUser>> GetUsersAsync(CancellationToken token = default) =>
            Task.FromResult<IReadOnlyList<UserAdministrationUser>>(
                [new(3, "sample", "Sample Operator", UserRole.Operator, true, false, false, null)]);
        public Task<BusinessInformation> GetAsync(CancellationToken token = default) =>
            Task.FromResult(new BusinessInformation("Sample business", "", "", "", "", "", ""));
        public Task<DeveloperDatabaseToolsStatus> GetStatusAsync(CancellationToken token = default) =>
            Task.FromResult(new DeveloperDatabaseToolsStatus("test.db", "backups", false));
        public Task CreateUserAsync(string username, string displayName, string password, UserRole role, CancellationToken token = default) => throw new NotSupportedException();
        public Task SetActiveAsync(int id, bool active, CancellationToken token = default) => throw new NotSupportedException();
        public Task ResetPasswordAsync(int id, string password, CancellationToken token = default) => throw new NotSupportedException();
        public Task SetLockedAsync(int id, bool locked, CancellationToken token = default) => throw new NotSupportedException();
        public Task SetRoleAsync(int id, UserRole role, CancellationToken token = default) => throw new NotSupportedException();
        public Task SaveAsync(BusinessInformation info, CancellationToken token = default) => throw new NotSupportedException();
        public Task BackupAsync(string path, CancellationToken token = default) => throw new NotSupportedException();
        public Task<string> StageLoadAsync(string path, CancellationToken token = default) =>
            Stage?.Invoke(path) ?? throw new NotSupportedException();
        public Task<string> StageFreshAsync(CancellationToken token = default) =>
            Stage?.Invoke(null) ?? throw new NotSupportedException();
    }

    private sealed class SettingsCommunicationTestService : ICommunicationTestService
    {
        public int SettingsStatusReads { get; private set; }
        public Task? PendingStatus { get; set; }
        public Func<CancellationToken, Task>? PendingGoogleConnect { get; set; }
        public GoogleWorkspaceConnectionInput? GoogleInput { get; private set; }

        public async Task<(CommunicationTestConnectionStatus Connection, CommunicationTestResult? LastResult)> GetSettingsStatusAsync(
            CommunicationChannel channel, CancellationToken cancellationToken = default)
        {
            SettingsStatusReads++;
            if (PendingStatus is { } pending) await pending;
            return (Connection(channel), LastResult(channel));
        }

        public Task<CommunicationTestConnectionStatus> GetConnectionStatusAsync(
            CommunicationChannel channel, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        private static CommunicationTestConnectionStatus Connection(CommunicationChannel channel) =>
            channel == CommunicationChannel.Email
                ? new CommunicationTestConnectionStatus(channel, "Google Workspace", "admin@example.test", 2,
                    "email-scope", true, true, "Verified account", DateTime.UtcNow)
                : new CommunicationTestConnectionStatus(channel, "Texto", "BinTracker", 2,
                    "sms-scope", true, false, "Credential scope changed; reconnect.");

        public async Task<CommunicationTestConnectionStatus> ConfigureGoogleWorkspaceAsync(
            GoogleWorkspaceConnectionInput input, CancellationToken cancellationToken = default)
        {
            GoogleInput = input;
            if (PendingGoogleConnect is { } connect) await connect(cancellationToken);
            return Connection(CommunicationChannel.Email);
        }
        public Task<CommunicationTestConnectionStatus> ConfigureTextoAsync(
            TextoConnectionInput input, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task DisconnectAsync(CommunicationChannel channel, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationTestConfirmation> PrepareAsync(
            CommunicationChannel channel, string destination, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationTestResult> SendAsync(
            CommunicationTestConfirmation confirmation, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationTestResult?> GetLastResultAsync(
            CommunicationChannel channel, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        private static CommunicationTestResult? LastResult(CommunicationChannel channel) =>
            channel == CommunicationChannel.Email
                ? new CommunicationTestResult(
                    Guid.Parse("10000000-0000-0000-0000-000000000001"), channel,
                    "Google Workspace", "admin@example.test", "jack@example.test",
                    CommunicationTestOutcome.Submitting, DateTime.UtcNow, null, null, null, false)
                : null;
        public Task<CommunicationTestResult> AcknowledgeUnknownAsync(
            CommunicationChannel channel, Guid clientOperationId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
