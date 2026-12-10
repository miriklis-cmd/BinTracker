using System.Drawing.Drawing2D;
using BinTracker.Core;
using BinTracker.Services;

namespace BinTracker.WinForms;

internal sealed class CommunicationsView : UserControl
{
    private const string Dash = "—";
    private static readonly Color Blue = Color.FromArgb(0, 86, 169);
    private static readonly Color Green = Color.FromArgb(18, 111, 40);
    private static readonly Color Red = Color.FromArgb(170, 26, 35);
    private static readonly Color Amber = Color.FromArgb(144, 82, 0);
    private static readonly Color Header = Color.FromArgb(233, 237, 242);
    private static readonly Color Edge = Color.FromArgb(178, 191, 210);
    private static readonly Color Ink = Color.FromArgb(16, 27, 44);

    private readonly ICommunicationService service;
    private readonly IBusinessClock clock;
    private readonly int? initialCustomerId;
    private readonly Action<int>? openCustomer;
    private readonly TimeZoneInfo businessZone;
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    private readonly DataGridView customers = Grid(
        ("Customer", "Customer", 17), ("Balance", "Outstanding by type", 18),
        ("LastReminder", "Last Reminder", 13), ("Email", "Email", 26), ("Sms", "SMS", 26));
    private readonly DataGridView runs = Grid(
        ("Run", "Run", 16), ("Revision", "Revision", 7), ("Kind", "Type", 9), ("Scheduled", "Scheduled", 11),
        ("Prepared", "Prepared", 17), ("Sent", "Sent", 6), ("Customers", "Customers", 9),
        ("Failed", "Failed", 7), ("Attention", "Attention", 9), ("Status", "Run status", 16));
    private readonly DataGridView messages = Grid(
        ("Customer", "Customer", 18), ("Channel", "Channel", 9), ("Recipient", "Recipient", 25),
        ("Result", "Result", 17), ("Detail", "Detail", 31));
    private readonly DataGridView attention = Grid(
        ("Issue", "Issue", 27), ("Customer", "Customer", 23), ("Channel", "Channel", 11),
        ("Run", "Run", 18), ("Revision", "Rev", 6), ("State", "State", 15));
    private readonly Label runContext = Strip(Color.FromArgb(214, 232, 252));
    private readonly Label attentionContext = Strip(Color.FromArgb(255, 241, 216));
    private readonly ComboBox runPicker = new()
    {
        AccessibleName = "Run", DropDownStyle = ComboBoxStyle.DropDownList, DrawMode = DrawMode.OwnerDrawFixed,
        Margin = new(0, 0, 6, 0)
    };
    private readonly Label runStatus = Caption();
    private readonly Label runRevision = Caption();
    private readonly Label prepared = Caption();
    private readonly Label customerCount = Caption();
    private readonly Label customerFilter = Caption();
    private readonly Label revisionChanges = Caption();
    private readonly Label ready = Strip(Color.FromArgb(222, 241, 225));
    private readonly Label blocked = Strip(Color.FromArgb(252, 226, 226));
    private readonly Label skipped = Strip(Header);
    private readonly Label historyTitle = Caption("Messages");
    private readonly Label issueTitle = Caption();
    private readonly Label issueReason = Caption();
    private readonly Label issueExplanation = Caption();
    private readonly Label issueContext = Caption();
    private readonly DateTimePicker from = DateFilter();
    private readonly DateTimePicker to = DateFilter();
    private readonly ComboBox attentionRun = Filter("Current run", "All runs");
    private readonly ComboBox attentionChannel = Filter("All", "Email", "SMS");
    private readonly List<Button> currentSnapshotActions = [];
    private Button viewDraft = null!;
    private Button issueDraft = null!;
    private Button openCustomerButton = null!;
    private Button runPreview = null!;
    private CommunicationRunSummary? currentRun;
    private IReadOnlyList<CommunicationRunSummary> runSummaries = [];
    private IReadOnlyList<CommunicationHistoryRecord> historyRecords = [];
    private IReadOnlyList<CommunicationHistoryRecord> attentionRecords = [];
    private bool populating;
    private bool loadingRun;

    public CommunicationsView(ICommunicationService service, IBusinessClock clock,
        int? initialCustomerId, bool showHistory, Action<int>? openCustomer, Action? showAllCustomers = null)
    {
        this.service = service;
        this.clock = clock;
        this.initialCustomerId = initialCustomerId;
        this.openCustomer = openCustomer;
        businessZone = TimeZoneInfo.FindSystemTimeZoneById(clock.TimeZoneId);
        Dock = DockStyle.Fill;
        AutoScaleMode = AutoScaleMode.Dpi;
        Build(showAllCustomers);
        if (showHistory) tabs.SelectedIndex = 1;
        _ = RunSelectionAsync(() => ReloadAsync());
    }

