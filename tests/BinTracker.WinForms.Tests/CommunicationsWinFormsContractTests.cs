using System.Reflection;
using BinTracker.Core;
using BinTracker.Services;
using BinTracker.WinForms;
using Xunit;

namespace BinTracker.WinForms.Tests;

public sealed class CommunicationsWinFormsContractTests
{
    [Fact]
    public void Communications_view_keeps_compact_no_send_navigation_and_channel_contract()
    {
        RunSta(() =>
        {
            using var view = (Control)CreateInternal("BinTracker.WinForms.CommunicationsView",
                new ReviewRequiredRunCommunicationService(), new FixedClock(), null, false);
            view.Size = new Size(1120, 640); // 1920x1080 at the normal 150% working-area floor.
            view.CreateControl();
            view.PerformLayout();
            Application.DoEvents();
            var tabs = Descendants(view).OfType<TabControl>().Single();
            Assert.Equal(["Reminder Runs", "History", "Needs Attention"],
                tabs.TabPages.Cast<TabPage>().Select(x => x.Text));
            var labels = Descendants(view).OfType<Label>().Select(x => x.Text).ToArray();
            Assert.Contains(labels, x => x.Contains("sending is unavailable", StringComparison.OrdinalIgnoreCase));
            var buttons = Descendants(view).OfType<Button>().Select(x => x.Text).ToArray();
            Assert.Contains("Approve Email", buttons);
            Assert.Contains("Approve SMS", buttons);
            Assert.Contains("Preview", buttons);
            Assert.Contains("Cancel Run", buttons);
            Assert.False(Assert.IsAssignableFrom<ScrollableControl>(view).AutoScroll);
            var runGrid = Descendants(view).OfType<DataGridView>()
                .Single(x => x.Columns.Contains("RunId"));
            Assert.Equal(
                new[] { "Kind", "Date", "Revision", "State", "Email", "Sms", "Issues", "Initiated" },
                runGrid.Columns.Cast<DataGridViewColumn>().Where(x => x.Visible).Select(x => x.Name));
            Assert.Equal(new[] { 116, 125, 50, 168, 131, 139, 150 },
                new[] { "Kind", "Date", "Revision", "State", "Email", "Sms", "Initiated" }
                    .Select(x => runGrid.Columns[x].Width));
            Assert.True(runGrid.Columns["State"].Width >
                TextRenderer.MeasureText("Review required", runGrid.Font).Width);
            Assert.True(runGrid.Columns["Email"].Width >
                TextRenderer.MeasureText("Independent", runGrid.Font).Width);
            Assert.True(runGrid.Columns["Email"].Width >
                TextRenderer.MeasureText("Unavailable", runGrid.Font).Width);
            Assert.Equal(DataGridViewAutoSizeColumnMode.Fill, runGrid.Columns["Issues"].AutoSizeMode);
            Assert.Equal("Review required",
                Assert.Single(runGrid.Rows.Cast<DataGridViewRow>()).Cells["State"].FormattedValue);
            var messageGrid = Descendants(view).OfType<DataGridView>()
                .Single(x => x.Columns.Contains("MessageId"));
            Assert.Equal(
                new[] { "Customer", "Channel", "Status", "Reason", "Destination", "Balance" },
                messageGrid.Columns.Cast<DataGridViewColumn>().Where(x => x.Visible).Select(x => x.Name));
            Assert.Equal(new[] { 319, 90, 125, 210, 260 },
                new[] { "Customer", "Channel", "Status", "Destination", "Balance" }
                    .Select(x => messageGrid.Columns[x].Width));
            Assert.Equal(DataGridViewAutoSizeColumnMode.Fill, messageGrid.Columns["Reason"].AutoSizeMode);
            var reviewGrids = Descendants(view).OfType<DataGridView>()
                .Where(x => x.Columns.Contains("PreparedUtc")).ToArray();
            Assert.Equal(2, reviewGrids.Length);
            Assert.All(reviewGrids, grid =>
            {
                Assert.Equal(typeof(DateTime), grid.Columns["PreparedUtc"].ValueType);
                Assert.Equal(typeof(CommunicationRecordState), grid.Columns["RecordState"].ValueType);
                Assert.Equal(DataGridViewColumnSortMode.Automatic, grid.Columns["Customer"].SortMode);
                Assert.Equal(DataGridViewSelectionMode.FullRowSelect, grid.SelectionMode);
                Assert.False(grid.MultiSelect);
                Assert.Equal("Prepared (UTC)", grid.Columns["PreparedUtc"].HeaderText);
                Assert.Equal(155, grid.Columns["PreparedUtc"].Width);
                Assert.Equal(120, grid.Columns["RunKind"].Width);
                Assert.Equal(95, grid.Columns["Channel"].Width);
                Assert.Equal(110, grid.Columns["Reason"].MinimumWidth);
                Assert.Equal(DataGridViewTriState.True,
                    grid.Columns["PreparedUtc"].DefaultCellStyle.WrapMode);
            });

            view.Size = new Size(1600, 900);
            view.PerformLayout();
            Assert.Equal(DockStyle.Fill, view.Dock);
        });
    }

