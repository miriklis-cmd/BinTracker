using BinTracker.Core;
using BinTracker.Services;

namespace BinTracker.WinForms;

internal sealed class CommunicationsView : UserControl
{
    private readonly ICommunicationService service;
    private readonly IBusinessClock clock;
    private readonly int? initialCustomerId;
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    private readonly DataGridView runs = Grid();
    private readonly DataGridView messages = Grid();
    private readonly DataGridView history = Grid();
    private readonly DataGridView attention = Grid();
    private readonly Label counts = new() { AutoSize = true, Font = new Font("Segoe UI Semibold", 11F) };
    private readonly Label revisionChanges = new() { AutoSize = true, ForeColor = Color.DimGray };
    private readonly Label historyDetail = DetailHeader();
    private readonly Label attentionDetail = DetailHeader();
    private readonly TextBox historyPreview = DetailBody();
    private readonly TextBox attentionPreview = DetailBody();
    private readonly Label notice = new()
    {
        Text = "Planning and review only — sending is unavailable in this version.",
        AutoSize = true, ForeColor = Color.Firebrick, Font = new Font("Segoe UI Semibold", 10F)
    };
    private Guid selectedRunId;
    private long selectedRevision;
    private bool suppressHistorySelection;
    private bool suppressAttentionSelection;

    public CommunicationsView(ICommunicationService service, IBusinessClock clock,
        int? initialCustomerId = null, bool showHistory = false)
    {
        this.service = service;
        this.clock = clock;
        this.initialCustomerId = initialCustomerId;
        Dock = DockStyle.Fill;
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(245, 247, 250);
        Build();
        if (showHistory) tabs.SelectedIndex = 1;
        _ = ReloadAsync();
    }