    private void Build(Action? showAllCustomers)
    {
        var current = Stack();
        current.AutoSize = false;
        runPicker.Width = LogicalToDeviceUnits(246);
        var runLine = Flow(Caption("Run:"), runPicker, runStatus, runRevision);
        runLine.Margin = Padding.Empty;
        current.Controls.Add(runLine);
        runPicker.DrawItem += DrawRunOption;
        runPicker.SelectedIndexChanged += async (_, _) =>
        {
            if (!loadingRun && runPicker.SelectedItem is RunOption option)
                await RunSelectionAsync(async () =>
                {
                    ShowRun(await service.GetRunAsync(option.Id));
                    PopulateRunPicker();
                });
        };
        runRevision.ForeColor = Blue;
        runStatus.Padding = new(8, 2, 8, 2);
        runStatus.Paint += (_, e) =>
        {
            if (StatusColor(runStatus.Text) is { } color)
                DrawBadge(e.Graphics, runStatus.ClientRectangle, runStatus.Text, runStatus.Font, color);
        };
        current.Controls.Add(prepared);
        current.Controls.Add(customerCount);
        StyleStrip(runContext, Art.Calendar, Blue);
        StyleStrip(attentionContext, Art.Hold, Amber);
        var summary = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 3, Padding = new(8, 7, 0, 7) };
        foreach (var (count, icon, color) in new[] { (ready, Art.Check, Green), (blocked, Art.Cross, Red), (skipped, Art.Dash, Color.DimGray) })
        {
            summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1F));
            count.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            count.Margin = new(0, 0, 8, 0);
            StyleStrip(count, icon, color, centered: true);
            summary.Controls.Add(count);
        }
        var cards = new TableLayoutPanel { Dock = DockStyle.Fill,
            ColumnCount = 2, RowCount = 1, Margin = new(0, 0, 0, 8) };
        cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        cards.Controls.Add(Section(Caption("Current run"), current), 0, 0);
        cards.Controls.Add(Section(Caption(initialCustomerId is null ? "Run summary" : "Whole run"), summary), 1, 0);

        var actions = Flow();
        actions.Controls.Add(ActionButton("Refresh list", Art.Refresh, RefreshAsync, current: true));
        runPreview = ActionButton("Preview", Art.Eye, PreviewAsync, current: true, primary: true);
        actions.Controls.Add(runPreview);
        actions.Controls.Add(ActionButton("Approve Email", Art.Check, () => ApproveAsync(CommunicationChannel.Email), current: true));
        actions.Controls.Add(ActionButton("Approve SMS", Art.Check, () => ApproveAsync(CommunicationChannel.Sms), current: true));
        actions.Controls.Add(ActionButton("Cancel run", Art.Cross, CancelAsync, current: true));
        var actionBar = new TableLayoutPanel { Dock = DockStyle.Fill,
            ColumnCount = 2, RowCount = 1, Margin = new(0, 0, 0, 8) };
        actionBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        actionBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actionBar.Controls.Add(ActionButton("Prepare manual review", Art.Document, () => RunSelectionAsync(PrepareAsync)), 0, 0);
        actions.Dock = DockStyle.None;
        actions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        actions.Margin = Padding.Empty;
        actionBar.Controls.Add(actions, 1, 0);
        customers.CellPainting += PaintGridStatus;
        foreach (var channel in new[] { "Email", "Sms" })
            customers.Columns[channel].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

        var dates = Flow(Caption("From:"), from, Caption("To:"), to);
        var today = clock.Today;
        from.Value = new DateTime(today.Year, today.Month, 1);
        to.Value = from.Value.AddMonths(1).AddDays(-1);
        from.Checked = to.Checked = false;
        from.ValueChanged += (_, _) => PopulateHistoryRuns();
        to.ValueChanged += (_, _) => PopulateHistoryRuns();
        runs.SelectionChanged += (_, _) => PopulateHistoryMessages();
        runs.CellFormatting += StatusFormatting;
        runs.CellPainting += PaintGridStatus;
        messages.CellPainting += PaintGridStatus;
        runs.SortCompare += ReviewSortCompare;
        messages.SortCompare += ReviewSortCompare;
        viewDraft = DraftButton(messages);
        viewDraft.Enabled = false;

        var filters = Flow(Caption("Run:"), attentionRun, Caption("Channel:"), attentionChannel);
        attentionRun.SelectedIndexChanged += (_, _) => PopulateAttention();
        attentionChannel.SelectedIndexChanged += (_, _) => PopulateAttention();
        attention.SelectionChanged += (_, _) => UpdateIssue();
        attention.CellPainting += PaintGridStatus;
        attention.SortCompare += ReviewSortCompare;
        openCustomerButton = ActionButton("Open customer", Art.Open, () =>
        {
            if (SelectedRecord(attention) is { } record) openCustomer?.Invoke(record.CustomerId);
            return Task.CompletedTask;
        }, available: () => openCustomer is not null && SelectedRecord(attention) is not null);
        issueDraft = DraftButton(attention);
        var issue = Stack();
        issue.Controls.Add(issueReason);
        issue.Controls.Add(issueExplanation);
        issue.Controls.Add(issueContext);
        var issueActions = Flow(openCustomerButton, issueDraft);
        issueActions.Margin = new(0, 5, 0, 0);
        issue.Controls.Add(issueActions);
        issueTitle.ForeColor = Color.FromArgb(12, 35, 80);
        issueTitle.Font = new Font(Font, FontStyle.Bold);
        issueReason.Font = new Font(Font, FontStyle.Bold);
        issueReason.Padding = new(24, 0, 0, 0);
        issueReason.Paint += (_, e) => DrawIcon(e.Graphics, Art.Issue, Red, IconBounds(issueReason, 0));
        var issueCard = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2 };
        issueCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        issueCard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
        var issueSection = Section(issueTitle, issue, whiteHeader: true);
        issueSection.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        issueCard.Controls.Add(issueSection);

        List<(Control Control, int LogicalHeight)> reminderHeaders =
            [(runContext, 0), (cards, 112), (actionBar, 40), (revisionChanges, 0)];
        if (initialCustomerId is not null)
        {
            var filter = Flow(customerFilter);
            if (showAllCustomers is not null)
                filter.Controls.Add(ActionButton("Show all customers", Art.Open, () =>
                {
                    showAllCustomers();
                    return Task.CompletedTask;
                }));
            reminderHeaders.Add((filter, 0));
        }
        AddPage("Reminder Runs", [.. reminderHeaders], (Frame(customers), 100));
        AddPage("History", [(dates, 0)], (Section(Caption("Runs"), runs), 40), (Section(historyTitle, messages, viewDraft), 60));
        AddPage("Needs Attention", [(attentionContext, 0), (filters, 0)], (Frame(attention), 52), (issueCard, 48));
        Controls.Add(tabs);
        UpdateIssue();
    }

    private void AddPage(string title, (Control Control, int LogicalHeight)[] headers,
        params (Control Control, float Percent)[] sections)
    {
        var page = new TabPage(title) { Padding = new(10), BackColor = Color.White };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1,
            RowCount = headers.Length + sections.Length };
        var row = 0;
        foreach (var (control, height) in headers)
        {
            layout.RowStyles.Add(height == 0 ? new RowStyle(SizeType.AutoSize) :
                new RowStyle(SizeType.Absolute, LogicalToDeviceUnits(height)));
            layout.Controls.Add(control, 0, row++);
        }
        foreach (var (control, percent) in sections)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, percent));
            layout.Controls.Add(control, 0, row++);
        }
        page.Controls.Add(layout);
        tabs.TabPages.Add(page);
    }

    private async Task ReloadAsync(Guid? select = null)
    {
        runSummaries = await service.GetRunsAsync();
        var id = select ?? currentRun?.RunId;
        var run = id is null ? runSummaries.FirstOrDefault() : runSummaries.SingleOrDefault(x => x.RunId == id);
        var detail = run is null ? null : await service.GetRunAsync(run.RunId);
        await ReloadReviewListsAsync();
        ShowRun(detail);
        PopulateRunPicker();
    }

    private async Task RunSelectionAsync(Func<Task> action)
    {
        if (loadingRun) return;
        loadingRun = true;
        runPicker.Enabled = false;
        foreach (var button in currentSnapshotActions) button.Enabled = false;
        try { await action(); }
        catch (Exception ex) { ShowError(ex); }
        finally
        {
            // A failed read leaves the displayed snapshot and picker on the same run.
            runPicker.SelectedIndex = Array.FindIndex(runPicker.Items.OfType<RunOption>().ToArray(),
                option => option.Id == currentRun?.RunId);
            runPicker.Enabled = runPicker.Items.Count > 0;
            loadingRun = false;
            foreach (var button in currentSnapshotActions) button.Enabled = CurrentActionAvailable(button);
        }
    }

    private sealed record RunOption(Guid Id, string Caption, string State, string CompactSuffix, string ListSuffix)
    {
        public override string ToString() => $"{Caption} • {State}{ListSuffix}";
    }

    private void PopulateRunPicker()
    {
        runPicker.BeginUpdate();
        runPicker.Items.Clear();
        foreach (var run in runSummaries)
        {
            var display = run.RunId == currentRun?.RunId ? currentRun : run;
            var sameDate = runSummaries.Where(x => x.BusinessDate == run.BusinessDate && x.RunId != run.RunId).ToArray();
            var caption = $"{KindText(display.Kind)} • {display.BusinessDate:d MMM yyyy}";
            var identifier = string.Empty;
            var compact = string.Empty;
            if (sameDate.Length > 0)
            {
                var id = display.RunId.ToString("N").ToUpperInvariant();
                var prefix = id[..6];
                var suffix = id[^6..];
                var otherIds = sameDate.Select(x => x.RunId.ToString("N").ToUpperInvariant()).ToArray();
                identifier = $" • {RunText(display.RunId)}";
                if (!otherIds.Any(x => x.StartsWith(prefix, StringComparison.Ordinal)))
                    compact = $" • REM-{prefix}";
                else if (!otherIds.Any(x => x.EndsWith(suffix, StringComparison.Ordinal)))
                    compact = $" • …{suffix}";
                if (otherIds.Any(x => x.StartsWith(id[..12], StringComparison.Ordinal)))
                {
                    identifier = $" • {id}";
                }
            }
            runPicker.Items.Add(new RunOption(display.RunId, caption, RunState(display.State), compact, identifier));
        }
        if (runPicker.Items.Count > 0)
            runPicker.DropDownWidth = Math.Max(runPicker.Width, runPicker.Items.Cast<RunOption>()
                .Max(x => TextRenderer.MeasureText(x.ToString(), runPicker.Font).Width) + SystemInformation.VerticalScrollBarWidth);
        runPicker.EndUpdate();
    }

    private void DrawRunOption(object? sender, DrawItemEventArgs e)
    {
        e.DrawBackground();
        if (e.Index >= 0 && runPicker.Items[e.Index] is RunOption option)
        {
            var text = e.State.HasFlag(DrawItemState.ComboBoxEdit) ? option.Caption + option.CompactSuffix : option.ToString();
            TextRenderer.DrawText(e.Graphics, text, runPicker.Font, e.Bounds, e.ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
        e.DrawFocusRectangle();
    }

    private void ShowRun(CommunicationRunDetail? detail)
    {
        currentRun = detail?.Run;
        customers.Rows.Clear();
        if (initialCustomerId is { } customerId)
        {
            var message = detail?.Messages.FirstOrDefault(x => x.CustomerId == customerId);
            var history = historyRecords.FirstOrDefault(x => x.CustomerId == customerId);
            var name = message?.CustomerName ?? history?.CustomerName;
            var code = message?.CustomerCode ?? history?.CustomerCode;
            customerFilter.Text = name is null ? $"Customer filter: #{customerId}" : $"Customer filter: {name} ({code})";
        }
        var available = detail?.Run.CurrentSnapshotAvailable == true;
        runContext.Text = detail is null
            ? "No current run   |   Planning and review only"
            : $"{KindText(detail.Run.Kind)} run • {detail.Run.BusinessDate:d MMM yyyy}   |   Planning and review only";
        runStatus.Text = detail is null ? Dash : RunState(detail.Run.State);
        runRevision.Text = detail is null ? string.Empty : $"Revision {detail.Run.Revision}";
        var timestamp = currentRun is { } run
            ? historyRecords.FirstOrDefault(x => x.Identity.RunId == run.RunId
                && x.Identity.RunRevision == run.Revision)?.PreparedUtc
            : null;
        prepared.Text = $"Prepared:   {(available && timestamp.HasValue ? PreparedText(timestamp.Value) : Dash)}";
        var eligible = detail?.Messages.Where(x => x.Eligibility == CommunicationEligibilityState.Eligible)
            .Select(x => x.CustomerId).Distinct().Count();
        customerCount.Text = $"Eligible customers:   {(available ? eligible?.ToString("N0") : Dash)}";
        ready.Text = available ? $"{detail!.Run.EligibleCount:N0} ready" : Dash;
        blocked.Text = available ? $"{detail!.Run.BlockedCount:N0} blocked" : Dash;
        skipped.Text = available ? $"{detail!.Run.SkippedCount:N0} skipped" : Dash;
        revisionChanges.Text = string.Empty;
        revisionChanges.Visible = false;
        PopulateAttention();
        if (detail is null) return;
        if (!available)
        {
            revisionChanges.Text = "Current snapshot unavailable";
            revisionChanges.Visible = true;
            return;
        }

        var changes = detail.Changes;
        if (changes.PreviousRevision.HasValue)
        {
            revisionChanges.Text = $"{changes.AddedCount} added, {changes.RemovedCount} removed, " +
                $"{changes.ContentChangedCount} content changed, {changes.EligibilityChangedCount} eligibility changed, " +
                $"{changes.UnchangedCount} unchanged. Content and eligibility measures may overlap.";
            revisionChanges.Visible = true;
        }
        foreach (var group in detail.Messages.Where(x => !initialCustomerId.HasValue || x.CustomerId == initialCustomerId)
                     .GroupBy(x => x.CustomerId))
        {
            var email = group.SingleOrDefault(x => x.Channel == CommunicationChannel.Email);
            var sms = group.SingleOrDefault(x => x.Channel == CommunicationChannel.Sms);
            var customer = group.First();
            var balance = string.Join(", ", customer.Balances.Where(x => x.Quantity > 0)
                .Select(x => $"{x.Quantity} {x.ContainerTypeName}"));
            var row = customers.Rows[customers.Rows.Add(customer.CustomerName, WhenBlank(balance), Dash,
                ChannelStatus(email), ChannelStatus(sms))];
            row.Tag = group.ToArray();
            row.Cells["Customer"].ToolTipText = customer.CustomerCode;
            row.Cells["Email"].ToolTipText = ChannelTooltip(email);
            row.Cells["Sms"].ToolTipText = ChannelTooltip(sms);
        }
    }

    private async Task ReloadReviewListsAsync()
    {
        var historyTask = service.GetHistoryAsync(initialCustomerId);
        var attentionTask = service.GetNeedsAttentionAsync(initialCustomerId);
        await Task.WhenAll(historyTask, attentionTask);
        historyRecords = await historyTask;
        attentionRecords = await attentionTask;
        PopulateHistoryRuns();
    }

    private void PopulateHistoryRuns()
    {
        var selection = runs.SelectedRows.Count == 1 ? runs.SelectedRows[0].Tag : null;
        populating = true;
        try
        {
            runs.Rows.Clear();
            // History keeps each saved revision selectable, even when its run has no current snapshot.
            var revisions = historyRecords.GroupBy(x => (x.Identity.RunId, x.Identity.RunRevision))
                .ToDictionary(x => x.Key, x => x.ToArray());
            if (initialCustomerId is null)
                foreach (var run in runSummaries)
                    revisions.TryAdd((run.RunId, run.Revision), []);
            foreach (var entry in revisions.OrderByDescending(x => x.Value.FirstOrDefault()?.PreparedUtc)
                         .ThenByDescending(x => x.Key.RunRevision))
            {
                var record = entry.Value.FirstOrDefault();
                var summary = runSummaries.FirstOrDefault(x => x.RunId == entry.Key.RunId);
                if (record is null && summary is null) continue;
                var date = record?.BusinessDate ?? summary!.BusinessDate;
                if ((from.Checked && date < DateOnly.FromDateTime(from.Value)) ||
                    (to.Checked && date > DateOnly.FromDateTime(to.Value))) continue;
                // Run state is the persisted run's state. Approval/result is revision-specific below.
                var status = RunState(record?.RunState ?? summary!.State);
                var missing = record is null && (summary?.CurrentSnapshotAvailable == false || summary?.MessageCount > 0);
                var index = runs.Rows.Add(RunText(entry.Key.RunId), entry.Key.RunRevision,
                    KindText(record?.RunKind ?? summary!.Kind), Dash,
                    record?.PreparedUtc, Dash, missing ? null : entry.Value.Select(x => x.CustomerId).Distinct().Count(),
                    Dash, missing ? null : entry.Value.Count(IsIssue), status);
                var row = runs.Rows[index];
                row.Tag = entry.Key;
                row.Cells["Run"].ToolTipText = $"{entry.Key.RunId} • Revision {entry.Key.RunRevision}";
            }
            RestoreSelection(runs, row => Equals(row.Tag, selection));
        }
        finally { populating = false; }
        PopulateHistoryMessages();
    }

    private void PopulateHistoryMessages()
    {
        if (populating) return;
        var selected = SelectedRecord(messages)?.Identity;
        messages.Rows.Clear();
        historyTitle.Text = "Messages";
        if (runs.SelectedRows.Count == 1 && runs.SelectedRows[0].Tag is ValueTuple<Guid, long> key)
        {
            historyTitle.Text = $"Messages • {RunText(key.Item1)} • Revision {key.Item2}";
            foreach (var record in historyRecords.Where(x => (x.Identity.RunId, x.Identity.RunRevision) == key))
            {
                var reason = ReasonText(record);
                var row = messages.Rows[messages.Rows.Add(record.CustomerName, ChannelText(record.Channel),
                    WhenBlank(record.Destination), RecordState(record), reason)];
                row.Tag = record;
                row.Cells["Customer"].ToolTipText = record.CustomerCode;
                row.Cells["Detail"].ToolTipText = CommunicationReasonPresentation.ToolTip(reason, record.ReasonCode);
            }
            RestoreSelection(messages, row => (row.Tag as CommunicationHistoryRecord)?.Identity == selected);
        }
        viewDraft.Enabled = SelectedRecord(messages) is not null;
    }

    private void PopulateAttention()
    {
        var selected = SelectedRecord(attention)?.Identity;
        attention.Rows.Clear();
        var currentOnly = attentionRun.SelectedIndex == 0;
        var channel = attentionChannel.SelectedIndex;
        var run = currentRun;
        foreach (var record in attentionRecords.Where(x =>
                     (!currentOnly || (run is not null && x.Identity.RunId == run.RunId && x.Identity.RunRevision == run.Revision))
                     && (channel == 0 || x.Channel == (CommunicationChannel)(channel - 1))))
        {
            var reason = ReasonText(record);
            var row = attention.Rows[attention.Rows.Add(reason, record.CustomerName, ChannelText(record.Channel),
                RunText(record.Identity.RunId), record.Identity.RunRevision, RecordState(record))];
            row.Tag = record;
            row.Cells["Customer"].ToolTipText = record.CustomerCode;
            row.Cells["Run"].ToolTipText = record.Identity.RunId.ToString();
            row.Cells["Issue"].ToolTipText = CommunicationReasonPresentation.ToolTip(reason, record.ReasonCode);
        }
        var issueCount = attention.Rows.Count;
        var issuesText = issueCount == 1 ? "1 issue" : $"{issueCount:N0} issues";
        attentionContext.Text = currentOnly && currentRun is not null
            ? $"{issuesText} in current run   |   {RunText(currentRun.RunId)} • Revision {currentRun.Revision}"
            : $"{issuesText}  |   {(currentOnly ? "No current run" : "All runs")}";
        RestoreSelection(attention, row => (row.Tag as CommunicationHistoryRecord)?.Identity == selected);
        UpdateIssue();
    }

    private void UpdateIssue()
    {
        var record = SelectedRecord(attention);
        issueTitle.Text = record is null ? "No issue selected" : $"{record.CustomerName} • {ChannelText(record.Channel)}";
        issueReason.Text = record is null ? string.Empty : ReasonText(record);
        issueReason.Visible = record is not null;
        issueExplanation.Text = record?.ReasonCode == "DESTINATION_MISSING"
            ? record.Channel == CommunicationChannel.Sms
                ? "A mobile number was not recorded for this customer."
                : "An email address was not recorded for this customer."
            : string.Empty;
        issueExplanation.Visible = issueExplanation.Text.Length != 0;
        issueContext.Text = record is null ? string.Empty :
            $"{RunText(record.Identity.RunId)} • Revision {record.Identity.RunRevision}";
        openCustomerButton.Enabled = record is not null && openCustomer is not null;
    }

    private async Task PrepareAsync()
    {
        var result = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            clock.Today, "business-main", $"manual:{Guid.NewGuid():N}"));
        await ReloadAsync(result.RunId);
    }

    private async Task RefreshAsync()
    {
        if (currentRun is not { } run) return;
        var result = await service.RefreshAsync(new(Guid.NewGuid(), run.RunId, run.Revision));
        await ReloadAsync(result.RunId);
    }

    private async Task ApproveAsync(CommunicationChannel channel)
    {
        if (currentRun is not { } run) return;
        var result = await service.ApproveAsync(new(Guid.NewGuid(), run.RunId, run.Revision, channel));
        if (result.Code == CommunicationCommandResultCode.ReviewChanged)
            MessageBox.Show("The authoritative list changed and was published for review. Nothing was approved.",
                "Communications", MessageBoxButtons.OK, MessageBoxIcon.Information);
        await ReloadAsync(result.RunId);
    }

    private async Task PreviewAsync()
    {
        if (currentRun is not { } run || customers.SelectedRows.Count != 1 ||
            customers.SelectedRows[0].Tag is not CommunicationMessageSummary[] drafts) return;
        var row = customers.SelectedRows[0];
        var target = customers.CurrentCell?.OwningColumn?.Name;
        if (target is "Email" or "Sms")
        {
            var draft = drafts.SingleOrDefault(x => x.Channel == (target == "Email" ? CommunicationChannel.Email : CommunicationChannel.Sms));
            if (draft is not null) await ShowPreviewAsync(new(run.RunId, run.Revision, draft.MessageId), customers);
            return;
        }
        if (drafts.Length == 1)
        {
            await ShowPreviewAsync(new(run.RunId, run.Revision, drafts[0].MessageId), customers);
            return;
        }

        // A customer row can contain two different persisted drafts.
        var menu = new ContextMenuStrip();
        foreach (var draft in drafts)
            menu.Items.Add(ChannelText(draft.Channel), null, (_, _) =>
            {
                // Leave native menu processing before a completed read can open a modal message loop.
                BeginInvoke(new Action(async () =>
                {
                    if (IsDisposed) return;
                    try { await ShowPreviewAsync(new(run.RunId, run.Revision, draft.MessageId), customers); }
                    catch (Exception ex) { ShowError(ex); }
                }));
            });
        menu.Closed += (_, _) =>
        {
            // WinForms can still access the menu handle after raising Closed.
            menu.BeginInvoke((Action)menu.Dispose);
        };
        if (row.Displayed) menu.Show(customers, customers.GetCellDisplayRectangle(0, row.Index, true).Location);
        else menu.Show(Cursor.Position);
    }

    private async Task ShowPreviewAsync(CommunicationRecordIdentity identity, DataGridView grid)
    {
        var preview = await service.GetPreviewAsync(identity);
        if (preview.RunId != identity.RunId || preview.RunRevision != identity.RunRevision || preview.MessageId != identity.MessageId)
            throw new InvalidOperationException("The persisted communication detail did not match the selected record.");
        if (IsDisposed || grid.SelectedRows.Count != 1 ||
            (grid != customers ? SelectedRecord(grid)?.Identity != identity :
                loadingRun || currentRun is not { } run || run.RunId != identity.RunId || run.Revision != identity.RunRevision ||
                grid.SelectedRows[0].Tag is not CommunicationMessageSummary[] drafts ||
                !drafts.Any(x => x.MessageId == identity.MessageId))) return;
        using var form = new CommunicationPreviewForm(preview);
        form.ShowDialog(this);
    }

    private async Task CancelAsync()
    {
        if (currentRun is not { } run || MessageBox.Show("Cancel the safe unsent remainder of this no-send planning run?",
                "Cancel Communication Run", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        var result = await service.CancelAsync(new(Guid.NewGuid(), run.RunId, run.Revision));
        await ReloadAsync(result.RunId);
    }

    private bool CurrentActionAvailable(Button button) =>
        !loadingRun && currentRun is { CurrentSnapshotAvailable: true } run &&
        (button == runPreview || run.State is not (CommunicationRunState.Cancelled or CommunicationRunState.Completed));

    private Button DraftButton(DataGridView grid)
    {
        var button = ActionButton("View draft", Art.Document, () => SelectedRecord(grid) is { } record
            ? ShowPreviewAsync(record.Identity, grid) : Task.CompletedTask, available: () => SelectedRecord(grid) is not null);
        grid.SelectionChanged += (_, _) => button.Enabled = SelectedRecord(grid) is not null;
        return button;
    }

    private Button ActionButton(string text, Art icon, Func<Task> action, bool current = false, bool primary = false,
        Func<bool>? available = null)
    {
        var button = new Button
        {
            Text = text, AutoSize = true, MinimumSize = new(0, 30), Margin = new(0, 0, 6, 0),
            TextAlign = ContentAlignment.MiddleCenter, Padding = new(28, 0, 5, 0),
            FlatStyle = primary ? FlatStyle.Flat : FlatStyle.Standard, Enabled = !current && (available?.Invoke() ?? true)
        };
        button.Paint += (_, e) => DrawIcon(e.Graphics, icon,
            !button.Enabled ? SystemColors.GrayText : primary ? Color.White : icon == Art.Cross ? Red : Blue,
            IconBounds(button, 6));
        if (primary)
        {
            button.BackColor = Blue;
            button.ForeColor = Color.White;
        }
        if (current) currentSnapshotActions.Add(button);
        button.Click += async (_, _) =>
        {
            try
            {
                button.Enabled = false;
                if (current && !primary) await RunSelectionAsync(action);
                else await action();
            }
            catch (Exception ex) { ShowError(ex); }
            finally
            {
                button.Enabled = current ? CurrentActionAvailable(button) : available?.Invoke() ?? true;
            }
        };
        return button;
    }

    private void ShowError(Exception ex) =>
        MessageBox.Show(ex.Message, "Communications", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private string PreparedText(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), businessZone).ToString("d MMM yyyy h:mm tt");

    private static string RunText(Guid id) => $"REM-{id.ToString("N")[..12].ToUpperInvariant()}";
    private static string WhenBlank(string text) => string.IsNullOrWhiteSpace(text) ? Dash : text;
    private static string ChannelText(CommunicationChannel channel) => channel == CommunicationChannel.Sms ? "SMS" : "Email";
    private static string KindText(CommunicationRunKind kind) => kind == CommunicationRunKind.OneOff ? "One-off" : kind.ToString();
    private static string RunState(CommunicationRunState state) =>
        state == CommunicationRunState.ReviewRequired ? "Awaiting approval" : state.ToString();
    private static bool IsIssue(CommunicationHistoryRecord record) =>
        record.State is CommunicationRecordState.Blocked or CommunicationRecordState.Held;
    private static CommunicationHistoryRecord? SelectedRecord(DataGridView grid) =>
        grid.SelectedRows.Count == 1 ? grid.SelectedRows[0].Tag as CommunicationHistoryRecord : null;

    private static string RecordState(CommunicationHistoryRecord record) => record.State switch
    {
        CommunicationRecordState.ReviewRequired => "Review required",
        CommunicationRecordState.ApprovedForRevision => "Approved",
        CommunicationRecordState.Excluded when record.Eligibility == CommunicationEligibilityState.Skipped => "Skipped",
        _ => record.State.ToString()
    };

    private static string ChannelStatus(CommunicationMessageSummary? message) => message switch
    {
        null => Dash,
        { HasCurrentlyValidApproval: true } => "Approved",
        { Eligibility: CommunicationEligibilityState.Eligible } => "Ready",
        { Eligibility: CommunicationEligibilityState.Skipped } => "Skipped",
        _ => $"{(message.Eligibility == CommunicationEligibilityState.Held ? "Held" : "Blocked")} • " +
            CommunicationReasonPresentation.Format(message.Eligibility, message.Channel, message.ReasonCode)
    };

    private static string ChannelTooltip(CommunicationMessageSummary? message) => message is null ? Dash :
        CommunicationReasonPresentation.ToolTip(CommunicationReasonPresentation.Format(message.Eligibility,
            message.Channel, message.ReasonCode, message.HasCurrentlyValidApproval), message.ReasonCode);

    private static string ReasonText(CommunicationHistoryRecord record) =>
        CommunicationReasonPresentation.Format(record.Eligibility, record.Channel, record.ReasonCode,
            record.State == CommunicationRecordState.ApprovedForRevision);

    private void StatusFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (sender is DataGridView grid && grid.Columns[e.ColumnIndex].Name == "Prepared" && e.Value is DateTime utc)
        {
            e.Value = PreparedText(utc);
            e.FormattingApplied = true;
        }
    }

    private void PaintGridStatus(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is not { } graphics ||
            e.CellStyle is not { Font: { } font } style || e.FormattedValue is not string text) return;
        var column = grid.Columns[e.ColumnIndex].Name;
        var bounds = Rectangle.Inflate(e.CellBounds, -4, -2);
        if (column == "Status" && StatusColor(text) is { } badge)
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
            DrawBadge(graphics, bounds, text, font, badge);
            e.Handled = true;
            return;
        }

        var cue = column switch
        {
            "Issue" => (Art.Issue, Red),
            "Channel" when grid == attention => (text == "Email" ? Art.Envelope : Art.Speech, Blue),
            "State" when text == "Blocked" => (Art.Issue, Red),
            "Result" or "State" or "Email" or "Sms" => text.Split(' ', 2)[0] switch
            {
                "Ready" or "Approved" => (Art.Check, Green),
                "Blocked" => (Art.Cross, Red),
                "Held" => (Art.Hold, Amber),
                "Skipped" or Dash => (Art.Dash, Color.DimGray),
                _ => (Art.None, Ink)
            },
            _ => (Art.None, Ink)
        };
        if (cue.Item1 == Art.None) return;
        e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
        var size = grid.LogicalToDeviceUnits(16);
        DrawIcon(graphics, cue.Item1, cue.Item2, new Rectangle(bounds.Left + 2, bounds.Top + (bounds.Height - size) / 2, size, size));
        bounds.X += size + 7;
        bounds.Width -= size + 7;
        if (bounds.Width > 0 && text != Dash)
            TextRenderer.DrawText(graphics, text, font, bounds, Ink,
                TextFormatFlags.VerticalCenter | (style.WrapMode == DataGridViewTriState.True
                    ? TextFormatFlags.WordBreak : TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis));
        e.Handled = true;
    }

    private static Color? StatusColor(string text) => text switch
    {
        "Awaiting approval" => Color.FromArgb(255, 231, 171),
        "Completed" => Color.FromArgb(216, 242, 221),
        "Cancelled" => Color.FromArgb(231, 234, 239),
        _ => null
    };

    private static void DrawBadge(Graphics graphics, Rectangle bounds, string text, Font font, Color color)
    {
        var textSize = TextRenderer.MeasureText(graphics, text, font);
        var width = Math.Min(bounds.Width, textSize.Width + 12);
        var height = Math.Min(bounds.Height, textSize.Height + 3);
        if (width < 4 || height < 4) return;
        var pill = new Rectangle(bounds.Left, bounds.Y + (bounds.Height - height) / 2, width - 1, height - 1);
        FillRounded(graphics, pill, height / 2, color, Color.FromArgb(28, Ink));
        TextRenderer.DrawText(graphics, text, font, pill, Ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }

    private enum Art { None, Calendar, Document, Refresh, Eye, Check, Cross, Dash, Hold, Issue, Speech, Envelope, Open }

    private static Rectangle IconBounds(Control control, int left)
    {
        var size = control.LogicalToDeviceUnits(16);
        return new Rectangle(left, (control.Height - size) / 2, size, size);
    }

    private static void DrawIcon(Graphics graphics, Art icon, Color color, Rectangle bounds)
    {
        var state = graphics.Save();
        graphics.TranslateTransform(bounds.X, bounds.Y);
        graphics.ScaleTransform(bounds.Width / 16f, bounds.Height / 16f);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(color, 1.45f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        switch (icon)
        {
            case Art.Calendar:
                graphics.DrawRectangle(pen, 1, 3, 14, 12);
                graphics.DrawLine(pen, 1, 6, 15, 6);
                graphics.DrawLine(pen, 5, 1, 5, 4);
                graphics.DrawLine(pen, 11, 1, 11, 4);
                break;
            case Art.Document:
                graphics.DrawPolygon(pen, [new Point(3, 1), new(9, 1), new(13, 5), new(13, 15), new(3, 15)]);
                graphics.DrawLines(pen, [new Point(9, 1), new(9, 5), new(13, 5)]);
                break;
            case Art.Refresh:
                graphics.DrawArc(pen, 2, 2, 12, 12, 25, 285);
                graphics.DrawLines(pen, [new Point(14, 1), new(14, 5), new(10, 5)]);
                break;
            case Art.Eye:
                using (var eye = new GraphicsPath())
                {
                    eye.AddBezier(0.7f, 8, 5, 2, 11, 2, 15.3f, 8);
                    eye.AddBezier(15.3f, 8, 11, 14, 5, 14, 0.7f, 8);
                    graphics.DrawPath(pen, eye);
                }
                graphics.DrawEllipse(pen, 6, 6, 4, 4);
                break;
            case Art.Check:
                graphics.DrawLines(pen, [new Point(2, 8), new(6, 12), new(14, 4)]);
                break;
            case Art.Issue:
                using (var fill = new SolidBrush(Color.FromArgb(226, 52, 57))) graphics.FillEllipse(fill, 0, 0, 16, 16);
                pen.Color = Color.White;
                goto case Art.Cross;
            case Art.Cross:
                graphics.DrawLine(pen, 4, 4, 12, 12);
                graphics.DrawLine(pen, 12, 4, 4, 12);
                break;
            case Art.Dash:
                graphics.DrawLine(pen, 2, 8, 14, 8);
                break;
            case Art.Hold:
                graphics.DrawPolygon(pen, [new Point(8, 1), new(15, 14), new(1, 14)]);
                graphics.DrawLine(pen, 8, 6, 8, 9);
                graphics.DrawLine(pen, 8, 11, 8, 11.2f);
                break;
            case Art.Envelope:
                graphics.DrawRectangle(pen, 1, 3, 14, 10);
                graphics.DrawLines(pen, [new Point(1, 4), new(8, 9), new(15, 4)]);
                break;
            case Art.Speech:
                graphics.DrawArc(pen, 1, 1, 14, 11, 105, 327);
                graphics.DrawLines(pen, [new Point(3, 10), new(2, 14), new(6, 12)]);
                break;
            case Art.Open:
                graphics.DrawLines(pen, [new Point(8, 4), new(2, 4), new(2, 14), new(12, 14), new(12, 8)]);
                graphics.DrawLine(pen, 7, 9, 14, 2);
                graphics.DrawLines(pen, [new Point(9, 2), new(14, 2), new(14, 7)]);
                break;
        }
        graphics.Restore(state);
    }

    private static void FillRounded(Graphics graphics, Rectangle bounds, int radius, Color fill, Color edge)
    {
        var diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (diameter < 2) return;
        using var shape = new GraphicsPath();
        shape.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        shape.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        shape.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        shape.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        shape.CloseFigure();
        using var brush = new SolidBrush(fill);
        using var pen = new Pen(edge);
        var mode = graphics.SmoothingMode;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.FillPath(brush, shape);
        graphics.DrawPath(pen, shape);
        graphics.SmoothingMode = mode;
    }

    private static void ReviewSortCompare(object? sender, DataGridViewSortCompareEventArgs e)
    {
        if (sender is not DataGridView grid) return;
        var comparison = e.CellValue1 is string left && e.CellValue2 is string right
            ? StringComparer.OrdinalIgnoreCase.Compare(left, right)
            : System.Collections.Comparer.DefaultInvariant.Compare(e.CellValue1, e.CellValue2);
        if (comparison == 0)
        {
            var leftTag = grid.Rows[e.RowIndex1].Tag;
            var rightTag = grid.Rows[e.RowIndex2].Tag;
            if (leftTag is CommunicationHistoryRecord first && rightTag is CommunicationHistoryRecord second)
            {
                comparison = (first.CustomerCode.ToUpperInvariant(), first.CustomerCode, first.CustomerId,
                    first.Channel, first.Identity.RunRevision, first.Identity.RunId, first.Identity.MessageId)
                    .CompareTo((second.CustomerCode.ToUpperInvariant(), second.CustomerCode, second.CustomerId,
                        second.Channel, second.Identity.RunRevision, second.Identity.RunId, second.Identity.MessageId));
            }
            else if (leftTag is ValueTuple<Guid, long> firstRun && rightTag is ValueTuple<Guid, long> secondRun)
                comparison = firstRun.CompareTo(secondRun);
        }
        e.SortResult = comparison;
        e.Handled = true;
    }

    private static void RestoreSelection(DataGridView grid, Func<DataGridViewRow, bool> match)
    {
        var target = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(match);
        grid.ClearSelection();
        if (target is null && grid.Rows.Count > 0) target = grid.Rows[0];
        grid.CurrentCell = target?.Cells[0];
        if (target is not null) target.Selected = true;
    }

    private static FlowLayoutPanel Flow(params Control[] controls)
    {
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new(0, 0, 0, 8) };
        panel.Controls.AddRange(controls);
        return panel;
    }

    private static FlowLayoutPanel Stack() => new()
    {
        Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.TopDown,
        WrapContents = false, Padding = new(9, 3, 9, 5)
    };

    private static TableLayoutPanel Section(Label title, Control body, Button? action = null, bool whiteHeader = false)
    {
        var box = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = body.AutoSize, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2, RowCount = 2, BackColor = Color.White, Padding = new(1) };
        box.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, box.ClientRectangle, Edge, ButtonBorderStyle.Solid);
        box.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        box.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        box.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        box.RowStyles.Add(body.AutoSize ? new RowStyle(SizeType.AutoSize) : new RowStyle(SizeType.Percent, 100));
        title.Dock = DockStyle.Fill;
        title.BackColor = whiteHeader ? Color.White : Header;
        if (!whiteHeader) title.Font = new Font("Segoe UI Semibold", 10F);
        title.Padding = new(8, 4, 8, 4);
        title.Margin = Padding.Empty;
        box.Controls.Add(title, 0, 0);
        if (action is null) box.SetColumnSpan(title, 2);
        else
        {
            var actionHeader = Flow(action);
            actionHeader.BackColor = Header;
            actionHeader.Margin = Padding.Empty;
            actionHeader.Padding = new(4, 2, 0, 2);
            box.Controls.Add(actionHeader, 1, 0);
        }
        box.Controls.Add(body, 0, 1);
        box.SetColumnSpan(body, 2);
        return box;
    }

    private static Label Caption(string text = "") => new() { Text = text, AutoSize = true, Margin = new(0, 3, 8, 3) };
    private static Label Strip(Color background) => new RoundedStrip(background)
    {
        AutoSize = true, Dock = DockStyle.Fill, ForeColor = Ink,
        Padding = new(43, 7, 10, 7), Margin = new(0, 0, 0, 8), Font = new Font("Segoe UI Semibold", 10F)
    };

    private sealed class RoundedStrip(Color background) : Label
    {
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            FillRounded(e.Graphics, bounds, LogicalToDeviceUnits(4), background, Color.FromArgb(40, Edge));
        }
    }

    private static void StyleStrip(Label label, Art icon, Color color, bool centered = false)
    {
        if (centered) label.TextAlign = ContentAlignment.MiddleCenter;
        label.Paint += (_, e) =>
        {
            if (label.Text is "" or Dash) return;
            var left = centered ? (label.Width - TextRenderer.MeasureText(label.Text, label.Font).Width
                - label.Padding.Horizontal) / 2 + 6 : label.LogicalToDeviceUnits(10);
            DrawIcon(e.Graphics, icon, color, IconBounds(label, left));
        };
    }

    private static Panel Frame(Control body)
    {
        var frame = new Panel { Dock = DockStyle.Fill, Padding = new(1) };
        frame.Paint += (_, e) => ControlPaint.DrawBorder(e.Graphics, frame.ClientRectangle, Edge, ButtonBorderStyle.Solid);
        frame.Controls.Add(body);
        return frame;
    }

    private static DateTimePicker DateFilter() => new()
    {
        Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", ShowCheckBox = true, Width = 182,
        Margin = new(0, 0, 18, 0)
    };

    private static ComboBox Filter(params string[] options)
    {
        var filter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 195, Margin = new(0, 0, 24, 0) };
        filter.Items.AddRange(options);
        filter.SelectedIndex = 0;
        return filter;
    }

    private static DataGridView Grid(params (string Name, string Heading, int Weight)[] columns)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            AutoGenerateColumns = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false, BackgroundColor = Color.White, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, EnableHeadersVisualStyles = false,
            BorderStyle = BorderStyle.None, ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            GridColor = Color.FromArgb(212, 219, 229), CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            ColumnHeadersDefaultCellStyle = new() { BackColor = Header, ForeColor = Ink,
                SelectionBackColor = Header, SelectionForeColor = Ink, Font = new Font("Segoe UI Semibold", 9F),
                Padding = new(6, 3, 4, 3) },
            DefaultCellStyle = new() { SelectionBackColor = Color.FromArgb(208, 229, 251),
                SelectionForeColor = Color.FromArgb(16, 27, 44), NullValue = Dash, Padding = new(6, 3, 4, 3) }
        };
        foreach (var (name, heading, weight) in columns)
        {
            var column = new DataGridViewTextBoxColumn { Name = name, HeaderText = heading, FillWeight = weight };
            if (name is "Email" or "Sms")
                column.DefaultCellStyle.Padding = new(30, 3, 4, 3);
            grid.Columns.Add(column);
        }
        return grid;
    }
}