    [Fact]
    public void Unavailable_cancelled_snapshot_is_explicit_and_disables_current_run_actions()
    {
        RunSta(() =>
        {
            using var view = (Control)CreateInternal("BinTracker.WinForms.CommunicationsView",
                new UnavailableSnapshotCommunicationService(), new FixedClock(), null, false);
            view.CreateControl();
            Application.DoEvents();

            var runs = Descendants(view).OfType<DataGridView>()
                .Single(x => x.Columns.Contains("RunId"));
            var row = Assert.Single(runs.Rows.Cast<DataGridViewRow>());
            Assert.Equal(CommunicationRunState.Cancelled, row.Cells["State"].Value);
            Assert.Equal("Unavailable", row.Cells["Email"].Value);
            Assert.Equal("Unavailable", row.Cells["Sms"].Value);
            Assert.Equal("Current snapshot unavailable", row.Cells["Issues"].Value);
            Assert.Contains(Descendants(view).OfType<Label>(), x =>
                x.Text.Contains("Cancelled run revision 3. Current snapshot unavailable", StringComparison.Ordinal));

            var buttons = Descendants(view).OfType<Button>().ToDictionary(x => x.Text);
            Assert.True(buttons["Prepare Manual Review"].Enabled);
            Assert.All(new[] { "Refresh Whole List", "Approve Email", "Approve SMS", "Preview", "Cancel Run" },
                text => Assert.False(buttons[text].Enabled));
        });
    }

