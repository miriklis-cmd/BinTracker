using BinTracker.Core;
using BinTracker.Services;

namespace BinTracker.WinForms;

public sealed class CustomersView : UserControl
{
    private readonly ICustomerService service;
    private readonly UserSession session;
    private readonly ICustomerStatementReportService statementReports;
    private readonly IBusinessClock clock;
    private readonly ICommunicationSettingsService? communicationSettings;
    private readonly ICommunicationService? communications;
    private readonly Action<int>? openCommunicationHistory;
    private readonly Func<IWin32Window?, string, string, UnsavedChangesChoice> askUnsavedChanges;
    private readonly Action<IWin32Window?, string, string> showCustomerWarning;
    private readonly IOneOffReminderInteraction oneOffInteraction;
    private readonly TextBox search = new();
    private readonly CheckBox includeInactive = new();
    private readonly DataGridView customerGrid = Grid();
    private readonly TextBox code = Field();
    private readonly TextBox name = Field();
    private readonly ComboBox customerType = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 4, 14, 4)
    };
    private readonly TextBox contact = Field();
    private readonly TextBox phone = Field();
    private readonly TextBox mobile = Field();
    private readonly TextBox email = Field();
    private readonly TextBox address = Field(multiline:true);
    private readonly TextBox notes = Field(multiline:true);
    private readonly CheckBox emailReminders = new() { Text="Email reminders", AutoSize=true };
    private readonly CheckBox smsReminders = new() { Text="SMS reminders", AutoSize=true };
    private readonly CheckBox optOut = new() { Text="Do not send automatic reminders", AutoSize=true };
    private readonly Label status = new() { AutoSize=true, ForeColor=Color.DimGray };
    private readonly Button save = new() { Text="Save Customer", AutoSize=true, MinimumSize=new Size(145, 42) };
    private readonly Button deactivate = new() { Text="Deactivate", AutoSize=true, MinimumSize=new Size(120, 42) };
    private readonly Button addNew = new() { Text="+ New Customer", AutoSize=true, MinimumSize=new Size(145, 42) };
    private readonly Button statement = new() { Text="Customer Statement", AutoSize=true, MinimumSize=new Size(155, 42) };
    private readonly Button more = new() { Text="More", AutoSize=true, MinimumSize=new Size(100, 42) };
    private readonly DataGridView balances = Grid();
    private readonly DataGridView movements = Grid();
    private int selectedId;
    private long selectedRevision;
    private bool suppressSelectionChanged;
    private bool suppressFilterChanged;
    private string lastAppliedSearchText = string.Empty;
    private bool lastAppliedIncludeInactive;
    private CustomerEditorSnapshot? savedSnapshot;

    public CustomersView(ICustomerService service, UserSession session, ICustomerStatementReportService statementReports,
        IBusinessClock clock, ICommunicationSettingsService? communicationSettings = null,
        ICommunicationService? communications = null, Action<int>? openCommunicationHistory = null,
        int? initialCustomerId = null)
        : this(service, session, statementReports, clock, communicationSettings, communications,
            openCommunicationHistory, UnsavedChangesDialog.Ask,
            (owner, message, title) => MessageBox.Show(owner, message, title,
                MessageBoxButtons.OK, MessageBoxIcon.Warning),
            new WinFormsOneOffReminderInteraction(), initialCustomerId)
    {
    }

    internal CustomersView(ICustomerService service, UserSession session, ICustomerStatementReportService statementReports,
        IBusinessClock clock, ICommunicationSettingsService? communicationSettings,
        ICommunicationService? communications, Action<int>? openCommunicationHistory,
        Func<IWin32Window?, string, string, UnsavedChangesChoice> askUnsavedChanges,
        Action<IWin32Window?, string, string> showCustomerWarning,
        IOneOffReminderInteraction oneOffInteraction, int? initialCustomerId = null)
    {
        this.service=service; this.session=session; this.statementReports=statementReports; this.clock=clock;
        this.communicationSettings = communicationSettings;
        this.communications = communications;
        this.openCommunicationHistory = openCommunicationHistory;
        this.askUnsavedChanges = askUnsavedChanges;
        this.showCustomerWarning = showCustomerWarning;
        this.oneOffInteraction = oneOffInteraction;
        Dock=DockStyle.Fill; AutoScaleMode=AutoScaleMode.Dpi; BackColor=Color.FromArgb(245,247,250);
        customerType.Items.Add(new CustomerTypeOption(CustomerType.Account, "Account"));
        customerType.Items.Add(new CustomerTypeOption(CustomerType.CashCod, "Cash / COD"));
        customerType.SelectedIndex = 0;
        includeInactive.Checked = initialCustomerId.HasValue;
        Build();
        code.Leave += (_, _) => code.Text = code.Text.Trim().ToUpperInvariant();
        _ = ReloadAsync(initialCustomerId, requireSelection: initialCustomerId.HasValue);
    }

    private void Build()
    {
        var split = new TableLayoutPanel { Dock=DockStyle.Fill, ColumnCount=2, RowCount=1, Padding=new Padding(0), Margin=new Padding(0) };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));

        var left = new TableLayoutPanel { Dock=DockStyle.Fill, RowCount=3, ColumnCount=1, Padding=new Padding(0,0,14,0) };
        left.RowStyles.Add(new RowStyle(SizeType.AutoSize)); left.RowStyles.Add(new RowStyle(SizeType.AutoSize)); left.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        var tools = new TableLayoutPanel { Dock=DockStyle.Top, AutoSize=true, ColumnCount=2, Padding=new Padding(0,0,0,8) };
        tools.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100)); tools.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        search.PlaceholderText="Search code, customer, contact, phone or email..."; search.Dock=DockStyle.Fill; search.Margin=new Padding(0,0,8,0);
        search.TextChanged += async (_,_) =>
        {
            if(!suppressFilterChanged)
                await SearchChangedAsync();
        };
        includeInactive.Text="Inactive";
        includeInactive.AutoSize=true;
        includeInactive.CheckedChanged += async (_,_) =>
        {
            if(!suppressFilterChanged)
                await IncludeInactiveChangedAsync();
        };
        tools.Controls.Add(search,0,0); tools.Controls.Add(includeInactive,1,0);
        customerGrid.Columns.Add(new DataGridViewTextBoxColumn { Name="Id", Visible=false });
        customerGrid.Columns.Add(new DataGridViewTextBoxColumn { Name="Code", HeaderText="Code", Width=110 });
        customerGrid.Columns.Add(new DataGridViewTextBoxColumn { Name="Customer", HeaderText="Customer", AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill });
        customerGrid.Columns.Add(new DataGridViewTextBoxColumn { Name="Type", HeaderText="Type", Width=105 });
        customerGrid.Columns.Add(new DataGridViewTextBoxColumn { Name="Position", HeaderText="Net Position", Width=120 });
        customerGrid.Columns.Add(new DataGridViewTextBoxColumn { Name="Status", HeaderText="Status", Width=85 });
        addNew.Click += async (_,_) =>
        {
            if(await ConfirmCanLeaveAsync())
                await NewCustomerAsync();
        };
        customerGrid.SelectionChanged += async (_,_) =>
        {
            if (!suppressSelectionChanged)
                await SelectionChangedAsync();
        };
        left.Controls.Add(tools,0,0); left.Controls.Add(addNew,0,1); left.Controls.Add(customerGrid,0,2);

        var right = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            AutoScroll = false,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        // Customer details take only the height they need.
        // Current position is deliberately compact.
        // Movement history receives every remaining pixel so it cannot be
        // pushed below the visible client area on smaller displays.
        // The details area should consume only the height required by its controls.
        // The remaining height is then shared between the two operational grids.
        // The customer editor needs enough fixed height for the action row
        // (Save Customer / Deactivate / Customer Statement). At 360 px that
        // final row was clipped on the laptop DPI setting.
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 405F));

        // Keep Current Position useful, but give most of the remaining space
        // to Recent Movement History.
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
        right.Controls.Add(BuildDetails(),0,0);
        right.Controls.Add(BuildBalances(),0,1);
        right.Controls.Add(BuildMovements(),0,2);

        split.Controls.Add(left,0,0); split.Controls.Add(right,1,0); Controls.Add(split);
        SetEditEnabled(session.Role != UserRole.Viewer);
        statement.Enabled = false;
    }


    private Control BuildDetails()
    {
        // The details table is the section itself. There is deliberately no
        // fixed-height wrapper panel here: the table grows only as tall as its
        // controls require, so the operational grids start immediately below
        // the customer action row.
        var form = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = false,
            ColumnCount = 4,
            RowCount = 8,
            BackColor = Color.White,
            Padding = new Padding(18, 12, 18, 4),
            Margin = Padding.Empty
        };

        form.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        for (var row = 0; row < 8; row++)
            form.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        AddRow(form, 0, "Customer code", code, "Customer name", name);

        form.Controls.Add(LabelFor("Customer type"), 0, 1);
        form.Controls.Add(customerType, 1, 1);

        AddRow(form, 2, "Contact", contact, "Phone", phone);
        AddRow(form, 3, "Mobile", mobile, "Email", email);

        form.Controls.Add(LabelFor("Address"), 0, 4);
        form.Controls.Add(address, 1, 4);
        form.SetColumnSpan(address, 3);

        form.Controls.Add(LabelFor("Notes"), 0, 5);
        form.Controls.Add(notes, 1, 5);
        form.SetColumnSpan(notes, 3);

        var prefs = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        prefs.Controls.Add(emailReminders);
        prefs.Controls.Add(smsReminders);
        prefs.Controls.Add(optOut);

        form.Controls.Add(LabelFor("Reminders"), 0, 6);
        form.Controls.Add(prefs, 1, 6);
        form.SetColumnSpan(prefs, 3);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Margin = new Padding(0, 2, 0, 0),
            Padding = Padding.Empty
        };

        save.Click += async (_, _) => await SaveAsync();
        deactivate.Click += async (_, _) => await ToggleActiveAsync();
        statement.Click += async (_, _) => await GenerateStatementAsync();
        var moreMenu = new ContextMenuStrip();
        moreMenu.Items.Add("Deactivate / Reactivate", null, async (_, _) => await ToggleActiveAsync());
        moreMenu.Items.Add("One-off Reminder Preview", null, async (_, _) => await OneOffAsync());
        moreMenu.Items.Add("Communication History", null, (_, _) =>
        {
            if (selectedId != 0) openCommunicationHistory?.Invoke(selectedId);
        });
        more.Click += (_, _) => moreMenu.Show(more, new Point(0, more.Height));

        actions.Controls.Add(save);
        actions.Controls.Add(statement);
        actions.Controls.Add(more);
        actions.Controls.Add(status);

        form.Controls.Add(actions, 0, 7);
        form.SetColumnSpan(actions, 4);

        return form;
    }

    private Control BuildBalances()
    {
        var box = Section("Current position by type", balances);
        box.Dock = DockStyle.Fill;
        balances.Columns.Add("Type","Container Type"); balances.Columns.Add("Balance","Balance"); balances.Columns.Add("Position","Position");
        balances.Columns[0].AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill; balances.Columns[1].Width=100; balances.Columns[2].Width=140;
        return box;
    }

    private Control BuildMovements()
    {
        var box = Section("Recent movement history", movements);
        box.Dock = DockStyle.Fill;

        movements.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Date",
            HeaderText = "Date",
            Width = 125
        });

        movements.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Direction",
            HeaderText = "Direction",
            Width = 145
        });

        movements.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Type",
            HeaderText = "Container Type",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            MinimumWidth = 115
        });

        movements.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Quantity",
            HeaderText = "Qty",
            Width = 58
        });

        movements.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Reference",
            HeaderText = "Reference",
            Width = 105
        });

        movements.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "User",
            HeaderText = "Entered By",
            Width = 125
        });

        return box;
    }

    private async Task ReloadAsync(int? selectId=null, bool requireSelection = false)
    {
        var rows = await service.SearchAsync(
            search.Text,
            includeInactive.Checked);

        lastAppliedSearchText = search.Text;
        lastAppliedIncludeInactive = includeInactive.Checked;

        suppressSelectionChanged = true;
        customerGrid.SuspendLayout();

        try
        {
            customerGrid.Rows.Clear();

            foreach (var r in rows)
            {
                customerGrid.Rows.Add(
                    r.Id,
                    r.CustomerCode,
                    r.Name,
                    CustomerTypeText(r.CustomerType),
                    r.NetBalance == 0
                        ? "Even"
                        : r.NetBalance > 0
                            ? $"{r.NetBalance} OUT"
                            : $"{Math.Abs(r.NetBalance)} CREDIT",
                    r.IsActive ? "Active" : "Inactive");
            }

            customerGrid.ClearSelection();

            if (requireSelection && rows.Count(row => row.Id == selectId) != 1)
            {
                ClearCustomerDetails();
                showCustomerWarning(this, "The selected customer is no longer available.", "Open customer");
                return;
            }

            if (rows.Count == 0)
            {
                ClearCustomerDetails();
                return;
            }

            // Preserve the requested/previous customer only if it is actually
            // present in the current filtered result. Otherwise select the
            // first visible match.
            var requestedId =
                selectId ??
                (selectedId != 0 ? selectedId : (int?)null);

            var targetId =
                requestedId.HasValue &&
                rows.Any(x => x.Id == requestedId.Value)
                    ? requestedId.Value
                    : rows[0].Id;

            SelectRow(targetId);
            selectedId = targetId;
        }
        finally
        {
            customerGrid.ResumeLayout();
            suppressSelectionChanged = false;
        }

        await SelectionChangedAsync();
    }

    private async Task SelectionChangedAsync()
    {
        if (suppressSelectionChanged)
            return;

        if (customerGrid.SelectedRows.Count == 0 ||
            customerGrid.SelectedRows[0].Cells[0].Value is null)
        {
            ClearCustomerDetails();
            return;
        }

        var targetId = Convert.ToInt32(
            customerGrid.SelectedRows[0].Cells[0].Value);

        if(targetId != selectedId && HasUnsavedChanges())
        {
            var oldId = selectedId;

            if(!await ConfirmCanLeaveAsync())
            {
                suppressSelectionChanged = true;
                try
                {
                    customerGrid.ClearSelection();
                    if(oldId != 0)
                        SelectRow(oldId);
                }
                finally
                {
                    suppressSelectionChanged = false;
                }
                return;
            }
        }

        var c = await service.GetAsync(targetId);

        // A stale async selection event must never overwrite the editor after
        // the filtered list has moved to another customer.
        if (c is null ||
            customerGrid.SelectedRows.Count == 0 ||
            Convert.ToInt32(
                customerGrid.SelectedRows[0].Cells[0].Value) != targetId)
        {
            return;
        }

        selectedId = targetId;
        selectedRevision = c.Revision;
        code.Text = c.CustomerCode ?? "";
        name.Text = c.Name;
        SelectCustomerType(c.CustomerType);
        contact.Text = c.ContactName ?? "";
        phone.Text = c.Phone ?? "";
        mobile.Text = c.MobileNumber ?? "";
        email.Text = c.Email ?? "";
        address.Text = c.Address ?? "";
        notes.Text = c.Notes ?? "";
        emailReminders.Checked = c.AllowEmailReminders;
        smsReminders.Checked = c.AllowSmsReminders;
        optOut.Checked = c.ReminderOptOut;
        deactivate.Text = c.IsActive ? "Deactivate" : "Reactivate";
        statement.Enabled = true;
        status.Text = c.IsActive ? "Active customer" : "Inactive customer";
        savedSnapshot = CaptureSnapshot();

        await LoadRelatedAsync();
    }

    private void ClearCustomerDetails()
    {
        selectedId = 0;
        selectedRevision = 0;
        code.Clear();
        name.Clear();
        customerType.SelectedIndex = 0;
        contact.Clear();
        phone.Clear();
        mobile.Clear();
        email.Clear();
        address.Clear();
        notes.Clear();
        emailReminders.Checked = false;
        smsReminders.Checked = false;
        optOut.Checked = false;
        deactivate.Text = "Deactivate";
        deactivate.Enabled = false;
        statement.Enabled = false;
        status.Text = "No customer selected";
        balances.Rows.Clear();
        movements.Rows.Clear();
        savedSnapshot = CaptureSnapshot();
    }

    private async Task LoadRelatedAsync()
    {
        balances.Rows.Clear(); foreach(var b in await service.GetBalancesAsync(selectedId)) balances.Rows.Add(b.ContainerType,b.Balance,b.Position);
        movements.Rows.Clear(); foreach(var m in await service.GetRecentMovementsAsync(selectedId)) movements.Rows.Add(m.Date.ToString("dd/MM/yyyy"),m.Direction,m.ContainerType,m.Quantity,m.Reference ?? "",m.CreatedBy ?? "");
    }

    private async Task NewCustomerAsync()
    {
        suppressSelectionChanged=true;
        try
        {
            var draftDefaults = communicationSettings is null
                ? new NewCustomerCommunicationDefaults(true, true)
                : await communicationSettings.GetNewCustomerDefaultsAsync();
            customerGrid.ClearSelection();
            selectedId=0; selectedRevision=0; code.Clear(); name.Clear(); customerType.SelectedIndex=0; contact.Clear(); phone.Clear(); mobile.Clear(); email.Clear(); address.Clear(); notes.Clear(); emailReminders.Checked=draftDefaults.AllowEmail; smsReminders.Checked=draftDefaults.AllowSms; optOut.Checked=false; deactivate.Enabled=false; status.Text="New customer"; balances.Rows.Clear(); movements.Rows.Clear(); statement.Enabled=false;
            savedSnapshot=CaptureSnapshot();
        }
        finally
        {
            suppressSelectionChanged=false;
        }
        code.Focus();
    }

    private async Task OneOffAsync()
    {
        if (selectedId == 0 || communications is null) return;
        var flow = new OneOffReminderFlow(communications, clock, oneOffInteraction);
        await flow.RunAsync(selectedId, () => ConfirmCanLeaveAsync(reconcileCurrentEditor: true), FindForm());
    }

    private async Task<bool> SaveAsync(bool reload=true)
    {
        try
        {
            var id=await service.SaveAsync(new CustomerEditModel { Id=selectedId, Revision=selectedRevision, CustomerCode=code.Text, Name=name.Text, CustomerType=SelectedCustomerType(), ContactName=contact.Text, Phone=phone.Text, MobileNumber=mobile.Text, Email=email.Text, Address=address.Text, Notes=notes.Text, AllowEmailReminders=emailReminders.Checked, AllowSmsReminders=smsReminders.Checked, ReminderOptOut=optOut.Checked });
            selectedId=id;
            deactivate.Enabled=true;
            statement.Enabled=true;
            status.Text="Saved";
            savedSnapshot=CaptureSnapshot();

            if(reload)
            {
                await ReloadAsync(id);
                await LoadRelatedAsync();
            }

            return true;
        }
        catch(Exception ex)
        {
            showCustomerWarning(FindForm(), ex.Message, "Customer");
            return false;
        }
    }

    public async Task<bool> ConfirmCanLeaveAsync(bool reconcileCurrentEditor=false)
    {
        if(!HasUnsavedChanges())
            return true;

        var label=string.IsNullOrWhiteSpace(name.Text)
            ? string.IsNullOrWhiteSpace(code.Text)
                ? "this customer"
                : $"customer '{code.Text.Trim()}'"
            : $"customer '{name.Text.Trim()}'";

        var answer=askUnsavedChanges(
            FindForm(),
            "Unsaved Customer Changes",
            $"You have unsaved changes to {label}.\n\nWhat would you like to do?");

        if(answer==UnsavedChangesChoice.Cancel)
            return false;

        if(answer==UnsavedChangesChoice.Discard)
        {
            if(reconcileCurrentEditor)
                await ReloadAsync(selectedId);
            return true;
        }

        return await SaveAsync(reload:reconcileCurrentEditor);
    }

    private CustomerEditorSnapshot CaptureSnapshot() =>
        new(
            selectedId,
            code.Text,
            name.Text,
            SelectedCustomerType(),
            contact.Text,
            phone.Text,
            mobile.Text,
            email.Text,
            address.Text,
            notes.Text,
            emailReminders.Checked,
            smsReminders.Checked,
            optOut.Checked);

    private bool HasUnsavedChanges() =>
        savedSnapshot is not null &&
        CaptureSnapshot() != savedSnapshot;

    private async Task SearchChangedAsync()
    {
        if(HasUnsavedChanges() && !await ConfirmCanLeaveAsync())
        {
            suppressFilterChanged=true;
            try { search.Text=lastAppliedSearchText; }
            finally { suppressFilterChanged=false; }
            return;
        }

        await ReloadAsync();
    }

    private async Task IncludeInactiveChangedAsync()
    {
        if(HasUnsavedChanges() && !await ConfirmCanLeaveAsync())
        {
            suppressFilterChanged=true;
            try { includeInactive.Checked=lastAppliedIncludeInactive; }
            finally { suppressFilterChanged=false; }
            return;
        }

        await ReloadAsync();
    }

    private async Task GenerateStatementAsync()
    {
        if (selectedId == 0)
            return;

        IWin32Window owner =
            FindForm() is Form form
                ? form
                : this;

        await CustomerStatementWorkflow.RunAsync(
            owner,
            selectedId,
            service,
            statementReports,
            clock);
    }

    private async Task ToggleActiveAsync()
    {
        if(selectedId==0) return;
        var c=await service.GetAsync(selectedId); if(c is null) return;
        var action=c.IsActive ? "deactivate" : "reactivate";
        if(MessageBox.Show($"{char.ToUpper(action[0]) + action[1..]} {c.Name}?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)!=DialogResult.Yes) return;
        await service.SetActiveAsync(selectedId,!c.IsActive); await ReloadAsync(selectedId); await SelectionChangedAsync();
    }

    private void SetEditEnabled(bool enabled){ foreach(var t in new[]{code,name,contact,phone,mobile,email,address,notes}) t.ReadOnly=!enabled; customerType.Enabled=enabled; emailReminders.Enabled=enabled; smsReminders.Enabled=enabled; optOut.Enabled=enabled; save.Enabled=enabled; deactivate.Enabled=enabled; addNew.Enabled=enabled; more.Enabled=enabled; }
    private CustomerType SelectedCustomerType() =>
        customerType.SelectedItem is CustomerTypeOption option ? option.Value : CustomerType.Account;

    private void SelectCustomerType(CustomerType type)
    {
        for (var i = 0; i < customerType.Items.Count; i++)
        {
            if (customerType.Items[i] is CustomerTypeOption option && option.Value == type)
            {
                customerType.SelectedIndex = i;
                return;
            }
        }

        customerType.SelectedIndex = 0;
    }

    private static string CustomerTypeText(CustomerType type) =>
        type == CustomerType.CashCod ? "Cash / COD" : "Account";

    private void SelectRow(int id){ foreach(DataGridViewRow row in customerGrid.Rows) if(Convert.ToInt32(row.Cells[0].Value)==id){ row.Selected=true; customerGrid.CurrentCell=row.Cells[1]; break; } }
    private static void AddRow(TableLayoutPanel f,int row,string l1,Control c1,string l2,Control c2){ f.Controls.Add(LabelFor(l1),0,row); f.Controls.Add(c1,1,row); f.Controls.Add(LabelFor(l2),2,row); f.Controls.Add(c2,3,row); }
    private static Label LabelFor(string text)=>new(){Text=text,AutoSize=true,Anchor=AnchorStyles.Left,Margin=new Padding(0,7,10,7),ForeColor=Color.FromArgb(70,80,95)};
    private static TextBox Field(bool multiline=false)=>new(){Dock=DockStyle.Fill,Multiline=multiline,Height=multiline?52:30,Margin=new Padding(0,4,14,4)};
    private static DataGridView Grid()=>new(){Dock=DockStyle.Fill,AllowUserToAddRows=false,AllowUserToDeleteRows=false,ReadOnly=true,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoGenerateColumns=false,RowHeadersVisible=false,BackgroundColor=Color.White,BorderStyle=BorderStyle.FixedSingle,AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells,ShowCellToolTips=false};
    private static Panel Section(string heading, Control child)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(18, 12, 18, 4),
            Margin = Padding.Empty,
            MinimumSize = Size.Empty
        };

        var label = new Label
        {
            Text = heading,
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold)
        };

        child.Dock = DockStyle.Fill;

        panel.Controls.Add(child);
        panel.Controls.Add(label);

        return panel;
    }
    private sealed record CustomerEditorSnapshot(
        int Id,
        string Code,
        string Name,
        CustomerType CustomerType,
        string Contact,
        string Phone,
        string Mobile,
        string Email,
        string Address,
        string Notes,
        bool EmailReminders,
        bool SmsReminders,
        bool OptOut);

    private sealed record CustomerTypeOption(CustomerType Value, string Text)
    {
        public override string ToString() => Text;
    }
}