internal sealed class CommunicationPreviewForm : BinTrackerForm
{
    public CommunicationPreviewForm(CommunicationPreview preview)
    {
        Text = "Persisted Communication Preview — Sending Unavailable";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        MinimumSize = new Size(760, 620);
        Size = new Size(900, 720);
        var subject = preview.Channel == CommunicationChannel.Email
            ? $"\r\nSubject: {preview.Subject}"
            : string.Empty;
        var body = ReadOnlyText("Saved draft",
            $"Recipient: {preview.Destination}{subject}\r\n\r\n{preview.Body.ReplaceLineEndings(Environment.NewLine)}");
        var details = ReadOnlyText("Draft details",
            $"Customer: {preview.CustomerCode} — {preview.CustomerName}\r\n" +
            $"Channel: {(preview.Channel == CommunicationChannel.Sms ? "SMS" : "Email")}\r\n" +
            $"Run: {preview.RunKind} / revision {preview.RunRevision}\r\n" +
            $"Business date: {preview.BusinessDate:dd/MM/yyyy}\r\nPrepared: {preview.PreparedUtc:u}\r\n" +
            $"Eligibility: {preview.Eligibility}\r\n" +
            $"Reason: {CommunicationReasonPresentation.Format(preview.Eligibility, preview.Channel, preview.ReasonCode)}\r\n" +
            $"Reason code: {preview.ReasonCode ?? "None"}\r\n" +
            $"Template: {preview.TemplateId} v{preview.TemplateVersion}\r\n" +
            $"Fingerprint: {preview.ContentFingerprint}");
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var messagePage = new TabPage("Message");
        messagePage.Controls.Add(body);
        var detailsPage = new TabPage("Details");
        detailsPage.Controls.Add(details);
        tabs.TabPages.AddRange([messagePage, detailsPage]);

        var close = new Button { Text = "Close", AutoSize = true, DialogResult = DialogResult.Cancel };
        var footer = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
        footer.Controls.Add(close);
        Controls.Add(tabs);
        Controls.Add(footer);
        CancelButton = close;
        ActiveControl = close;
        Shown += (_, _) =>
        {
            close.Focus();
            body.Select(0, 0);
            body.ScrollToCaret();
        };
    }

