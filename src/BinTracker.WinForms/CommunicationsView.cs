using BinTracker.Core;
using BinTracker.Services;
using System.Globalization;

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
    private readonly List<Button> currentSnapshotActions = [];
    private readonly Label notice = new()
    {
        Text = "Planning and review only — sending is unavailable in this version.",
        AutoSize = true, ForeColor = Color.Firebrick, Font = new Font("Segoe UI Semibold", 10F)
    };
    private Guid selectedRunId;
    private long selectedRevision;
    private bool selectedCurrentSnapshotAvailable;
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
        AddCurrentSnapshotAction(actions, "Refresh Whole List", async () => await RefreshAsync());
        AddCurrentSnapshotAction(actions, "Approve Email", async () => await ApproveAsync(CommunicationChannel.Email));
        AddCurrentSnapshotAction(actions, "Approve SMS", async () => await ApproveAsync(CommunicationChannel.Sms));
        AddCurrentSnapshotAction(actions, "Preview", async () => await PreviewAsync());
        AddCurrentSnapshotAction(actions, "Cancel Run", async () => await CancelAsync());
        SetCurrentSnapshotActionsAvailable(false);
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
        runs.Columns.Add("Revision", "Rev");
        runs.Columns.Add("State", "State");
        runs.Columns.Add("Email", "Email");
        runs.Columns.Add("Sms", "SMS");
        runs.Columns.Add("Issues", "Issues");
        runs.Columns.Add("Initiated", "Initiated By");
        runs.Columns[0].Visible = false;
        runs.Columns[1].Width = 116;
        runs.Columns[2].Width = 125;
        runs.Columns[3].Width = 50;
        runs.Columns[4].Width = 168;
        runs.Columns[5].Width = 131;
        runs.Columns[6].Width = 139;
        runs.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        runs.Columns[8].Width = 150;
        runs.CellFormatting += RunCellFormatting;
        runs.SelectionChanged += async (_, _) => await SelectRunAsync();

        messages.Columns.Add("MessageId", "Message ID");
        messages.Columns.Add("Customer", "Customer");
        messages.Columns.Add("Channel", "Channel");
        messages.Columns.Add("Status", "Status");
        messages.Columns.Add("Reason", "Reason");
        messages.Columns.Add("Destination", "Destination");
        messages.Columns.Add("Balance", "Outstanding by type");
        messages.Columns[0].Visible = false;
        messages.Columns[1].Width = 319;
        messages.Columns[2].Width = 90;
        messages.Columns[3].Width = 125;
        messages.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        messages.Columns[5].Width = 210;
        messages.Columns[6].Width = 260;
    }

    private static void BuildReviewGrid(DataGridView grid)
    {
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "PreparedUtc", HeaderText = "Prepared (UTC)", ValueType = typeof(DateTime), Width = 155,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                WrapMode = DataGridViewTriState.True,
                Alignment = DataGridViewContentAlignment.MiddleLeft
            }
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Customer", HeaderText = "Customer", ValueType = typeof(string), Width = 230
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Channel", HeaderText = "Channel", ValueType = typeof(CommunicationChannel), Width = 95
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RunKind", HeaderText = "Run", ValueType = typeof(CommunicationRunKind), Width = 120
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RunRevision", HeaderText = "Rev", ValueType = typeof(long), Width = 45
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "RecordState", HeaderText = "State", ValueType = typeof(CommunicationRecordState), Width = 135
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Reason", HeaderText = "Reason", ValueType = typeof(string),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 110
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Destination", HeaderText = "Destination", ValueType = typeof(string), Width = 190
        });
        foreach (DataGridViewColumn column in grid.Columns)
            column.SortMode = DataGridViewColumnSortMode.Automatic;
        grid.CellFormatting += ReviewCellFormatting;
        grid.SortCompare += ReviewSortCompare;
        grid.HandleCreated += (_, _) => SizeReviewRows(grid);
        grid.FontChanged += (_, _) => SizeReviewRows(grid);
        grid.ColumnWidthChanged += (_, e) =>
        {
            if (e.Column.Name == "PreparedUtc") SizeReviewRows(grid);
        };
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
                var channelState = row.CurrentSnapshotAvailable ? "Independent" : "Unavailable";
                var issueText = row.CurrentSnapshotAvailable
                    ? issues == 0 ? "None" : $"{issues} need attention"
                    : "Current snapshot unavailable";
                runs.Rows.Add(row.RunId, row.Kind, row.BusinessDate.ToString("dd/MM/yyyy"), row.Revision,
                    row.State, channelState, channelState, issueText, row.InitiatedBy);
            }
            var unavailable = rows.Count(x => !x.CurrentSnapshotAvailable);
            counts.Text = $"{rows.Count:N0} runs  •  {rows.Where(x => x.CurrentSnapshotAvailable).Sum(x => x.EligibleCount):N0} ready  •  " +
                $"{rows.Where(x => x.CurrentSnapshotAvailable).Sum(x => x.BlockedCount + x.SkippedCount):N0} issues" +
                (unavailable == 0 ? string.Empty : $"  •  {unavailable:N0} current snapshot unavailable");
            if (rows.Count == 0)
            {
                selectedRunId = Guid.Empty;
                selectedRevision = 0;
                SetCurrentSnapshotActionsAvailable(false);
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
        SetCurrentSnapshotActionsAvailable(detail.Run.CurrentSnapshotAvailable);
        if (!detail.Run.CurrentSnapshotAvailable)
        {
            revisionChanges.Text = $"Cancelled run revision {detail.Run.Revision}. Current snapshot unavailable; " +
                "historical persisted revisions remain available in History.";
            messages.Rows.Clear();
            return;
        }
        var changes = detail.Changes;
        revisionChanges.Text = changes.PreviousRevision.HasValue
            ? $"Revision {detail.Run.Revision}: {changes.AddedCount} added, {changes.RemovedCount} removed, {changes.ContentChangedCount} content changed, {changes.EligibilityChangedCount} eligibility changed, {changes.UnchangedCount} unchanged. Content and eligibility measures may overlap."
            : $"Revision 1: {changes.AddedCount} planned messages added.";
        messages.Rows.Clear();
        foreach (var message in detail.Messages.Where(x => !initialCustomerId.HasValue || x.CustomerId == initialCustomerId.Value))
        {
            var balance = string.Join(", ", message.Balances.Where(x => x.Quantity > 0)
                .Select(x => $"{x.ContainerTypeName} {x.Quantity}"));
            var reason = CommunicationReasonPresentation.Format(
                message.Eligibility, message.Channel, message.ReasonCode, message.HasCurrentlyValidApproval);
            var index = messages.Rows.Add(message.MessageId, $"{message.CustomerCode} — {message.CustomerName}", message.Channel,
                message.HasCurrentlyValidApproval ? "Approved" : message.Eligibility.ToString(),
                reason, message.Destination, balance);
            messages.Rows[index].Tag = new CommunicationRecordIdentity(
                detail.Run.RunId, detail.Run.Revision, message.MessageId);
            messages.Rows[index].Cells["Reason"].ToolTipText =
                CommunicationReasonPresentation.ToolTip(reason, message.ReasonCode);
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
            var reason = ReasonText(record);
            var index = grid.Rows.Add(
                record.PreparedUtc,
                $"{record.CustomerCode} — {record.CustomerName}",
                record.Channel,
                record.RunKind,
                record.Identity.RunRevision,
                record.State,
                reason,
                record.Destination);
            grid.Rows[index].Tag = record;
            grid.Rows[index].Cells["Reason"].ToolTipText =
                CommunicationReasonPresentation.ToolTip(reason, record.ReasonCode);
        }
        SizeReviewRows(grid);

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
            $"{StateText(record)}  •  {record.RunKind} run / revision {record.Identity.RunRevision}  •  " +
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

    private static string StateText(CommunicationHistoryRecord record) => record.State switch
    {
        CommunicationRecordState.ReviewRequired => "Review required",
        CommunicationRecordState.ApprovedForRevision => "Approved for revision",
        CommunicationRecordState.Blocked => "Blocked",
        CommunicationRecordState.Held => "Held",
        CommunicationRecordState.Excluded when record.Eligibility == CommunicationEligibilityState.Skipped => "Skipped",
        CommunicationRecordState.Excluded => "Excluded",
        _ => record.State.ToString()
    };

    private static string ReasonText(CommunicationHistoryRecord record) =>
        CommunicationReasonPresentation.Format(
            record.Eligibility,
            record.Channel,
            record.ReasonCode,
            record.State == CommunicationRecordState.ApprovedForRevision);

    private static string PreviewText(CommunicationPreview preview)
    {
        var balances = preview.Balances.Count == 0
            ? "None recorded"
            : string.Join(", ", preview.Balances.Select(x => $"{x.ContainerTypeName}: {x.Quantity}"));
        return $"Persisted destination: {preview.Destination}\r\n" +
            $"Subject: {preview.Subject}\r\n" +
            $"Template: {preview.TemplateId} v{preview.TemplateVersion}\r\n" +
            $"Outstanding snapshot: {balances}\r\n" +
            $"Fingerprint: {preview.ContentFingerprint}\r\n\r\n{NormalizeLineEndingsForWindowsControl(preview.Body)}";
    }

    private static string NormalizeLineEndingsForWindowsControl(string text)
    {
        if (!text.Contains('\r') && !text.Contains('\n')) return text;
        return text.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Replace("\n", Environment.NewLine, StringComparison.Ordinal);
    }

    private static void ReviewCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (sender is not DataGridView grid) return;
        if (grid.Columns[e.ColumnIndex].Name == "PreparedUtc" && e.Value is DateTime preparedUtc)
        {
            e.Value = preparedUtc.ToString("yyyy-MM-dd\r\nHH:mm:ss", CultureInfo.InvariantCulture);
            e.FormattingApplied = true;
        }
        else if (grid.Columns[e.ColumnIndex].Name == "RecordState" &&
                 grid.Rows[e.RowIndex].Tag is CommunicationHistoryRecord record)
        {
            e.Value = StateText(record);
            e.FormattingApplied = true;
        }
    }

    private static void SizeReviewRows(DataGridView grid)
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            var preparedCell = row.Cells["PreparedUtc"];
            _ = preparedCell.FormattedValue;
            var preferredRowHeight = row.GetPreferredHeight(
                row.Index, DataGridViewAutoSizeRowMode.AllCells, fixedWidth: true);
            row.Height = Math.Max(preferredRowHeight, preparedCell.PreferredSize.Height);
        }
    }

    private static void RunCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (sender is DataGridView grid && grid.Columns[e.ColumnIndex].Name == "State" &&
            e.Value is CommunicationRunState.ReviewRequired)
        {
            e.Value = "Review required";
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

    private void AddCurrentSnapshotAction(FlowLayoutPanel actions, string text, Func<Task> action)
    {
        var button = Button(text, action);
        currentSnapshotActions.Add(button);
        actions.Controls.Add(button);
    }

    private void SetCurrentSnapshotActionsAvailable(bool available)
    {
        selectedCurrentSnapshotAvailable = available;
        foreach (var button in currentSnapshotActions)
            button.Enabled = available;
    }

    private Button Button(string text, Func<Task> action)
    {
        var button = new Button { Text = text, AutoSize = true, MinimumSize = new Size(130, 40), Margin = new Padding(0, 0, 8, 0) };
        button.Click += async (_, _) =>
        {
            try { button.Enabled = false; await action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Communications", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            finally
            {
                button.Enabled = !currentSnapshotActions.Contains(button) || selectedCurrentSnapshotAvailable;
            }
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
                $"Eligibility: {preview.Eligibility}\r\n" +
                $"Reason: {CommunicationReasonPresentation.Format(preview.Eligibility, preview.Channel, preview.ReasonCode)}\r\n" +
                $"Reason code: {preview.ReasonCode ?? "None"}\r\n" +
                $"Destination: {preview.Destination}\r\nSubject: {preview.Subject}\r\n" +
                $"Template: {preview.TemplateId} v{preview.TemplateVersion}\r\n" +
                $"Fingerprint: {preview.ContentFingerprint}\r\n\r\n{preview.Body}"
        };
        Controls.Add(body);
    }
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
        "DESTINATION_MISSING" when channel == CommunicationChannel.Email => "No saved email address",
        "DESTINATION_MISSING" when channel == CommunicationChannel.Sms => "No saved SMS destination",
        "DESTINATION_MISSING" => "No saved destination",
        null when approvedForRevision => "Saved approval for this revision",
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