    [Fact]
    public void History_and_attention_keep_typed_sorting_stable_selection_and_exact_preview_identity()
    {
        RunSta(() =>
        {
            var service = new ReviewCommunicationService();
            using var view = (Control)CreateInternal("BinTracker.WinForms.CommunicationsView",
                service, new FixedClock(), null, true);
            view.Size = new Size(1120, 640);
            view.CreateControl();
            view.PerformLayout();

            var tabs = Descendants(view).OfType<TabControl>().Single();
            Assert.Equal(1, tabs.SelectedIndex);
            var history = Descendants(tabs.TabPages[1]).OfType<DataGridView>().Single();
            var attention = Descendants(tabs.TabPages[2]).OfType<DataGridView>().Single();
            Assert.Equal(2, history.Rows.Count);
            Assert.Single(attention.Rows.Cast<DataGridViewRow>());
            Assert.Equal("AAA — Alpha", history.Rows[0].Cells["Customer"].Value);
            Assert.Contains(service.Alpha, service.PreviewIdentities);
            AssertTimestampRowsFit(history);
            AssertTimestampRowsFit(attention);

            var reloadPopulated = view.GetType().GetMethod("ReloadReviewListsAsync",
                BindingFlags.Instance | BindingFlags.NonPublic)!;
            Assert.IsAssignableFrom<Task>(reloadPopulated.Invoke(view, null)).GetAwaiter().GetResult();
            view.PerformLayout();
            Application.DoEvents();
            AssertTimestampRowsFit(history);
            AssertTimestampRowsFit(attention);

            Assert.Equal("Manual", history.Rows[0].Cells["RunKind"].FormattedValue);
            Assert.Equal("Scheduled", history.Rows[1].Cells["RunKind"].FormattedValue);
            history.Sort(history.Columns["PreparedUtc"], System.ComponentModel.ListSortDirection.Ascending);
            var ascendingPrepared = history.Rows.Cast<DataGridViewRow>()
                .Select(x => Assert.IsType<DateTime>(x.Cells["PreparedUtc"].Value)).ToArray();
            Assert.Equal(ascendingPrepared.Order(), ascendingPrepared);
            history.Sort(history.Columns["PreparedUtc"], System.ComponentModel.ListSortDirection.Descending);
            var descendingPrepared = history.Rows.Cast<DataGridViewRow>()
                .Select(x => Assert.IsType<DateTime>(x.Cells["PreparedUtc"].Value)).ToArray();
            Assert.Equal(descendingPrepared.OrderDescending(), descendingPrepared);
            history.Sort(history.Columns["Customer"], System.ComponentModel.ListSortDirection.Ascending);

            history.ClearSelection();
            history.Rows[1].Selected = true;
            history.CurrentCell = history.Rows[1].Cells["PreparedUtc"];
            Application.DoEvents();
            Assert.Equal(service.Zulu, service.LastPreviewIdentity);
            history.Sort(history.Columns["Customer"], System.ComponentModel.ListSortDirection.Descending);
            Assert.Equal(service.Zulu,
                Assert.IsType<CommunicationHistoryRecord>(history.SelectedRows[0].Tag).Identity);

            var historyBody = Assert.Single(Descendants(tabs.TabPages[1]).OfType<TextBox>(),
                x => x.Multiline && x.ReadOnly);
            var attentionBody = Assert.Single(Descendants(tabs.TabPages[2]).OfType<TextBox>(),
                x => x.Multiline && x.ReadOnly);
            var displayedBody = ReviewCommunicationService.PersistedLfBody.Replace("\n", Environment.NewLine,
                StringComparison.Ordinal);
            Assert.EndsWith(displayedBody, historyBody.Text, StringComparison.Ordinal);
            Assert.EndsWith(displayedBody, attentionBody.Text, StringComparison.Ordinal);
            Assert.All(service.PreviewBodies,
                body => Assert.Equal(ReviewCommunicationService.PersistedLfBody, body));
            Assert.Equal("No provider configured for this channel",
                attention.Rows[0].Cells["Reason"].Value);
            Assert.Contains("PROVIDER_SUPPRESSED",
                attention.Rows[0].Cells["Reason"].ToolTipText, StringComparison.Ordinal);
            Assert.Equal("2026-11-20\r\n03:00:00",
                history.Rows.Cast<DataGridViewRow>()
                    .Single(x => Assert.IsType<CommunicationHistoryRecord>(x.Tag).Identity == service.Alpha)
                    .Cells["PreparedUtc"].FormattedValue);
            Assert.DoesNotContain(history.Controls.OfType<HScrollBar>(), x => x.Visible);

            tabs.SelectedIndex = 2;
            view.PerformLayout();
            Application.DoEvents();
            Assert.DoesNotContain(attention.Controls.OfType<HScrollBar>(), x => x.Visible);

            service.IncludeZulu = false;
            var reload = view.GetType().GetMethod("ReloadReviewListsAsync",
                BindingFlags.Instance | BindingFlags.NonPublic)!;
            Assert.IsAssignableFrom<Task>(reload.Invoke(view, null)).GetAwaiter().GetResult();
            Assert.Empty(history.SelectedRows.Cast<DataGridViewRow>());
            Assert.True(string.IsNullOrEmpty(historyBody.Text));
        });
    }

    [Fact]
    public void Review_preview_preserves_a_body_that_contains_no_line_separators()
    {
        var method = typeof(CommunicationsView).GetMethod("NormalizeLineEndingsForWindowsControl",
            BindingFlags.Static | BindingFlags.NonPublic)!;

        Assert.Equal("verbatim persisted body", method.Invoke(null, ["verbatim persisted body"]));
    }