    // Both tabs display selectable saved evidence without allowing edits.
    private static TextBox ReadOnlyText(string accessibleName, string text) => new()
    {
        AccessibleName = accessibleName, Dock = DockStyle.Fill, Multiline = true,
        ReadOnly = true, ScrollBars = ScrollBars.Vertical, Text = text
    };
}

internal static class CommunicationReasonPresentation
{
    public static string Format(
        CommunicationEligibilityState eligibility,
        CommunicationChannel channel,
        string? reasonCode,
        bool approvedForRevision = false) => reasonCode switch
    {
        "NO_POSITIVE_OUTSTANDING" => "No outstanding containers",
        "AUTOMATIC_OPT_OUT" => "Automatic reminders are turned off",
        "CHANNEL_OPT_OUT" => $"{ChannelText(channel)} reminders are turned off",
        "PROVIDER_SUPPRESSED" => "No provider configured for this channel",
        "DESTINATION_MISSING" when channel == CommunicationChannel.Email => "Missing email address",
        "DESTINATION_MISSING" when channel == CommunicationChannel.Sms => "Missing mobile number",
        "DESTINATION_MISSING" => "No saved destination",
        null when approvedForRevision => "Approved for this revision",
        null when eligibility == CommunicationEligibilityState.Eligible => "Review required",
        null => "No reason recorded",
        _ => "Communication requires attention"
    };

    private static string ChannelText(CommunicationChannel channel) => channel switch
    {
        CommunicationChannel.Email => "Email",
        CommunicationChannel.Sms => "SMS",
        _ => channel.ToString()
    };

    public static string ToolTip(string displayText, string? reasonCode) =>
        reasonCode is null
            ? displayText
            : $"{displayText}\r\nDiagnostic code: {reasonCode}";
}
