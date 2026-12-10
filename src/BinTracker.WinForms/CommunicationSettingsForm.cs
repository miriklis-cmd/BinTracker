using BinTracker.Core;
using BinTracker.Services;
using System.Diagnostics;

namespace BinTracker.WinForms;

internal sealed record SettingsWorkflowActions(
    Action ChangePassword,
    Func<Control>? ManageUsers,
    Func<Control>? BusinessInformation,
    Action ImportExcel,
    Action ImportHistory,
    Action AuditTrail,
    Func<Control>? DeveloperTools);

internal sealed class SettingsView : UserControl
{
    private static readonly Color Divider = Color.FromArgb(224, 230, 236);
    private static readonly Color MenuSelected = Color.FromArgb(218, 229, 243);
    private static readonly Color Ink = Color.FromArgb(29, 39, 54);
    private static readonly Color Muted = Color.FromArgb(80, 90, 105);

    private readonly UserSession session;
    private readonly ICommunicationSettingsService settingsService;
    private readonly ICommunicationTestService? testService;
    private readonly SettingsWorkflowActions actions;
    private readonly Panel pageHost = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White, Margin = Padding.Empty };
    private readonly FlowLayoutPanel menu = new()
    {
        Dock = DockStyle.Fill,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoScroll = true,
        BackColor = Color.White,
        Margin = new Padding(0, 0, 1, 0),
        Padding = new Padding(8, 10, 8, 10)
    };
    private readonly Dictionary<string, Control> pages = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Button> menuButtons = new(StringComparer.Ordinal);
    private readonly FlowLayoutPanel communicationChildren = new()
    {
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        AutoSize = true,
        Visible = false,
        Margin = Padding.Empty,
        Padding = Padding.Empty
    };

    private readonly ComboBox defaults = DropDown();
    private readonly ComboBox mode = DropDown();
    private readonly ComboBox emailProvider = DropDown();
    private readonly ComboBox smsProvider = DropDown();
    private readonly ComboBox day = DropDown();
    private readonly DateTimePicker time = new() { Format = DateTimePickerFormat.Time, ShowUpDown = true, Width = 150 };
    private readonly TextBox timeZone = new() { Width = 360 };
    private readonly Dictionary<CommunicationChannel, ChannelControls> channelControls = [];
    private readonly FlowLayoutPanel permissionRows = new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        FlowDirection = FlowDirection.TopDown,
        WrapContents = false,
        Margin = Padding.Empty
    };
    private readonly List<PermissionRow> permissionModels = [];
    private int permissionLoadVersion;
    private CommunicationSettingsModel? persisted;
    private bool savingSettings;
    private bool savingPermissions;
    private readonly Label generalSaveFeedback = ValueLabel(string.Empty);
    private readonly Label scheduleSaveFeedback = ValueLabel(string.Empty);
    private string selectedPage = "My Profile";

    internal SettingsView(
        UserSession session,
        ICommunicationSettingsService settingsService,
        ICommunicationTestService? testService,
        SettingsWorkflowActions actions)
    {
        this.session = session;
        this.settingsService = settingsService;
        this.testService = testService;
        this.actions = actions;

        Dock = DockStyle.Fill;
        BackColor = Color.White;
        AutoScaleMode = AutoScaleMode.Dpi;
        MinimumSize = new Size(760, 500);

        ConfigureChoices();
        Build();
        ShowPage("My Profile");
        Load += async (_, _) => await LoadSettingsAsync();
    }

    internal SettingsView(
        UserSession session,
        ICommunicationSettingsService settingsService,
        ICommunicationTestService? testService)
        : this(session, settingsService, testService, new(
            () => { }, null, null, () => { }, () => { }, () => { }, null))
    {
    }

    private void ConfigureChoices()
    {
        SetChoices<CommunicationDefaultChannels>(defaults,
        [
            new(CommunicationDefaultChannels.None, "None"),
            new(CommunicationDefaultChannels.Email, "Email"),
            new(CommunicationDefaultChannels.Sms, "SMS"),
            new(CommunicationDefaultChannels.Both, "Email and SMS")
        ]);
        SetChoices<CommunicationMode>(mode,
        [
            new(CommunicationMode.ManualOnly, "Manual only"),
            new(CommunicationMode.ScheduledApproval, "Scheduled with approval"),
            new(CommunicationMode.FullyAutomatic, "Fully automatic")
        ]);
        SetChoices<CommunicationEmailProviderKind>(emailProvider,
        [
            new(CommunicationEmailProviderKind.GmailApi, "Google Workspace"),
            new(CommunicationEmailProviderKind.MicrosoftGraph, "Microsoft 365 — unavailable"),
            new(CommunicationEmailProviderKind.SecureSmtp, "Secure SMTP — unavailable"),
            new(CommunicationEmailProviderKind.None, "None")
        ]);
        SetChoices<CommunicationSmsProviderKind>(smsProvider,
        [
            new(CommunicationSmsProviderKind.Texto, "Texto"),
            new(CommunicationSmsProviderKind.None, "None")
        ]);
        SetChoices(day, Enum.GetValues<DayOfWeek>().Select(value => new Choice<DayOfWeek>(value, value.ToString())).ToArray());
    }

    private void Build()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Divider
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 264F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.Controls.Add(menu, 0, 0);
        root.Controls.Add(pageHost, 1, 0);

        AddMenu("My Profile");
        AddMenu("Business Information", administratorOnly: true);
        AddMenu("Manage Users", administratorOnly: true);
        AddCommunicationsMenu();
        AddMenu("Imports", administratorOnly: true);
        AddMenu("Audit Trail", administratorOnly: true);
        AddMenu("Developer Tools", administratorOnly: true);

        pages["My Profile"] = BuildProfilePage();
        pages["General"] = IsAdministrator ? BuildGeneralPage() : RestrictedPage("General");
        pages["Email"] = IsAdministrator ? BuildChannelPage(CommunicationChannel.Email) : RestrictedPage("Email");
        pages["SMS"] = IsAdministrator ? BuildChannelPage(CommunicationChannel.Sms) : RestrictedPage("SMS");
        pages["Schedule"] = IsAdministrator ? BuildSchedulePage() : RestrictedPage("Schedule");
        pages["Permissions"] = BuildPermissionsPage();
        pages["Imports"] = BuildImportsPage();
        pages["Audit Trail"] = BuildWorkflowPage(
            "Audit Trail", "Inspect the existing append-only audit trail and Administrator review evidence.",
            "View audit trail", actions.AuditTrail, administratorOnly: true);

        Controls.Add(root);
    }

    private void AddCommunicationsMenu()
    {
        var parent = MenuButton("Communications", indented: false);
        parent.Click += (_, _) => communicationChildren.Visible = !communicationChildren.Visible;
        parent.Paint += (_, e) => DrawMenuIndicator(parent, e.Graphics, communicationChildren.Visible);
        communicationChildren.VisibleChanged += (_, _) => parent.Invalidate();
        menu.Controls.Add(parent);
        foreach (var child in new[] { "General", "Email", "SMS", "Schedule", "Permissions" })
        {
            var button = MenuButton(child, indented: true);
            button.Click += (_, _) => ShowPage(child);
            communicationChildren.Controls.Add(button);
            menuButtons[child] = button;
        }
        menu.Controls.Add(communicationChildren);
    }

    private void AddMenu(string title, bool administratorOnly = false)
    {
        var button = MenuButton(title, indented: false);
        button.Click += (_, _) => ShowPage(title);
        button.AccessibleDescription = administratorOnly ? "Administrator access required" : null;
        button.Paint += (_, e) => DrawMenuIndicator(button, e.Graphics, expanded: false);
        menu.Controls.Add(button);
        menuButtons[title] = button;
    }

    private static Button MenuButton(string text, bool indented) => new()
    {
        Text = text,
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.White },
        BackColor = Color.White,
        ForeColor = Ink,
        TextAlign = ContentAlignment.MiddleLeft,
        Width = 228,
        Height = 40,
        Padding = new Padding(indented ? 43 : 23, 0, 3, 0),
        Margin = Padding.Empty,
        UseCompatibleTextRendering = false
    };

    private static void DrawMenuIndicator(Button button, Graphics graphics, bool expanded)
    {
        var scale = button.DeviceDpi / 96F;
        var x = button.Padding.Left - 10 * scale;
        var y = button.ClientSize.Height / 2F;
        var d = 3 * scale;
        using var pen = new Pen(Muted, 1.4F * scale);
        graphics.DrawLines(pen, expanded
            ? [new PointF(x - d, y - d / 2), new(x, y + d / 2), new(x + d, y - d / 2)]
            : [new PointF(x - d / 2, y - d), new(x + d / 2, y), new(x - d / 2, y + d)]);
    }

    private void ShowPage(string page)
    {
        if (!pages.TryGetValue(page, out var control))
        {
            var factory = page switch
            {
                "Business Information" => actions.BusinessInformation,
                "Manage Users" => actions.ManageUsers,
                "Developer Tools" => actions.DeveloperTools,
                _ => null
            };
            control = IsAdministrator && factory is not null ? factory() : RestrictedPage(page);
            pages.Add(page, control);
        }
        selectedPage = page;
        foreach (Control existingPage in pageHost.Controls)
            existingPage.Visible = false;
        pageHost.AutoScroll = control.Dock != DockStyle.Fill;
        if (control.Parent != pageHost)
            pageHost.Controls.Add(control);
        control.Visible = true;
        control.BringToFront();
        foreach (var item in menuButtons)
        {
            var color = string.Equals(item.Key, page, StringComparison.Ordinal) ? MenuSelected : Color.White;
            item.Value.BackColor = color;
            item.Value.FlatAppearance.MouseOverBackColor = color;
        }
        if (new[] { "General", "Email", "SMS", "Schedule", "Permissions" }.Contains(page, StringComparer.Ordinal))
            communicationChildren.Visible = true;
        if (page == "Permissions" && IsAdministrator) _ = LoadPermissionsAsync();
        if (page is "Email" or "SMS")
        {
            var channel = page == "Email" ? CommunicationChannel.Email : CommunicationChannel.Sms;
            UpdateProviderFields(channel);
            _ = LoadChannelAsync(channel);
        }
    }

    private Control BuildProfilePage()
    {
        var body = Page("My Profile", "Your current signed-in account and session.");
        AddReadOnly(body, "Display name", session.DisplayName);
        AddReadOnly(body, "Username", session.Username);
        AddReadOnly(body, "Role", session.Role.ToString());
        AddReadOnly(body, "Logged in", session.LoginUtc?.ToLocalTime().ToString("dd/MM/yyyy HH:mm") ?? "Unknown");
        AddReadOnly(body, "Session ID", session.SessionId);
        AddFullRow(body, ActionButton("Change password", actions.ChangePassword));
        return WrapPage(body);
    }

    private Control BuildGeneralPage()
    {
        var body = Page("General", "Choose defaults for newly created customers and how reminder runs are controlled.");
        AddField(body, "Default for new customers", defaults);
        AddField(body, "Reminder mode", mode);
        AddFullRow(body, ActionButton("Save general settings", async () => await SaveSettingsPageAsync("General")));
        AddFullRow(body, generalSaveFeedback);
        return WrapPage(body);
    }

    private Control BuildSchedulePage()
    {
        var body = Page("Schedule", "Set the business-local reminder schedule. Saving does not prepare or send a reminder.");
        AddField(body, "Schedule day", day);
        AddField(body, "Run time", time);
        AddField(body, "Business time zone", timeZone);
        AddFullRow(body, ActionButton("Save schedule", async () => await SaveSettingsPageAsync("Schedule")));
        AddFullRow(body, scheduleSaveFeedback);
        return WrapPage(body);
    }

    private Control BuildChannelPage(CommunicationChannel channel)
    {
        var isEmail = channel == CommunicationChannel.Email;
        var title = isEmail ? "Email" : "SMS";
        var body = Page(title, isEmail
            ? "Connect your email account and send a test email to yourself."
            : "Connect your SMS account and send a test SMS to yourself.");
        body.ColumnStyles[0] = new ColumnStyle(SizeType.Absolute, 178F);
        var provider = isEmail ? emailProvider : smsProvider;
        provider.Enabled = false;
        AddSection(body, "Provider");
        AddField(body, "Provider", provider, compact: true);
        var pending = new Label
        {
            AutoSize = true, ForeColor = Muted, Visible = false,
            Text = "Save the provider choice before using connection actions."
        };
        AddFullRow(body, pending);

        AddSection(body, "Sender");
        var sender = ValueLabel("Not connected");
        AddField(body, "Current sender", sender, compact: true);
        var senderFields = ProviderFields();
        var senderInput = new TextBox { Width = 320 };
        var senderName = new TextBox { Width = 320 };
        AddField(senderFields, isEmail ? "Sender email" : "Registered sender / number", senderInput, compact: true);
        if (isEmail)
            AddField(senderFields, "Sender display name", senderName, compact: true);
        AddFullRow(body, senderFields);

        AddSection(body, "Connection");
        var connectionState = new Label { AutoSize = true, Font = new Font("Segoe UI Semibold", 10F), Text = "Not connected" };
        var connectionDetail = new Label { AutoSize = true, ForeColor = Muted, MaximumSize = new Size(490, 0) };
        AddField(body, "Status", connectionState, compact: true);
        AddField(body, "Details", connectionDetail, compact: true);
        var destination = new TextBox { Width = 320 };
        AddField(body, isEmail ? "Your email" : "Your mobile", destination, compact: true);
        var connect = ActionButton("Connect", async () => await ConfigureProviderAsync(channel));
        var cancel = ActionButton("Cancel", () =>
        {
            var controls = channelControls[channel];
            controls.CancelConnect.Enabled = false;
            controls.ConnectFeedback.Text = "Cancelling Google sign-in…";
            controls.ConnectCancellation?.Cancel();
        });
        cancel.Visible = false;
        var disconnect = ActionButton("Disconnect", async () => await DisconnectProviderAsync(channel));
        var send = ActionButton(isEmail ? "Send test email" : "Send test SMS", async () => await SendTestAsync(channel));
        foreach (var action in new[] { connect, disconnect, send })
        {
            action.MinimumSize = new Size(106, 32);
            action.Enabled = false;
        }
        cancel.MinimumSize = connect.MinimumSize;
        var connectFeedback = new Label { AutoSize = true, ForeColor = Muted, MaximumSize = new Size(490, 0) };
        AddFullRow(body, connectFeedback);
        AddFullRow(body, ButtonRow(connect, cancel, disconnect, send));

        var setup = ProviderFields();
        AddSection(setup, "Connection setup");
        var credentialOne = new TextBox { Width = 320, UseSystemPasswordChar = !isEmail };
        var credentialTwo = new TextBox { Width = 320, UseSystemPasswordChar = true };
        AddField(setup, isEmail ? "OAuth client ID" : "Texto API key", credentialOne, compact: true);
        if (isEmail)
        {
            AddField(setup, "OAuth client secret", credentialTwo, compact: true);
            AddField(setup, string.Empty, ActionButton("Set up Google Workspace", ShowGoogleSetupHelp), compact: true);
        }
        AddFullRow(setup, new Label
        {
            AutoSize = true, ForeColor = Muted, MaximumSize = new Size(550, 0),
            Text = "Connect or Reconnect verifies and securely saves the sender and credentials."
        });
        AddFullRow(body, setup);

        AddSection(body, "Last test");
        var last = new Label { AutoSize = true, ForeColor = Ink, MaximumSize = new Size(620, 0), Text = "No test result recorded." };
        AddFullRow(body, last);
        var acknowledge = ActionButton("Acknowledge unknown outcome", async () => await AcknowledgeUnknownAsync(channel));
        acknowledge.Visible = false;
        AddFullRow(body, acknowledge);

        var save = ActionButton("Save", async () => await SaveSettingsPageAsync(title));
        save.Enabled = false;
        save.Anchor = AnchorStyles.Right;
        var saveError = new Label
        {
            AutoSize = true, ForeColor = Color.Firebrick, MaximumSize = new Size(470, 0), Visible = false,
            Margin = new Padding(0, 8, 8, 0)
        };
        var footer = new TableLayoutPanel
        {
            AutoSize = true, Dock = DockStyle.Bottom, ColumnCount = 2, RowCount = 1,
            Padding = new Padding(28, 6, 28, 6), BackColor = Color.White
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.Controls.Add(saveError, 0, 0);
        footer.Controls.Add(save, 1, 0);
        footer.Paint += (_, e) => e.Graphics.DrawLine(SystemPens.ControlLight, 0, 0, footer.ClientSize.Width, 0);

        channelControls[channel] = new(
            provider, sender, connectionState, connectionDetail, last, destination, send, acknowledge,
            credentialOne, credentialTwo, senderInput, senderName, senderFields, setup, pending, save, saveError, connect, disconnect,
            cancel, connectFeedback);
        foreach (var input in new[] { credentialOne, credentialTwo, senderInput })
        {
            input.TextChanged += (_, _) =>
            {
                var controls = channelControls[channel];
                if (controls.MissingConnectField == input && !string.IsNullOrWhiteSpace(input.Text))
                    ClearConnectFeedback(controls);
            };
        }
        provider.SelectedIndexChanged += (_, _) => UpdateProviderFields(channel);
        var scroller = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        scroller.Controls.Add(WrapPage(body));
        var page = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        page.Controls.Add(scroller);
        page.Controls.Add(footer);
        return page;
    }

    // Optional rows need their own group so hiding unsupported setup keeps the value column aligned.
    private static TableLayoutPanel ProviderFields()
    {
        var fields = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Top, ColumnCount = 2, Margin = Padding.Empty, Visible = false };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 178F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        return fields;
    }

    private Control BuildPermissionsPage()
    {
        if (!IsAdministrator) return RestrictedPage("Permissions");
        var body = Page("Permissions", "Each Operator has independent Communications capabilities. Turning these off keeps the account and its history.");
        AddFullRow(body, new Label
        {
            AutoSize = true,
            ForeColor = Muted,
            MaximumSize = new Size(760, 0),
            Text = "Use Manage users to add accounts, change roles or disable access. Save or undo checkbox edits before refreshing the Operator list."
        });
        AddFullRow(body, ButtonRow(
            ActionButton("Manage users", () => ShowPage("Manage Users")),
            ActionButton("Refresh operators", async () => await LoadPermissionsAsync())));
        var headings = new TableLayoutPanel { Width = 650, Height = 52, ColumnCount = 3, Margin = new Padding(0, 16, 0, 0) };
        headings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        headings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        headings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        headings.Controls.Add(HeaderLabel("Operator"), 0, 0);
        headings.Controls.Add(HeaderLabel("Prepare manual and one-off reminders"), 1, 0);
        headings.Controls.Add(HeaderLabel("Approve scheduled runs"), 2, 0);
        AddFullRow(body, headings);
        AddFullRow(body, permissionRows);
        AddFullRow(body, ActionButton("Save permissions", async () =>
        {
            if (savingPermissions) return;
            savingPermissions = true;
            try { await SavePermissionsAsync(); }
            finally { savingPermissions = false; }
        }));
        return WrapPage(body);
    }

    private Control BuildImportsPage()
    {
        if (!IsAdministrator) return RestrictedPage("Imports");
        var body = Page("Imports", "Import an Excel workbook or inspect durable import history.");
        AddFullRow(body, ButtonRow(ActionButton("Import Excel", actions.ImportExcel), ActionButton("Import History", actions.ImportHistory)));
        AddFullRow(body, new Label
        {
            Text = "Import Excel continues to use the established modal analysis, mapping, review and execution wizard.",
            AutoSize = true,
            ForeColor = Muted,
            MaximumSize = new Size(720, 0)
        });
        return WrapPage(body);
    }

    private Control BuildWorkflowPage(string title, string description, string buttonText, Action action, bool administratorOnly)
    {
        if (administratorOnly && !IsAdministrator) return RestrictedPage(title);
        var body = Page(title, description);
        AddFullRow(body, ActionButton(buttonText, action));
        return WrapPage(body);
    }

    private Control RestrictedPage(string title)
    {
        var body = Page(title, "Administrator access is required for this Settings page.");
        AddFullRow(body, new Label
        {
            Text = "You can view your profile, but this workflow requires a current Administrator account.",
            AutoSize = true,
            ForeColor = Color.Firebrick
        });
        return WrapPage(body);
    }

    private async Task LoadSettingsAsync()
    {
        try
        {
            persisted = await settingsService.GetAsync();
            Select(defaults, persisted.DefaultChannels);
            Select(mode, persisted.Mode);
            Select(emailProvider, persisted.EmailProvider);
            Select(smsProvider, persisted.SmsProvider);
            emailProvider.Enabled = IsAdministrator;
            smsProvider.Enabled = IsAdministrator;
            Select(day, persisted.ScheduleDay);
            time.Value = DateTime.Today.Add(persisted.ScheduleLocalTime.ToTimeSpan());
            timeZone.Text = persisted.TimeZoneId;
            UpdateProviderFields(CommunicationChannel.Email);
            UpdateProviderFields(CommunicationChannel.Sms);
            if (selectedPage is "Email" or "SMS")
                await LoadChannelAsync(selectedPage == "Email" ? CommunicationChannel.Email : CommunicationChannel.Sms);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task SaveSettingsPageAsync(string page)
    {
        if (!IsAdministrator || persisted is null || savingSettings) return;
        var providerPage = page is "Email" or "SMS";
        var channel = page == "Email" ? CommunicationChannel.Email : CommunicationChannel.Sms;
        var controls = providerPage ? channelControls[channel] : null;
        var feedback = page == "General" ? generalSaveFeedback : scheduleSaveFeedback;
        if (controls is not null && (controls.ActionInProgress || ProviderChoiceIsConfirmed(channel))) return;
        var request = new SaveCommunicationSettingsRequest(
            Guid.NewGuid(), persisted.Revision,
            page == "General" ? Selected<CommunicationDefaultChannels>(defaults) : persisted.DefaultChannels,
            page == "General" ? Selected<CommunicationMode>(mode) : persisted.Mode,
            page == "Schedule" ? Selected<DayOfWeek>(day) : persisted.ScheduleDay,
            page == "Schedule" ? TimeOnly.FromDateTime(time.Value) : persisted.ScheduleLocalTime,
            page == "Schedule" ? timeZone.Text : persisted.TimeZoneId,
            page == "Email" ? Selected<CommunicationEmailProviderKind>(emailProvider) : persisted.EmailProvider,
            page == "SMS" ? Selected<CommunicationSmsProviderKind>(smsProvider) : persisted.SmsProvider);
        savingSettings = true;
        Enabled = false;
        if (controls is null) feedback.Text = string.Empty;
        if (controls is not null)
        {
            controls.LoadVersion++;
            ClearChannelStatus(controls, "Saving provider…");
            controls.SaveError.Visible = false;
        }
        try
        {
            persisted = await settingsService.SaveAsync(request);
            if (controls is null)
            {
                feedback.ForeColor = Color.ForestGreen;
                feedback.Text = $"{page} settings saved. No message was sent.";
            }
        }
        catch (Exception ex)
        {
            if (controls is null)
            {
                feedback.ForeColor = Color.Firebrick;
                feedback.Text = $"Could not save {page.ToLowerInvariant()} settings. {ex.Message}";
            }
            else
            {
                controls.SaveError.Text = $"Provider could not be saved. {ex.Message}";
                controls.SaveError.Visible = true;
            }
        }
        finally
        {
            savingSettings = false;
            Enabled = true;
            UpdateProviderFields(CommunicationChannel.Email);
            UpdateProviderFields(CommunicationChannel.Sms);
        }
        if (controls is not null)
            await LoadChannelAsync(channel);
    }

    private bool ProviderChoiceIsConfirmed(CommunicationChannel channel) =>
        persisted is not null && (channel == CommunicationChannel.Email
            ? Selected<CommunicationEmailProviderKind>(emailProvider) == persisted.EmailProvider
            : Selected<CommunicationSmsProviderKind>(smsProvider) == persisted.SmsProvider);

    private bool ProviderIsSupported(CommunicationChannel channel) =>
        channel == CommunicationChannel.Email
            ? persisted?.EmailProvider == CommunicationEmailProviderKind.GmailApi
            : persisted?.SmsProvider == CommunicationSmsProviderKind.Texto;

    private void UpdateProviderFields(CommunicationChannel channel)
    {
        if (!channelControls.TryGetValue(channel, out var controls)) return;
        var hasSelection = persisted is not null && controls.Provider.SelectedIndex >= 0;
        var supported = hasSelection && (channel == CommunicationChannel.Email
            ? Selected<CommunicationEmailProviderKind>(emailProvider) == CommunicationEmailProviderKind.GmailApi
            : Selected<CommunicationSmsProviderKind>(smsProvider) == CommunicationSmsProviderKind.Texto);
        controls.SenderFields.Visible = supported;
        controls.SetupFields.Visible = supported;
        var dirty = hasSelection && !ProviderChoiceIsConfirmed(channel);
        controls.Pending.Visible = dirty;
        controls.Save.Enabled = dirty && IsAdministrator && !savingSettings && !controls.ActionInProgress;
        var canAct = hasSelection && !dirty && IsAdministrator && !savingSettings && !controls.ActionInProgress;
        controls.Connect.Enabled = canAct && controls.Connection is not null;
        controls.Disconnect.Enabled = canAct && controls.Connection?.IsConfigured == true;
        controls.Acknowledge.Enabled = canAct && controls.Acknowledge.Tag is Guid;
        controls.Send.Enabled = canAct && controls.Connection is { IsConfigured: true, IsVerified: true } connection &&
            controls.Acknowledge.Tag is null && !(connection.BackoffUntilUtc is { } backoff && backoff > DateTime.UtcNow);
    }

    private static void ClearChannelStatus(ChannelControls controls, string message)
    {
        controls.Sender.Text = "—";
        controls.ConnectionState.Text = message;
        controls.ConnectionState.ForeColor = Ink;
        controls.ConnectionDetail.Text = string.Empty;
        controls.Last.Text = string.Empty;
        controls.Connect.Text = "Connect";
        controls.Connection = null;
        controls.Connect.Enabled = controls.Send.Enabled = controls.Disconnect.Enabled = false;
        controls.Acknowledge.Visible = false;
        controls.Acknowledge.Tag = null;
    }

    private async Task LoadChannelAsync(CommunicationChannel channel)
    {
        if (!channelControls.TryGetValue(channel, out var controls) || persisted is null ||
            controls.ActionInProgress) return;
        var loadVersion = ++controls.LoadVersion;
        var savedEmail = persisted.EmailProvider;
        var savedSms = persisted.SmsProvider;
        bool IsCurrentRead() => loadVersion == controls.LoadVersion && persisted is { } saved &&
            (channel == CommunicationChannel.Email ? saved.EmailProvider == savedEmail : saved.SmsProvider == savedSms);
        ClearChannelStatus(controls, "Checking connection…");
        if (!IsAdministrator || testService is null)
        {
            controls.ConnectionState.Text = "Not connected";
            controls.ConnectionDetail.Text = IsAdministrator ? "Test-send service is unavailable." : "Administrator access is required.";
            controls.Send.Enabled = false;
            controls.Connect.Enabled = false;
            controls.Disconnect.Enabled = false;
            return;
        }
        try
        {
            var (status, last) = await testService.GetSettingsStatusAsync(channel);
            if (!IsCurrentRead() || persisted is not { } saved) return;
            var supported = ProviderIsSupported(channel);
            var expectedName = channel == CommunicationChannel.Email ? "Google Workspace" : "Texto";
            var matches = supported && string.Equals(status.Provider, expectedName, StringComparison.Ordinal);
            if (matches && status.IsConfigured && status.IsVerified)
            {
                controls.ConnectionState.Text = "● Connected";
                controls.ConnectionState.ForeColor = Color.ForestGreen;
                controls.Connect.Text = "Reconnect";
            }
            else if (matches && status.IsConfigured)
            {
                controls.ConnectionState.Text = "Reconnect required";
                controls.ConnectionState.ForeColor = Color.Firebrick;
                controls.Connect.Text = "Reconnect";
            }
            else
            {
                controls.ConnectionState.Text = "Not connected";
                controls.ConnectionState.ForeColor = Color.Firebrick;
            }
            controls.Sender.Text = matches && !string.IsNullOrWhiteSpace(status.Sender) ? status.Sender : "—";
            var none = channel == CommunicationChannel.Email
                ? saved.EmailProvider == CommunicationEmailProviderKind.None
                : saved.SmsProvider == CommunicationSmsProviderKind.None;
            controls.ConnectionDetail.Text = matches ? status.StatusText : supported
                ? "Provider settings changed. Reopen Settings to reload."
                : none ? "No provider is selected." : "This provider is unavailable.";
            controls.Connection = matches ? status : null;
            controls.Last.Text = last switch
            {
                null => "No test result recorded.",
                { Outcome: CommunicationTestOutcome.Submitting } =>
                    $"Outcome unknown — {last.Channel} to {last.Destination} at {last.UpdatedUtc.ToLocalTime():dd/MM/yyyy HH:mm:ss}. " +
                    "Acknowledge before another test; acknowledgement does not send or retry.",
                _ => $"{last.Outcome} at {last.UpdatedUtc.ToLocalTime():dd/MM/yyyy HH:mm:ss} — provider acceptance is not delivery."
            };
            controls.Acknowledge.Visible = last?.Outcome == CommunicationTestOutcome.Submitting;
            controls.Acknowledge.Tag = last?.Outcome == CommunicationTestOutcome.Submitting ? last.ClientOperationId : null;
            UpdateProviderFields(channel);
        }
        catch (Exception ex)
        {
            if (!IsCurrentRead()) return;
            controls.ConnectionState.Text = "Connection status unavailable";
            controls.ConnectionState.ForeColor = Color.Firebrick;
            controls.ConnectionDetail.Text = ex.Message;
            controls.Send.Enabled = false;
        }
    }

    private async Task ConfigureProviderAsync(CommunicationChannel channel)
    {
        var controls = channelControls[channel];
        if (testService is null || !controls.Connect.Enabled || !ProviderChoiceIsConfirmed(channel)) return;
        ClearConnectFeedback(controls);
        var isEmail = channel == CommunicationChannel.Email;
        var required = isEmail
            ? new[] { (controls.CredentialOne, "OAuth client ID"), (controls.CredentialTwo, "OAuth client secret"), (controls.SenderInput, "Sender email") }
            : new[] { (controls.CredentialOne, "Texto API key"), (controls.SenderInput, "registered sender or number") };
        foreach (var (input, name) in required)
        {
            if (!string.IsNullOrWhiteSpace(input.Text)) continue;
            controls.MissingConnectField = input;
            controls.ConnectFeedback.Text = $"Enter the {name} to continue.";
            input.Focus();
            return;
        }
        if (!BeginChannelAction(channel, controls)) return;
        using var cancellation = isEmail ? new CancellationTokenSource() : null;
        controls.ConnectCancellation = cancellation;
        controls.CancelConnect.Enabled = controls.CancelConnect.Visible = isEmail;
        controls.SenderFields.Enabled = controls.SetupFields.Enabled = false;
        var sender = controls.SenderInput.Text;
        var senderName = controls.SenderName.Text;
        if (isEmail)
            controls.ConnectFeedback.Text = "Waiting for Google in your browser. Finish signing in there or select Cancel.";
        try
        {
            CommunicationTestConnectionStatus result;
            if (cancellation is not null)
            {
                result = await testService.ConfigureGoogleWorkspaceAsync(new(
                    controls.CredentialOne.Text, controls.CredentialTwo.Text,
                    sender, senderName), cancellation.Token);
            }
            else
            {
                result = await testService.ConfigureTextoAsync(new(controls.CredentialOne.Text, sender));
            }
            controls.CredentialOne.Clear();
            controls.CredentialTwo.Clear();
            controls.SavedSender = sender.Trim();
            controls.SavedSenderName = senderName.Trim();
            controls.ConnectFeedback.Text = $"{result.StatusText} No message was sent.";
        }
        catch (OperationCanceledException) when (cancellation?.IsCancellationRequested == true)
        {
            controls.ConnectFeedback.Text = "Google sign-in cancelled. Select Connect or Reconnect to try again.";
        }
        catch (Exception ex)
        {
            controls.ConnectFeedback.Text = ex.Message;
        }
        finally
        {
            controls.ConnectCancellation = null;
            controls.CancelConnect.Visible = false;
            controls.SenderFields.Enabled = controls.SetupFields.Enabled = true;
            await EndChannelActionAsync(channel, controls);
        }
    }

    private static void ClearConnectFeedback(ChannelControls controls)
    {
        controls.MissingConnectField = null;
        controls.ConnectFeedback.Text = string.Empty;
    }

    private void ShowGoogleSetupHelp()
    {
        var scale = DeviceDpi / 96F;
        int Pixels(int logical) => (int)Math.Round(logical * scale);
        var workingArea = Screen.FromControl(this).WorkingArea;
        using var help = new Form
        {
            Text = "Set up Google Workspace", StartPosition = FormStartPosition.CenterParent,
            AutoScaleMode = AutoScaleMode.None, Font = Font,
            Size = new Size(Math.Min(Pixels(667), workingArea.Width), Math.Min(Pixels(470), workingArea.Height)),
            MaximumSize = workingArea.Size
        };
        var scroller = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1, Padding = new Padding(Pixels(18)), Margin = Padding.Empty
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        var instructions = new Label
        {
            AutoSize = true, Margin = new Padding(0, 0, 0, Pixels(10)),
            Text = "You may need your Google Workspace administrator for this one-time setup.\n\n" +
                   "1. Your Workspace administrator or installer chooses or creates a customer-owned project in Google Cloud Console. In APIs & Services, find Gmail API and enable it.\n\n" +
                   "2. In Google Auth Platform, set up the app name, support contact and audience. Choose Internal when the sending mailbox is in your own Google Workspace organisation.\n\n" +
                   "3. In Google Auth Platform → Clients, create a Desktop app client in that project. Copy the client ID and client secret from the client details or downloaded credentials file into the matching BinTracker fields.\n\n" +
                   "4. Enter the primary mailbox address, for example accounts@example.com, as Sender email. Connect opens Google sign-in. Choose that same mailbox."
        };
        body.Controls.Add(instructions);
        foreach (var (label, url) in new[]
        {
            ("Google guide: Create OAuth credentials", "https://developers.google.com/workspace/guides/create-credentials"),
            ("Google guide: Set up OAuth consent", "https://developers.google.com/workspace/guides/configure-oauth-consent")
        })
        {
            var link = new LinkLabel { Text = label, AutoSize = true };
            link.LinkClicked += (_, _) =>
            {
                try { using var browser = Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    MessageBox.Show(help, ex.Message, "Open Google guide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            body.Controls.Add(link);
        }
        var close = ActionButton("Close", () => help.Close());
        close.MinimumSize = new Size(Pixels(130), Pixels(40));
        help.CancelButton = close;
        body.Controls.Add(close);
        scroller.SizeChanged += (_, _) => instructions.MaximumSize = new Size(
            Math.Max(1, scroller.ClientSize.Width - body.Padding.Horizontal - Pixels(20)), 0);
        scroller.Controls.Add(body);
        help.Controls.Add(scroller);
        help.ShowDialog(this);
    }

    private async Task DisconnectProviderAsync(CommunicationChannel channel)
    {
        var controls = channelControls[channel];
        if (testService is null || !IsAdministrator || !controls.Disconnect.Enabled ||
            !ProviderChoiceIsConfirmed(channel)) return;
        if (MessageBox.Show(this,
                $"Remove the saved {channel} credentials from Windows Credential Manager?\n\n" +
                "This does not change the selected provider and does not send a message.",
                "Disconnect provider", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        if (!BeginChannelAction(channel, controls)) return;
        try
        {
            await testService.DisconnectAsync(channel);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Communications provider", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            await EndChannelActionAsync(channel, controls);
        }
    }

    private async Task SendTestAsync(CommunicationChannel channel)
    {
        var controls = channelControls[channel];
        if (testService is null || !controls.Send.Enabled || !BeginChannelAction(channel, controls)) return;
        try
        {
            var confirmation = await testService.PrepareAsync(channel, controls.Destination.Text);
            var prompt = $"Send one fixed BinTracker TEST message?\n\nChannel: {confirmation.Channel}\n" +
                         $"Sender: {confirmation.Sender}\nDestination: {confirmation.Destination}\n\n" +
                         "Contains no customer data. Provider acceptance does not confirm delivery.";
            if (MessageBox.Show(this, prompt, "Confirm test send", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            var result = await testService.SendAsync(confirmation);
            MessageBox.Show(this,
                $"Test result: {result.Outcome}\n\n{result.Diagnostic ?? "No provider diagnostic."}\n\n" +
                "Check the destination yourself; Accepted does not mean Delivered.",
                "Communications test", MessageBoxButtons.OK,
                result.Outcome == CommunicationTestOutcome.Accepted ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Communications test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            await EndChannelActionAsync(channel, controls);
        }
    }

    // Keep the confirmed provider fixed while its explicit action is in flight.
    private bool BeginChannelAction(CommunicationChannel channel, ChannelControls controls)
    {
        if (!IsAdministrator || savingSettings || controls.ActionInProgress ||
            !ProviderChoiceIsConfirmed(channel)) return false;
        controls.ActionInProgress = true;
        controls.LoadVersion++;
        controls.Provider.Enabled = controls.Connect.Enabled = controls.Send.Enabled = controls.Disconnect.Enabled = false;
        controls.Acknowledge.Enabled = false;
        return true;
    }

    private async Task EndChannelActionAsync(CommunicationChannel channel, ChannelControls controls)
    {
        controls.ActionInProgress = false;
        controls.Provider.Enabled = IsAdministrator;
        await LoadChannelAsync(channel);
    }

    private async Task AcknowledgeUnknownAsync(CommunicationChannel channel)
    {
        if (testService is null || !IsAdministrator) return;
        var controls = channelControls[channel];
        if (!controls.Acknowledge.Enabled || controls.Acknowledge.Tag is not Guid operationId) return;
        if (MessageBox.Show(this,
                "Acknowledge that this interrupted test has an unknown outcome?\n\n" +
                "This keeps all attempt and audit evidence. It does not send, retry, cancel or imply delivery.",
                "Acknowledge unknown outcome", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
        if (!BeginChannelAction(channel, controls)) return;
        try
        {
            await testService.AcknowledgeUnknownAsync(channel, operationId);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Communications test", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            await EndChannelActionAsync(channel, controls);
        }
    }

    private async Task LoadPermissionsAsync()
    {
        if (!IsAdministrator || permissionModels.Any(PermissionChanged)) return;
        var loadVersion = ++permissionLoadVersion;
        try
        {
            var permissions = await settingsService.GetPermissionsAsync();
            // Keep the edit and its original revision together if the user edited during the read.
            if (loadVersion != permissionLoadVersion || permissionModels.Any(PermissionChanged)) return;
            permissionRows.Controls.Clear();
            permissionModels.Clear();
            foreach (var permission in permissions.Where(x => x.Role == UserRole.Operator))
            {
                var row = new TableLayoutPanel
                {
                    Width = 650,
                    Height = 54,
                    ColumnCount = 3,
                    Margin = new Padding(0, 0, 0, 4),
                    BackColor = Color.FromArgb(247, 249, 252)
                };
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
                var manual = new CheckBox { Text = "Prepare manual and one-off reminders", Checked = permission.CanPrepareManual, AutoSize = true, Anchor = AnchorStyles.Left };
                var scheduled = new CheckBox { Text = "Approve scheduled runs", Checked = permission.CanApproveScheduled, AutoSize = true, Anchor = AnchorStyles.Left };
                row.Controls.Add(new Label { Text = permission.Username, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(10, 0, 6, 0) }, 0, 0);
                row.Controls.Add(manual, 1, 0);
                row.Controls.Add(scheduled, 2, 0);
                permissionRows.Controls.Add(row);
                permissionModels.Add(new(permission, manual, scheduled));
            }
            if (permissionModels.Count == 0)
                permissionRows.Controls.Add(new Label { Text = "No Operator accounts are currently available.", AutoSize = true, ForeColor = Muted });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Communications permissions", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task SavePermissionsAsync()
    {
        foreach (var row in permissionModels.Where(PermissionChanged).ToArray())
        {
            try
            {
                var saved = await settingsService.SavePermissionAsync(new(
                    Guid.NewGuid(), row.Model.UserId, row.Model.Revision,
                    row.Manual.Checked, row.Scheduled.Checked));
                // A pre-save read must not replace the newly saved revision.
                permissionLoadVersion++;
                var index = permissionModels.IndexOf(row);
                if (index >= 0) permissionModels[index] = row with { Model = saved };
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, $"Save permissions — {row.Model.Username}",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadPermissionsAsync();
                return;
            }
        }
        await LoadPermissionsAsync();
        MessageBox.Show(this, "Communications permissions saved.", "Permissions",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    internal Task<bool> ConfirmCanLeaveAsync()
    {
        if (savingSettings || savingPermissions || channelControls.Values.Any(x => x.ActionInProgress) ||
            pages.Values.Any(x => x is BusinessInformationView { SaveInProgress: true } or UsersView { ChangeInProgress: true } or
                DeveloperDatabaseToolsView { StagingRestart: true }))
            return Task.FromResult(false);
        var changes = GetUnsavedChanges();
        if (changes.Count == 0) return Task.FromResult(true);
        var answer = MessageBox.Show(this,
            $"Settings has unsaved changes.\n\n{string.Join("\n", changes)}\n\nLeave Settings and discard those changes?",
            "Unsaved Settings",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);
        return Task.FromResult(answer == DialogResult.Yes);
    }

    internal IReadOnlyList<string> GetUnsavedChanges()
    {
        if (!IsAdministrator) return [];
        var changes = new List<string>();
        if (pages.GetValueOrDefault("Business Information") is BusinessInformationView business)
            changes.AddRange(business.GetUnsavedFields().Select(field => $"Business Information — {field}"));
        if (persisted is { } saved)
        {
            Add(Selected<CommunicationDefaultChannels>(defaults) != saved.DefaultChannels, "General", "Default for new customers");
            Add(Selected<CommunicationMode>(mode) != saved.Mode, "General", "Reminder mode");
            Add(Selected<CommunicationEmailProviderKind>(emailProvider) != saved.EmailProvider, "Email", "Provider");
            Add(Selected<CommunicationSmsProviderKind>(smsProvider) != saved.SmsProvider, "SMS", "Provider");
            Add(Selected<DayOfWeek>(day) != saved.ScheduleDay, "Schedule", "Schedule day");
            Add(TimeOnly.FromDateTime(time.Value) != saved.ScheduleLocalTime, "Schedule", "Run time");
            Add(!string.Equals(timeZone.Text.Trim(), saved.TimeZoneId, StringComparison.Ordinal), "Schedule", "Business time zone");
        }
        foreach (var (channel, controls) in channelControls)
        {
            var isEmail = channel == CommunicationChannel.Email;
            var page = isEmail ? "Email" : "SMS";
            Add(!string.IsNullOrWhiteSpace(controls.CredentialOne.Text), page, isEmail ? "OAuth client ID" : "Texto API key");
            Add(!string.IsNullOrWhiteSpace(controls.CredentialTwo.Text), page, "OAuth client secret");
            Add(!string.Equals(controls.SenderInput.Text.Trim(), controls.SavedSender, StringComparison.Ordinal),
                page, isEmail ? "Sender email" : "Registered sender / number");
            Add(!string.Equals(controls.SenderName.Text.Trim(), controls.SavedSenderName, StringComparison.Ordinal),
                page, "Sender display name");
        }
        Add(permissionModels.Any(row => row.Model.CanPrepareManual != row.Manual.Checked), "Permissions", "Prepare manual and one-off reminders");
        Add(permissionModels.Any(row => row.Model.CanApproveScheduled != row.Scheduled.Checked), "Permissions", "Approve scheduled runs");
        return changes;

        void Add(bool changed, string page, string field)
        {
            if (changed) changes.Add($"{page} — {field}");
        }
    }

    private static bool PermissionChanged(PermissionRow row) =>
        row.Model.CanPrepareManual != row.Manual.Checked ||
        row.Model.CanApproveScheduled != row.Scheduled.Checked;

    private bool IsAdministrator => session.Role == UserRole.Administrator;

    private static TableLayoutPanel Page(string title, string description)
    {
        var body = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 0,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        AddFullRow(body, CreatePageHeading(title));
        AddFullRow(body, new Label
        {
            Text = description,
            AutoSize = true,
            ForeColor = Muted,
            MaximumSize = new Size(780, 0),
            Margin = new Padding(0, 0, 0, 18)
        });
        return body;
    }

    internal static Label CreatePageHeading(string title) => new()
    {
        Text = title,
        AutoSize = true,
        Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold),
        ForeColor = Ink,
        Margin = new Padding(0, 0, 0, 6)
    };

    private static Control WrapPage(Control body)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White,
            Padding = new Padding(28, 22, 28, 28),
            Margin = Padding.Empty
        };
        panel.Controls.Add(body);
        return panel;
    }

    private static void AddSection(TableLayoutPanel body, string text)
    {
        var heading = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Margin = new Padding(0, 8, 0, 3) };
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        heading.Controls.Add(new Label
        {
            Text = text, AutoSize = true, Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            ForeColor = Ink, Margin = new Padding(0, 0, 10, 0)
        }, 0, 0);
        heading.Controls.Add(new Panel { Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = 1, BackColor = Divider }, 1, 0);
        AddFullRow(body, heading);
    }

    private static void AddReadOnly(TableLayoutPanel body, string label, string value) => AddField(body, label, ValueLabel(value));

    private static Label ValueLabel(string value) => new()
    {
        Text = value,
        AutoSize = true,
        ForeColor = Ink,
        MaximumSize = new Size(680, 0)
    };

    private static void AddField(TableLayoutPanel body, string label, Control control, bool compact = false)
    {
        var row = body.RowCount++;
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        body.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            ForeColor = Muted,
            Margin = compact ? new Padding(0, 5, 8, 3) : new Padding(0, 10, 22, 10)
        }, 0, row);
        control.Margin = compact ? new Padding(0, 2, 0, 2) : new Padding(0, 6, 0, 6);
        body.Controls.Add(control, 1, row);
    }

    private static void AddFullRow(TableLayoutPanel body, Control control)
    {
        var row = body.RowCount++;
        body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        if (control.Margin == Padding.Empty) control.Margin = new Padding(0, 6, 0, 6);
        body.Controls.Add(control, 0, row);
        body.SetColumnSpan(control, 2);
    }

    private static Label HeaderLabel(string text) => new()
    {
        Text = text,
        AutoSize = false,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
        ForeColor = Ink,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(8, 0, 8, 0)
    };

    private static FlowLayoutPanel ButtonRow(params Control[] controls)
    {
        var row = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Margin = Padding.Empty };
        foreach (var control in controls)
        {
            control.Margin = new Padding(0, 0, 10, 6);
            row.Controls.Add(control);
        }
        return row;
    }

    private static Button ActionButton(string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(130, 40) };
        button.Click += (_, _) => action();
        return button;
    }

    private static Button ActionButton(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(130, 40) };
        button.Click += async (_, _) => await action();
        return button;
    }

    private static ComboBox DropDown() => new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 320 };

    private static void SetChoices<T>(ComboBox combo, Choice<T>[] values) where T : struct, Enum
    {
        // A page's first parent changes its BindingContext. Unbound choices keep the restored selection.
        combo.DisplayMember = nameof(Choice<T>.Label);
        combo.Items.AddRange(values);
    }

    private static void Select<T>(ComboBox combo, T value) where T : struct, Enum
    {
        var choice = combo.Items.Cast<Choice<T>>().Single(
            x => EqualityComparer<T>.Default.Equals(x.Value, value));
        combo.Tag = choice;
        combo.SelectedItem = choice;
    }

    private static T Selected<T>(ComboBox combo) where T : struct, Enum =>
        (combo.SelectedItem as Choice<T> ?? (Choice<T>)combo.Tag!).Value;

    private sealed record Choice<T>(T Value, string Label) where T : struct, Enum;

    private sealed record ChannelControls(
        ComboBox Provider,
        Label Sender,
        Label ConnectionState,
        Label ConnectionDetail,
        Label Last,
        TextBox Destination,
        Button Send,
        Button Acknowledge,
        TextBox CredentialOne,
        TextBox CredentialTwo,
        TextBox SenderInput,
        TextBox SenderName,
        Control SenderFields,
        Control SetupFields,
        Label Pending,
        Button Save,
        Label SaveError,
        Button Connect,
        Button Disconnect,
        Button CancelConnect,
        Label ConnectFeedback)
    {
        internal int LoadVersion { get; set; }
        internal bool ActionInProgress { get; set; }
        internal CommunicationTestConnectionStatus? Connection { get; set; }
        internal CancellationTokenSource? ConnectCancellation { get; set; }
        internal TextBox? MissingConnectField { get; set; }
        internal string SavedSender { get; set; } = string.Empty;
        internal string SavedSenderName { get; set; } = string.Empty;
    }

    private sealed record PermissionRow(CommunicationPermissionModel Model, CheckBox Manual, CheckBox Scheduled);
}
