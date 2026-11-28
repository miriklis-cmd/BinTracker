using BinTracker.Core;
using BinTracker.Services;

namespace BinTracker.WinForms;

internal sealed class CommunicationSettingsForm : BinTrackerForm
{
    private readonly ICommunicationSettingsService service;
    private readonly ComboBox defaults = DropDown();
    private readonly ComboBox mode = DropDown();
    private readonly ComboBox emailProvider = DropDown();
    private readonly ComboBox smsProvider = DropDown();
    private readonly ComboBox day = DropDown();
    private readonly DateTimePicker time = new() { Format = DateTimePickerFormat.Time, ShowUpDown = true, Width = 130 };
    private readonly TextBox timeZone = new() { Width = 260 };
    private readonly DataGridView permissions = new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        AutoGenerateColumns = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        RowHeadersVisible = false, BackgroundColor = Color.White
    };
    private long revision;

    public CommunicationSettingsForm(ICommunicationSettingsService service)
    {
        this.service = service;
        Text = "Communications Settings — Planning / Review Only";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        MinimumSize = new Size(760, 620);
        Size = new Size(920, 720);
        Build();
        Shown += async (_, _) => await LoadAsync();
    }

    private void Build()
    {
        defaults.DataSource = Enum.GetValues<CommunicationDefaultChannels>();
        mode.DataSource = Enum.GetValues<CommunicationMode>();
        emailProvider.DataSource = Enum.GetValues<CommunicationEmailProviderKind>();
        smsProvider.DataSource = Enum.GetValues<CommunicationSmsProviderKind>();
        day.DataSource = Enum.GetValues<DayOfWeek>();
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var general = SettingsPage("General", ("New customer default", defaults), ("Mode", mode));
        var email = SettingsPage("Email", ("Email provider", emailProvider));
        email.Controls.Add(NoSendNotice());
        var sms = SettingsPage("SMS", ("SMS provider", smsProvider));
        sms.Controls.Add(NoSendNotice());
        var schedule = SettingsPage("Schedule", ("Schedule day", day),
            ("Schedule time", time), ("Business time zone", timeZone));

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, Padding = new Padding(10) };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var save = new Button { Text = "Save Settings", AutoSize = true, MinimumSize = new Size(150, 42) };
        save.Click += async (_, _) => await SaveAsync();

        permissions.Columns.Add("UserId", "User ID");
        permissions.Columns.Add("Username", "Operator");
        permissions.Columns.Add("Manual", "Manual / One-off");
        permissions.Columns.Add("Scheduled", "Scheduled Approval");
        permissions.Columns.Add("Revision", "Revision");
        permissions.Columns[0].Visible = false;
        permissions.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        var permissionPage = new TabPage("Permissions") { Padding = new Padding(10) };
        var permissionRoot = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        permissionRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        permissionRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        permissionRoot.Controls.Add(permissions, 0, 0);
        var toggle = new Button { Text = "Edit Selected Operator", AutoSize = true, MinimumSize = new Size(190, 42) };
        toggle.Click += async (_, _) => await EditPermissionAsync();
        permissionRoot.Controls.Add(toggle, 0, 1);
        permissionPage.Controls.Add(permissionRoot);
        tabs.TabPages.Add(general);
        tabs.TabPages.Add(email);
        tabs.TabPages.Add(sms);
        tabs.TabPages.Add(schedule);
        tabs.TabPages.Add(permissionPage);
        root.Controls.Add(tabs, 0, 0);
        root.Controls.Add(save, 0, 1);
        Controls.Add(root);
    }

    private async Task LoadAsync()
    {
        try
        {
            var value = await service.GetAsync();
            revision = value.Revision;
            defaults.SelectedItem = value.DefaultChannels; mode.SelectedItem = value.Mode;
            emailProvider.SelectedItem = value.EmailProvider; smsProvider.SelectedItem = value.SmsProvider;
            day.SelectedItem = value.ScheduleDay;
            time.Value = DateTime.Today.Add(value.ScheduleLocalTime.ToTimeSpan());
            timeZone.Text = value.TimeZoneId;
            permissions.Rows.Clear();
            foreach (var permission in (await service.GetPermissionsAsync()).Where(x => x.Role == UserRole.Operator))
                permissions.Rows.Add(permission.UserId, permission.Username, permission.CanPrepareManual,
                    permission.CanApproveScheduled, permission.Revision);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Communications Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async Task SaveAsync()
    {
        await service.SaveAsync(new(Guid.NewGuid(), revision,
            (CommunicationDefaultChannels)defaults.SelectedItem!, (CommunicationMode)mode.SelectedItem!,
            (DayOfWeek)day.SelectedItem!, TimeOnly.FromDateTime(time.Value), timeZone.Text,
            (CommunicationEmailProviderKind)emailProvider.SelectedItem!,
            (CommunicationSmsProviderKind)smsProvider.SelectedItem!));
        await LoadAsync();
    }

    private async Task EditPermissionAsync()
    {
        if (permissions.SelectedRows.Count == 0) return;
        var row = permissions.SelectedRows[0];
        var manual = Convert.ToBoolean(row.Cells[2].Value);
        var scheduled = Convert.ToBoolean(row.Cells[3].Value);
        using var editor = new PermissionEditorForm(Convert.ToString(row.Cells[1].Value) ?? "Operator", manual, scheduled);
        if (editor.ShowDialog(this) != DialogResult.OK) return;
        await service.SavePermissionAsync(new(Guid.NewGuid(), Convert.ToInt32(row.Cells[0].Value),
            Convert.ToInt64(row.Cells[4].Value), editor.CanPrepareManual, editor.CanApproveScheduled));
        await LoadAsync();
    }

    private static TabPage SettingsPage(string title, params (string Label, Control Control)[] rows)
    {
        var page = new TabPage(title) { Padding = new Padding(18) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        foreach (var row in rows) Add(layout, row.Label, row.Control);
        page.Controls.Add(layout);
        return page;
    }

    private static Label NoSendNotice() => new()
    {
        Text = "Provider sign-in and sending are unavailable in this planning/review slice.",
        AutoSize = true, ForeColor = Color.Firebrick, Dock = DockStyle.Bottom, Padding = new Padding(0, 12, 0, 0)
    };

    private static ComboBox DropDown() => new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 260 };
    private static void Add(TableLayoutPanel layout, string label, Control control)
    {
        var row = layout.RowCount++;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 10, 14, 10) }, 0, row);
        control.Margin = new Padding(0, 6, 0, 6);
        layout.Controls.Add(control, 1, row);
    }
}

internal sealed class PermissionEditorForm : BinTrackerForm
{
    private readonly CheckBox manual = new() { Text = "Allow manual runs and one-off previews", AutoSize = true };
    private readonly CheckBox scheduled = new() { Text = "Allow scheduled-run approval", AutoSize = true };
    internal bool CanPrepareManual => manual.Checked;
    internal bool CanApproveScheduled => scheduled.Checked;

    internal PermissionEditorForm(string username, bool canPrepareManual, bool canApproveScheduled)
    {
        Text = $"Communications Permissions — {username}";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(470, 190);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        manual.Checked = canPrepareManual;
        scheduled.Checked = canApproveScheduled;
        var save = new Button { Text = "Save", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        var buttons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
        buttons.Controls.Add(save); buttons.Controls.Add(cancel);
        var layout = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
            WrapContents = false, Padding = new Padding(18), AutoScroll = true
        };
        layout.Controls.Add(manual); layout.Controls.Add(scheduled); layout.Controls.Add(buttons);
        Controls.Add(layout);
        AcceptButton = save; CancelButton = cancel;
    }
}