    private void Build()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, Padding = new Padding(0), Margin = Padding.Empty
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var header = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2 };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(notice, 0, 0);
        header.Controls.Add(counts, 1, 0);
        header.Controls.Add(revisionChanges, 0, 1);
        header.SetColumnSpan(revisionChanges, 2);
        root.Controls.Add(header, 0, 0);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Margin = new Padding(0, 8, 0, 8)
        };
        actions.Controls.Add(Button("Prepare Manual Review", async () => await PrepareAsync()));
        actions.Controls.Add(Button("Refresh Whole List", async () => await RefreshAsync()));
        actions.Controls.Add(Button("Approve Email", async () => await ApproveAsync(CommunicationChannel.Email)));
        actions.Controls.Add(Button("Approve SMS", async () => await ApproveAsync(CommunicationChannel.Sms)));
        actions.Controls.Add(Button("Preview", async () => await PreviewAsync()));
        actions.Controls.Add(Button("Cancel Run", async () => await CancelAsync()));
        root.Controls.Add(actions, 0, 1);

        BuildRunsGrid();
        var runsPage = new TabPage("Reminder Runs") { Padding = new Padding(8), BackColor = Color.White };
        var runSplit = new SplitContainer
        {
            Size = new Size(800, 500), Dock = DockStyle.Fill, Orientation = Orientation.Horizontal,
            Panel1MinSize = 150, Panel2MinSize = 180, SplitterDistance = 245
        };
        runSplit.Panel1.Controls.Add(runs);
        runSplit.Panel2.Controls.Add(messages);
        runsPage.Controls.Add(runSplit);

        BuildReviewGrid(history);
        BuildReviewGrid(attention);
        history.SelectionChanged += async (_, _) => await ReviewSelectionChangedAsync(
            history, historyDetail, historyPreview, suppressHistorySelection);
        attention.SelectionChanged += async (_, _) => await ReviewSelectionChangedAsync(
            attention, attentionDetail, attentionPreview, suppressAttentionSelection);
        var historyPage = ReviewPage("History", history, historyDetail, historyPreview);
        var attentionPage = ReviewPage("Needs Attention", attention, attentionDetail, attentionPreview);
        tabs.TabPages.Add(runsPage);
        tabs.TabPages.Add(historyPage);
        tabs.TabPages.Add(attentionPage);
        root.Controls.Add(tabs, 0, 2);
        Controls.Add(root);
    }

    private void BuildRunsGrid()
    {
        runs.Columns.Add("RunId", "Run ID");
        runs.Columns.Add("Kind", "Mode");
        runs.Columns.Add("Date", "Business Date");
        runs.Columns.Add("State", "State");
        runs.Columns.Add("Email", "Email");
        runs.Columns.Add("Sms", "SMS");
        runs.Columns.Add("Issues", "Issues");
        runs.Columns.Add("Initiated", "Initiated By");
        runs.Columns[0].Visible = false;
        runs.Columns[1].Width = 115;
        runs.Columns[2].Width = 125;
        runs.Columns[3].Width = 140;
        runs.Columns[4].Width = 95;
        runs.Columns[5].Width = 95;
        runs.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        runs.Columns[7].Width = 150;
        runs.SelectionChanged += async (_, _) => await SelectRunAsync();

        messages.Columns.Add("MessageId", "Message ID");
        messages.Columns.Add("Customer", "Customer");
        messages.Columns.Add("Channel", "Channel");
        messages.Columns.Add("Status", "Status");
        messages.Columns.Add("Reason", "Blocked / held / skip reason");
        messages.Columns.Add("Destination", "Destination");
        messages.Columns.Add("Balance", "Outstanding by type");
        messages.Columns[0].Visible = false;
        messages.Columns[1].Width = 220;
        messages.Columns[2].Width = 90;
        messages.Columns[3].Width = 125;
        messages.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        messages.Columns[5].Width = 210;
        messages.Columns[6].Width = 260;
    }

    private static void BuildReviewGrid(DataGridView grid)
    {
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.RowTemplate.Height = 28;
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "PreparedUtc", HeaderText = "Prepared (UTC)", ValueType = typeof(DateTime), Width = 155,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm 'UTC'" }
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Customer", HeaderText = "Customer", ValueType = typeof(string), Width = 215
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Channel", HeaderText = "Channel", ValueType = typeof(CommunicationChannel), Width = 80
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RunKind", HeaderText = "Run", ValueType = typeof(CommunicationRunKind), Width = 90
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RunRevision", HeaderText = "Rev", ValueType = typeof(long), Width = 55
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RecordState", HeaderText = "Actual state", ValueType = typeof(CommunicationRecordState), Width = 145
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Reason", HeaderText = "Reason", ValueType = typeof(string),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 190
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Destination", HeaderText = "Persisted destination", ValueType = typeof(string), Width = 205
        });
        foreach (DataGridViewColumn column in grid.Columns)
            column.SortMode = DataGridViewColumnSortMode.Automatic;
        grid.CellFormatting += ReviewCellFormatting;
        grid.SortCompare += ReviewSortCompare;
    }

    private static TabPage ReviewPage(
        string title, DataGridView grid, Label detail, TextBox preview)
    {
        var page = new TabPage(title) { Padding = new Padding(8), BackColor = Color.White };
        var split = new SplitContainer
        {
            Size = new Size(800, 500), Dock = DockStyle.Fill, Orientation = Orientation.Horizontal,
            Panel1MinSize = 120, Panel2MinSize = 150, SplitterDistance = 220
        };
        split.Panel1.Controls.Add(grid);
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panel.Controls.Add(detail, 0, 0);
        panel.Controls.Add(preview, 0, 1);
        split.Panel2.Controls.Add(panel);
        page.Controls.Add(split);
        return page;
    }

    private async Task ReloadAsync(Guid? select = null)
    {
        try
        {
            var rows = await service.GetRunsAsync();
            runs.Rows.Clear();
            foreach (var row in rows)
            {
                var issues = row.BlockedCount + row.SkippedCount;
                runs.Rows.Add(row.RunId, row.Kind, row.BusinessDate.ToString("dd/MM/yyyy"), row.State,
                    "Independent", "Independent", issues == 0 ? "None" : $"{issues} need attention", row.InitiatedBy);
            }
            counts.Text = $"{rows.Count:N0} runs  •  {rows.Sum(x => x.EligibleCount):N0} ready  •  {rows.Sum(x => x.BlockedCount + x.SkippedCount):N0} issues";
            if (rows.Count == 0)
            {
                selectedRunId = Guid.Empty;
                selectedRevision = 0;
                messages.Rows.Clear();
            }
            else
            {
                var id = select.HasValue && rows.Any(x => x.RunId == select) ? select.Value : rows[0].RunId;
                foreach (DataGridViewRow gridRow in runs.Rows)
                    if ((Guid)gridRow.Cells[0].Value! == id) { gridRow.Selected = true; runs.CurrentCell = gridRow.Cells[1]; break; }
                await LoadRunAsync(id);
            }
            await ReloadReviewListsAsync();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Communications", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private async Task SelectRunAsync()
    {
        if (runs.SelectedRows.Count == 0 || runs.SelectedRows[0].Cells[0].Value is not Guid id) return;
        await LoadRunAsync(id);
    }

    private async Task LoadRunAsync(Guid id)
    {
        var detail = await service.GetRunAsync(id);
        selectedRunId = id;
        selectedRevision = detail.Run.Revision;
        var changes = detail.Changes;
        revisionChanges.Text = changes.PreviousRevision.HasValue
            ? $"Revision {detail.Run.Revision}: {changes.AddedCount} added, {changes.RemovedCount} removed, {changes.ContentChangedCount} content changed, {changes.EligibilityChangedCount} eligibility changed, {changes.UnchangedCount} unchanged. Content and eligibility measures may overlap."
            : $"Revision 1: {changes.AddedCount} planned messages added.";
        messages.Rows.Clear();
        foreach (var message in detail.Messages.Where(x => !initialCustomerId.HasValue || x.CustomerId == initialCustomerId.Value))
        {
            var balance = string.Join(", ", message.Balances.Where(x => x.Quantity > 0)
                .Select(x => $"{x.ContainerTypeName} {x.Quantity}"));
            var index = messages.Rows.Add(message.MessageId, $"{message.CustomerCode} — {message.CustomerName}", message.Channel,
                message.HasCurrentlyValidApproval ? "Approved" : message.Eligibility.ToString(),
                message.ReasonCode ?? (message.HasCurrentlyValidApproval ? "Current approval" : "Review required"),
                message.Destination, balance);
            messages.Rows[index].Tag = new CommunicationRecordIdentity(
                detail.Run.RunId, detail.Run.Revision, message.MessageId);
        }
    }

    private async Task ReloadReviewListsAsync()
    {
        var selectedHistory = SelectedIdentity(history);
        var selectedAttention = SelectedIdentity(attention);
        var historyTask = service.GetHistoryAsync(initialCustomerId);
        var attentionTask = service.GetNeedsAttentionAsync(initialCustomerId);
        await Task.WhenAll(historyTask, attentionTask);

        suppressHistorySelection = true;
        suppressAttentionSelection = true;
        try
        {
            PopulateReviewGrid(history, await historyTask, selectedHistory);
            PopulateReviewGrid(attention, await attentionTask, selectedAttention);
        }
        finally
        {
            suppressHistorySelection = false;
            suppressAttentionSelection = false;
        }

        await LoadReviewDetailAsync(history, historyDetail, historyPreview,
            "No persisted communication history is available for this view.");
        await LoadReviewDetailAsync(attention, attentionDetail, attentionPreview,
            "No blocked or held communication records currently need attention.");
    }

    private static void PopulateReviewGrid(
        DataGridView grid, IReadOnlyList<CommunicationHistoryRecord> records,
        CommunicationRecordIdentity? selectedIdentity)
    {
        grid.Rows.Clear();
        foreach (var record in records)
        {
            var index = grid.Rows.Add(
                record.PreparedUtc,
                $"{record.CustomerCode} — {record.CustomerName}",
                record.Channel,
                record.RunKind,
                record.Identity.RunRevision,
                record.State,
                ReasonText(record),
                record.Destination);
            grid.Rows[index].Tag = record;
        }

        grid.ClearSelection();
        grid.CurrentCell = null;
        var selected = selectedIdentity.HasValue
            ? records.FirstOrDefault(x => x.Identity == selectedIdentity.Value)
            : records.FirstOrDefault();
        if (selected is null) return;
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.Tag is not CommunicationHistoryRecord record || record.Identity != selected.Identity) continue;
            row.Selected = true;
            grid.CurrentCell = row.Cells[0];
            return;
        }
    }

    private async Task ReviewSelectionChangedAsync(
        DataGridView grid, Label detail, TextBox preview, bool suppressed)
    {
        if (suppressed) return;
        try
        {
            await LoadReviewDetailAsync(grid, detail, preview,
                "Select a persisted communication record to inspect its exact historical preview.");
        }
        catch (Exception ex)
        {
            ClearReviewDetail(detail, preview, ex.Message);
            MessageBox.Show(ex.Message, "Communications", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async Task LoadReviewDetailAsync(
        DataGridView grid, Label detail, TextBox preview, string emptyText)
    {
        if (grid.SelectedRows.Count == 0 ||
            grid.SelectedRows[0].Tag is not CommunicationHistoryRecord record)
        {
            ClearReviewDetail(detail, preview, emptyText);
            return;
        }

        var identity = record.Identity;
        var persisted = await service.GetPreviewAsync(identity);
        if (persisted.RunId != identity.RunId || persisted.RunRevision != identity.RunRevision ||
            persisted.MessageId != identity.MessageId)
            throw new InvalidOperationException("The persisted communication detail did not match the selected record.");
        if (SelectedIdentity(grid) != identity) return;

        detail.Text = $"{record.CustomerCode} — {record.CustomerName}  •  {record.Channel}  •  " +
            $"{StateText(record.State)}  •  {record.RunKind} run / revision {record.Identity.RunRevision}  •  " +
            $"business date {record.BusinessDate:dd/MM/yyyy}  •  prepared {record.PreparedUtc:u}\r\n" +
            $"Reason: {ReasonText(record)}  •  Persisted run {record.Identity.RunId}";
        preview.Text = PreviewText(persisted);
    }

    private static void ClearReviewDetail(Label detail, TextBox preview, string text)
    {
        detail.Text = text;
        preview.Clear();
    }

    private static CommunicationRecordIdentity? SelectedIdentity(DataGridView grid) =>
        grid.SelectedRows.Count == 1 && grid.SelectedRows[0].Tag is CommunicationHistoryRecord record
            ? record.Identity
            : null;

    private static string StateText(CommunicationRecordState state) => state switch
    {
        CommunicationRecordState.ReviewRequired => "Review required",
        CommunicationRecordState.ApprovedForRevision => "Approved for revision",
        CommunicationRecordState.Blocked => "Blocked",
        CommunicationRecordState.Held => "Held",
        CommunicationRecordState.Excluded => "Excluded",
        _ => state.ToString()
    };

    private static string ReasonText(CommunicationHistoryRecord record) => record.ReasonCode switch
    {
        null when record.State == CommunicationRecordState.ApprovedForRevision => "Persisted approval for this revision",
        null => "No exclusion or attention reason",
        "PROVIDER_SUPPRESSED" => "Provider not configured (PROVIDER_SUPPRESSED)",
        "DESTINATION_MISSING" => $"Saved {record.Channel} destination is missing (DESTINATION_MISSING)",
        "NO_POSITIVE_OUTSTANDING" => "Excluded: no positive outstanding balance (NO_POSITIVE_OUTSTANDING)",
        "AUTOMATIC_OPT_OUT" => "Excluded: automatic reminders are off (AUTOMATIC_OPT_OUT)",
        "CHANNEL_OPT_OUT" => $"Excluded: saved {record.Channel} preference is off (CHANNEL_OPT_OUT)",
        _ => record.ReasonCode ?? "Unknown persisted reason"
    };

    private static string PreviewText(CommunicationPreview preview)
    {
        var balances = preview.Balances.Count == 0
            ? "None recorded"
            : string.Join(", ", preview.Balances.Select(x => $"{x.ContainerTypeName}: {x.Quantity}"));
        return $"Persisted destination: {preview.Destination}\r\n" +
            $"Subject: {preview.Subject}\r\n" +
            $"Template: {preview.TemplateId} v{preview.TemplateVersion}\r\n" +
            $"Outstanding snapshot: {balances}\r\n" +
            $"Fingerprint: {preview.ContentFingerprint}\r\n\r\n{preview.Body}";
    }

    private static void ReviewCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (sender is DataGridView grid && grid.Columns[e.ColumnIndex].Name == "RecordState" &&
            e.Value is CommunicationRecordState state)
        {
            e.Value = StateText(state);
            e.FormattingApplied = true;
        }
    }

    private static void ReviewSortCompare(object? sender, DataGridViewSortCompareEventArgs e)
    {
        var comparison = CompareReviewValue(e.CellValue1, e.CellValue2);
        if (comparison == 0 && sender is DataGridView grid &&
            grid.Rows[e.RowIndex1].Tag is CommunicationHistoryRecord left &&
            grid.Rows[e.RowIndex2].Tag is CommunicationHistoryRecord right)
            comparison = CompareReviewTie(left, right);
        e.SortResult = comparison;
        e.Handled = true;
    }

    private static int CompareReviewValue(object? left, object? right)
    {
        if (ReferenceEquals(left, right)) return 0;
        if (left is null) return -1;
        if (right is null) return 1;
        if (left is string leftText && right is string rightText)
        {
            var comparison = StringComparer.OrdinalIgnoreCase.Compare(leftText, rightText);
            return comparison != 0 ? comparison : StringComparer.Ordinal.Compare(leftText, rightText);
        }
        return left is IComparable comparable ? comparable.CompareTo(right) : 0;
    }

    private static int CompareReviewTie(CommunicationHistoryRecord left, CommunicationHistoryRecord right)
    {
        var comparison = StringComparer.OrdinalIgnoreCase.Compare(left.CustomerCode, right.CustomerCode);
        if (comparison != 0) return comparison;
        comparison = StringComparer.Ordinal.Compare(left.CustomerCode, right.CustomerCode);
        if (comparison != 0) return comparison;
        comparison = left.CustomerId.CompareTo(right.CustomerId);
        if (comparison != 0) return comparison;
        comparison = left.Channel.CompareTo(right.Channel);
        if (comparison != 0) return comparison;
        comparison = left.Identity.RunRevision.CompareTo(right.Identity.RunRevision);
        if (comparison != 0) return comparison;
        comparison = left.Identity.RunId.CompareTo(right.Identity.RunId);
        return comparison != 0 ? comparison : left.Identity.MessageId.CompareTo(right.Identity.MessageId);
    }

    private async Task PrepareAsync()
    {
        var result = await service.PrepareAsync(new(Guid.NewGuid(), CommunicationRunKind.Manual,
            clock.Today, "business-main", $"manual:{Guid.NewGuid():N}"));
        await ReloadAsync(result.RunId);
    }

    private async Task RefreshAsync()
    {
        if (selectedRunId == Guid.Empty) return;
        var result = await service.RefreshAsync(new(Guid.NewGuid(), selectedRunId, selectedRevision));
        await ReloadAsync(result.RunId);
    }

    private async Task ApproveAsync(CommunicationChannel channel)
    {
        if (selectedRunId == Guid.Empty) return;
        var result = await service.ApproveAsync(new(Guid.NewGuid(), selectedRunId, selectedRevision, channel));
        if (result.Code == CommunicationCommandResultCode.ReviewChanged)
            MessageBox.Show("The authoritative list changed and was published for review. Nothing was approved.",
                "Communications", MessageBoxButtons.OK, MessageBoxIcon.Information);
        await ReloadAsync(result.RunId);
    }

    private async Task PreviewAsync()
    {
        if (messages.SelectedRows.Count == 0 ||
            messages.SelectedRows[0].Tag is not CommunicationRecordIdentity identity) return;
        var preview = await service.GetPreviewAsync(identity);
        using var form = new CommunicationPreviewForm(preview);
        form.ShowDialog(this);
    }

    private async Task CancelAsync()
    {
        if (selectedRunId == Guid.Empty || MessageBox.Show("Cancel the safe unsent remainder of this no-send planning run?",
                "Cancel Communication Run", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        var result = await service.CancelAsync(new(Guid.NewGuid(), selectedRunId, selectedRevision));
        await ReloadAsync(result.RunId);
    }

    private static Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(130, 40), Margin = new Padding(0, 0, 8, 0) };
        button.Click += async (_, _) =>
        {
            try { button.Enabled = false; await action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Communications", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally { button.Enabled = true; }
        };
        return button;
    }

    private static Label DetailHeader() => new()
    {
        Dock = DockStyle.Top,
        AutoSize = true,
        MaximumSize = new Size(1400, 0),
        Padding = new Padding(0, 0, 0, 6),
        Font = new Font("Segoe UI Semibold", 9F),
        Text = "Select a persisted communication record to inspect its exact historical preview."
    };

    private static TextBox DetailBody() => new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        WordWrap = true,
        BackColor = Color.White
    };

    private static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        AutoGenerateColumns = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        RowHeadersVisible = false, BackgroundColor = Color.White, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
        ShowCellToolTips = true
    };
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
        var body = new TextBox
        {
            Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
            Text = $"Customer: {preview.CustomerCode} — {preview.CustomerName}\r\n" +
                $"Channel: {preview.Channel}\r\nRun: {preview.RunKind} / revision {preview.RunRevision}\r\n" +
                $"Business date: {preview.BusinessDate:dd/MM/yyyy}\r\nPrepared: {preview.PreparedUtc:u}\r\n" +
                $"Eligibility: {preview.Eligibility}\r\nReason: {preview.ReasonCode ?? "None"}\r\n" +
                $"Destination: {preview.Destination}\r\nSubject: {preview.Subject}\r\n" +
                $"Template: {preview.TemplateId} v{preview.TemplateVersion}\r\n" +
                $"Fingerprint: {preview.ContentFingerprint}\r\n\r\n{preview.Body}"
        };
        Controls.Add(body);
    }
}