    [Fact]
    public void Communication_reason_presentation_keeps_plain_language_and_raw_diagnostics()
    {
        Assert.Equal("No outstanding containers", CommunicationReasonPresentation.Format(
            CommunicationEligibilityState.Skipped, CommunicationChannel.Email, "NO_POSITIVE_OUTSTANDING"));
        Assert.Equal("No provider configured for this channel", CommunicationReasonPresentation.Format(
            CommunicationEligibilityState.Blocked, CommunicationChannel.Sms, "PROVIDER_SUPPRESSED"));
        Assert.Equal("No saved email address", CommunicationReasonPresentation.Format(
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
    public void History_sort_fallback_orders_otherwise_identical_compound_identities_by_run_revision()
    {
        RunSta(() =>
        {
            var service = new ReviewCommunicationService(includeHistoricalRevision: true);
            using var view = (Control)CreateInternal("BinTracker.WinForms.CommunicationsView",
                service, new FixedClock(), null, true);
            view.CreateControl();
            var tabs = Descendants(view).OfType<TabControl>().Single();
            var history = Descendants(tabs.TabPages[1]).OfType<DataGridView>().Single();

            history.Sort(history.Columns["Customer"], System.ComponentModel.ListSortDirection.Ascending);
            Assert.Equal(new long[] { 1, 2 }, HistoricalAlphaRevisions(history, service.Alpha.MessageId));

            history.Sort(history.Columns["Customer"], System.ComponentModel.ListSortDirection.Descending);
            Assert.Equal(new long[] { 2, 1 }, HistoricalAlphaRevisions(history, service.Alpha.MessageId));
        });
    }

    [Fact]
    public void Communications_settings_exposes_five_shallow_pages_and_independent_operator_permissions()
    {
        RunSta(() =>
        {
            using var form = (Form)CreateInternal("BinTracker.WinForms.CommunicationSettingsForm",
                new EmptyCommunicationSettingsService());
            var tabs = Descendants(form).OfType<TabControl>().Single();
            Assert.Equal(["General", "Email", "SMS", "Schedule", "Permissions"],
                tabs.TabPages.Cast<TabPage>().Select(x => x.Text));
            Assert.True(form.MinimumSize.Width <= 1280);
            Assert.True(form.MinimumSize.Height <= 720);

            using var editor = (Form)CreateInternal("BinTracker.WinForms.PermissionEditorForm",
                "operator", true, false);
            var checks = Descendants(editor).OfType<CheckBox>().ToArray();
            Assert.Equal(2, checks.Length);
            Assert.True(checks.Single(x => x.Text.Contains("manual", StringComparison.OrdinalIgnoreCase)).Checked);
            Assert.False(checks.Single(x => x.Text.Contains("scheduled", StringComparison.OrdinalIgnoreCase)).Checked);
        });
    }

    private static object CreateInternal(string name, params object?[] arguments)
    {
        var type = typeof(CustomersView).Assembly.GetType(name, throwOnError: true)!;
        return Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
            binder: null, args: arguments, culture: null)!;
    }

    private static void AssertTimestampRowsFit(DataGridView grid)
    {
        Assert.NotEmpty(grid.Rows.Cast<DataGridViewRow>());
        Assert.All(grid.Rows.Cast<DataGridViewRow>(), row =>
        {
            var cell = row.Cells["PreparedUtc"];
            var formatted = Assert.IsType<string>(cell.FormattedValue);
            Assert.Contains("\r\n", formatted, StringComparison.Ordinal);
            var preferredCellSize = cell.PreferredSize;
            var preferredRowHeight = row.GetPreferredHeight(
                row.Index, DataGridViewAutoSizeRowMode.AllCells, fixedWidth: true);
            var requiredHeight = Math.Max(preferredCellSize.Height, preferredRowHeight);
            Assert.Equal(requiredHeight, row.Height);
        });
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }

    private static long[] HistoricalAlphaRevisions(DataGridView grid, Guid messageId) =>
        grid.Rows.Cast<DataGridViewRow>()
            .Select(x => Assert.IsType<CommunicationHistoryRecord>(x.Tag))
            .Where(x => x.Identity.MessageId == messageId)
            .Select(x => x.Identity.RunRevision)
            .ToArray();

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

    private sealed class ReviewRequiredRunCommunicationService : ICommunicationService
    {
        private static readonly Guid RunId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly CommunicationRunSummary Run = new(
            RunId, CommunicationRunKind.Manual, CommunicationRunState.ReviewRequired,
            new DateOnly(2026, 11, 20), 2, 0, 0, 0, 0, "Operator",
            new DateTime(2026, 11, 20, 1, 2, 3, DateTimeKind.Utc), true);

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
        public CommunicationRecordIdentity? LastPreviewIdentity { get; private set; }
        public List<CommunicationRecordIdentity> PreviewIdentities { get; } = [];
        public List<string> PreviewBodies { get; } = [];
        public bool IncludeZulu { get; set; } = true;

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
                if (IncludeZulu)
                    records.Add(Record(Zulu, "ZZZ", "Zulu", CommunicationChannel.Email,
                        CommunicationRecordState.Blocked, CommunicationEligibilityState.Blocked, "PROVIDER_SUPPRESSED"));
                return records;
            }
        }

        public Task<IReadOnlyList<CommunicationRunSummary>> GetRunsAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationRunSummary>>([]);
        public Task<CommunicationRunDetail> GetRunAsync(Guid runId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetHistoryAsync(int? customerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(History);
        public Task<IReadOnlyList<CommunicationHistoryRecord>> GetNeedsAttentionAsync(int? customerId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<CommunicationHistoryRecord>>(History
                .Where(x => x.Eligibility is CommunicationEligibilityState.Blocked or CommunicationEligibilityState.Held)
                .ToArray());
        public Task<CommunicationPreview> GetPreviewAsync(CommunicationRecordIdentity identity, CancellationToken cancellationToken = default)
        {
            LastPreviewIdentity = identity;
            PreviewIdentities.Add(identity);
            PreviewBodies.Add(PersistedLfBody);
            var record = Assert.Single(History, x => x.Identity == identity);
            return Task.FromResult(new CommunicationPreview(
                identity.RunId, identity.MessageId, identity.RunRevision, record.RunKind, record.RunState,
                record.BusinessDate, record.PreparedUtc, record.CustomerId, record.CustomerCode,
                record.CustomerName, record.Channel, record.Eligibility, record.ReasonCode,
                record.Destination, "Persisted subject", PersistedLfBody,
                "draft-v1", 1, new string('A', 64), []));
        }
        public Task<CommunicationCommandResult> PrepareAsync(PrepareCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> RefreshAsync(RefreshCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> ApproveAsync(ApproveCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationCommandResult> CancelAsync(CancelCommunicationRunRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        private CommunicationHistoryRecord Record(
            CommunicationRecordIdentity identity, string code, string name, CommunicationChannel channel,
            CommunicationRecordState state, CommunicationEligibilityState eligibility, string? reason) =>
            new(identity, code == "AAA" ? CommunicationRunKind.Manual : CommunicationRunKind.Scheduled,
                CommunicationRunState.ReviewRequired,
                new DateOnly(2026, 11, 20),
                new DateTime(2026, 11, 20, code == "AAA" ? 3 : 4, 0, 0, DateTimeKind.Utc),
                code == "AAA" ? 1 : 2, code, name, channel, state, eligibility, reason,
                channel == CommunicationChannel.Email ? "alpha@example.test" : "0400000000");
    }

    private sealed class EmptyCommunicationSettingsService : ICommunicationSettingsService
    {
        public Task<CommunicationSettingsModel> GetAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CommunicationPermissionModel>> GetPermissionsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationSettingsModel> SaveAsync(SaveCommunicationSettingsRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CommunicationPermissionModel> SavePermissionAsync(SaveCommunicationPermissionRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<NewCustomerCommunicationDefaults> GetNewCustomerDefaultsAsync(CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
