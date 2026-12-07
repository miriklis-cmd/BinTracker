using BinTracker.Core;
using BinTracker.Services;

namespace BinTracker.WinForms;

public sealed class ImportReviewIssuesForm : BinTrackerForm
{
    private readonly ExcelImportAnalysis analysis;
    private readonly IReadOnlyList<ImportWorksheetMapping> mappings;
    private readonly IReadOnlyList<CustomerListRow> existingCustomers;
    private readonly IReadOnlyList<ContainerTypeListRow> containerTypes;
    private readonly IReadOnlyList<BalanceRow> currentBalances;
    private readonly IReadOnlyDictionary<string, int> containerMappings;
    private readonly ListBox issues = new() { Dock = DockStyle.Fill };
    private readonly TextBox detail = new()
    {
        Dock = DockStyle.Fill,
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        Font = new Font("Consolas", 9F)
    };
    private readonly ComboBox sourceChoice = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 210
    };
    private readonly NumericUpDown openingValue = new()
    {
        Minimum = int.MinValue,
        Maximum = int.MaxValue,
        ThousandsSeparator = true,
        Width = 130
    };
    private readonly TextBox reason = new() { Width = 330, MaxLength = 500 };
    private readonly Button apply = new() { Text = "Apply repair", Width = 150, Height = 36 };
    private readonly Label result = new()
    {
        AutoSize = true,
        MaximumSize = new Size(820, 0),
        ForeColor = Color.FromArgb(45, 95, 55)
    };

    private readonly Dictionary<string, ImportTypeMismatchResolution> typeResolutions;
    private readonly Dictionary<string, ImportSourceConflictResolution> sourceResolutions;
    private readonly Dictionary<string, ImportMissingBroughtForwardResolution> openingResolutions;
    private readonly Dictionary<string, ImportExistingCustomerDecision> existingDecisions;
    private readonly List<IssueItem> items = [];

    public IReadOnlyDictionary<string, ImportTypeMismatchResolution> TypeMismatchResolutions =>
        typeResolutions;
    public IReadOnlyDictionary<string, ImportSourceConflictResolution> SourceConflictResolutions =>
        sourceResolutions;
    public IReadOnlyDictionary<string, ImportMissingBroughtForwardResolution> MissingBroughtForwardResolutions =>
        openingResolutions;
    public IReadOnlyDictionary<string, ImportExistingCustomerDecision> ExistingCustomerDecisions =>
        existingDecisions;

    public ImportReviewIssuesForm(
        ExcelImportAnalysis analysis,
        IReadOnlyList<ImportWorksheetMapping> mappings,
        IReadOnlyList<CustomerListRow> existingCustomers,
        IReadOnlyList<ContainerTypeListRow> containerTypes,
        IReadOnlyList<BalanceRow> currentBalances,
        IReadOnlyDictionary<string, int> containerMappings,
        ImportReviewIssueResolutions currentResolutions,
        IReadOnlyDictionary<string, ImportExistingCustomerDecision> currentExistingDecisions)
    {
        this.analysis = analysis;
        this.mappings = mappings;
        this.existingCustomers = existingCustomers;
        this.containerTypes = containerTypes;
        this.currentBalances = currentBalances;
        this.containerMappings = containerMappings;
        typeResolutions = new(currentResolutions.TypeMismatches, StringComparer.OrdinalIgnoreCase);
        sourceResolutions = new(currentResolutions.SourceConflicts, StringComparer.OrdinalIgnoreCase);
        openingResolutions = new(currentResolutions.MissingBroughtForwards, StringComparer.OrdinalIgnoreCase);
        existingDecisions = new(currentExistingDecisions, StringComparer.OrdinalIgnoreCase);

        Text = "Resolve Excel import Review issues";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(980, 650);
        Size = new Size(1120, 760);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(16)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 285F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var heading = new Label
        {
            Text = "Resolve blocking Review issues",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 10)
        };
        root.Controls.Add(heading, 0, 0);
        root.SetColumnSpan(heading, 2);
        root.Controls.Add(issues, 0, 1);
        root.Controls.Add(detail, 1, 1);

        var repair = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = true,
            Padding = new Padding(0, 10, 0, 4)
        };
        repair.Controls.Add(new Label { Text = "Source:", AutoSize = true, Margin = new Padding(0, 9, 4, 0) });
        repair.Controls.Add(sourceChoice);
        repair.Controls.Add(new Label { Text = "Verified B/Fwd:", AutoSize = true, Margin = new Padding(12, 9, 4, 0) });
        repair.Controls.Add(openingValue);
        repair.Controls.Add(new Label { Text = "Reason:", AutoSize = true, Margin = new Padding(12, 9, 4, 0) });
        repair.Controls.Add(reason);
        repair.Controls.Add(apply);
        root.Controls.Add(repair, 0, 2);
        root.SetColumnSpan(repair, 2);

        var footer = new TableLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, ColumnCount = 2 };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        footer.Controls.Add(result, 0, 0);
        var done = new Button { Text = "Done", Width = 110, Height = 36, DialogResult = DialogResult.OK };
        footer.Controls.Add(done, 1, 0);
        root.Controls.Add(footer, 0, 3);
        root.SetColumnSpan(footer, 2);
        Controls.Add(root);
        AcceptButton = done;

        issues.SelectedIndexChanged += (_, _) => ShowSelected();
        apply.Click += (_, _) => ApplySelected();
        RebuildIssues();
    }

    private ImportReviewIssueResolutions Resolutions() => new(
        typeResolutions,
        sourceResolutions,
        openingResolutions);

    private void RebuildIssues(string? selectKey = null)
    {
        items.Clear();
        var plan = ExcelImportReviewPlanner.Build(
            analysis, mappings, existingCustomers, Resolutions());
        var reconciliation = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, plan, containerTypes, currentBalances,
            containerMappings, null, existingDecisions, Resolutions());

        foreach (var pair in plan.ValidatedIssueResolutions.StaleTypeMismatches)
        {
            var customer = plan.Customers.FirstOrDefault(x =>
                ImportReviewIssueResolutions.CustomerKey(x.CustomerCode)
                    .Equals(pair.Key, StringComparison.OrdinalIgnoreCase));
            items.Add(new IssueItem(
                IssueKind.StaleTypeMismatch,
                pair.Key,
                customer?.CustomerCode ?? pair.Value.CustomerCode,
                customer,
                null));
        }

        foreach (var customer in plan.Customers.Where(x =>
                     x.Status is ImportCustomerReviewStatus.TypeMismatch or
                         ImportCustomerReviewStatus.SourceConflict))
        {
            items.Add(new IssueItem(
                customer.Status == ImportCustomerReviewStatus.TypeMismatch
                    ? IssueKind.TypeMismatch
                    : IssueKind.SourceConflict,
                ImportReviewIssueResolutions.CustomerKey(customer.CustomerCode),
                customer.CustomerCode,
                customer,
                null));
        }

        foreach (var row in reconciliation.Rows.Where(x => !x.IsReady))
        {
            var parentKey = ImportReviewIssueResolutions.CustomerKey(row.CustomerCode);
            if (items.Any(x => x.Key.Equals(parentKey, StringComparison.OrdinalIgnoreCase)))
                continue;
            items.Add(new IssueItem(
                row.Status == ImportBalanceReconciliationStatus.MissingBroughtForward
                    ? IssueKind.MissingBroughtForward
                    : IssueKind.IndependentBalance,
                ImportReviewIssueResolutions.BalanceKey(
                    row.CustomerCode, row.SourceWorksheet, row.SourceRow),
                row.CustomerCode,
                null,
                row));
        }

        issues.DataSource = null;
        issues.DataSource = items;
        if (selectKey is not null)
        {
            var index = items.FindIndex(x => x.Key.Equals(selectKey, StringComparison.OrdinalIgnoreCase));
            if (index >= 0) issues.SelectedIndex = index;
        }
        if (items.Count == 0)
        {
            detail.Text = "No supported blocking issues remain. Close this window to re-review the complete plan.";
            apply.Enabled = false;
        }
    }

    private void ShowSelected()
    {
        if (issues.SelectedItem is not IssueItem item)
            return;

        sourceChoice.Visible = item.Kind == IssueKind.SourceConflict;
        openingValue.Visible = item.Kind == IssueKind.MissingBroughtForward;
        reason.Visible = item.Kind == IssueKind.MissingBroughtForward;
        apply.Enabled = item.Kind != IssueKind.IndependentBalance;
        apply.Text = item.Kind == IssueKind.StaleTypeMismatch
            ? "Clear stale repair"
            : "Apply repair";
        sourceChoice.Items.Clear();
        reason.Text = string.Empty;

        var snapshots = RelatedSnapshots(item.CustomerCode);
        var sourceSheets = mappings
            .Where(x => x.Role == ImportWorksheetRole.Source)
            .Select(x => x.Worksheet)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var entries = analysis.CustomerCandidates
            .Where(x => sourceSheets.Contains(x.Worksheet))
            .Where(x => SameCustomer(x.CustomerCode, item.CustomerCode))
            .OrderBy(x => x.Worksheet)
            .ThenBy(x => x.SourceCell)
            .Select(x => $"  {x.Worksheet} {x.SourceCell}: {x.CustomerCode} ({x.CustomerType})")
            .ToList();
        var balances = snapshots.Select(x =>
            $"  {x.Worksheet} {x.SourceRow}: B/Fwd={Value(x.BroughtForward)}, OUT={x.Out ?? 0}, IN={x.In ?? 0}, Total={Value(x.ExcelTotal)}")
            .ToList();

        detail.Text =
            $"Customer: {item.CustomerCode}{Environment.NewLine}" +
            $"Issue: {item}{Environment.NewLine}{Environment.NewLine}" +
            "Source entries:" + Environment.NewLine +
            (entries.Count == 0 ? "  none" : string.Join(Environment.NewLine, entries)) +
            Environment.NewLine + Environment.NewLine +
            "Affected balances and movements:" + Environment.NewLine +
            (balances.Count == 0 ? "  none" : string.Join(Environment.NewLine, balances));

        if (item.Kind == IssueKind.StaleTypeMismatch &&
            typeResolutions.TryGetValue(item.Key, out var staleResolution))
        {
            detail.AppendText(
                $"{Environment.NewLine}{Environment.NewLine}Saved repair expected customer " +
                $"#{staleResolution.ExistingCustomerId} with type {staleResolution.ExistingCustomerType}, " +
                "but that exact live mismatch no longer exists. Clear the stale repair here, then explicitly reconfirm the current live match in Review. Execution remains blocked until this is resolved.");
        }
        else if (item.Kind == IssueKind.TypeMismatch && item.Customer is not null)
        {
            detail.AppendText(
                $"{Environment.NewLine}{Environment.NewLine}Repair result: confirm exact existing customer " +
                $"#{item.Customer.ExistingCustomerId} {item.Customer.ExistingCustomerName} and retain its " +
                $"{item.Customer.ExistingCustomerType} type. To change master type, cancel the wizard and use the authorised Customers editor, then re-analyse/re-review.");
        }
        else if (item.Kind == IssueKind.SourceConflict)
        {
            var actualSheets = analysis.CustomerCandidates
                .Where(x => sourceSheets.Contains(x.Worksheet))
                .Where(x => SameCustomer(x.CustomerCode, item.CustomerCode))
                .Select(x => x.Worksheet)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x)
                .ToArray();
            sourceChoice.Items.Clear();
            sourceChoice.Items.AddRange(actualSheets);
            if (sourceChoice.Items.Count > 0) sourceChoice.SelectedIndex = 0;
            detail.AppendText(
                $"{Environment.NewLine}{Environment.NewLine}Repair result: include only the selected source. " +
                "The repair remains blocked if excluded rows contain distinct movements or an incompatible snapshot.");
        }
        else if (item.Kind == IssueKind.MissingBroughtForward && item.Balance is not null)
        {
            openingValue.Value = 0;
            detail.AppendText(
                $"{Environment.NewLine}{Environment.NewLine}Repair result: use an explicitly verified opening value " +
                "(zero is deliberate, not a default), recalculate the target, and preserve the reason/source in ImportRun provenance.");
        }
        else
        {
            detail.AppendText(
                $"{Environment.NewLine}{Environment.NewLine}This is an independent matching/reconciliation problem. " +
                "It remains visible after parent repairs and must be resolved through its existing Review action.");
        }
    }

    private void ApplySelected()
    {
        if (issues.SelectedItem is not IssueItem item)
            return;

        if (item.Kind == IssueKind.StaleTypeMismatch)
        {
            typeResolutions.Remove(item.Key);
            existingDecisions.Remove(item.CustomerCode);
            result.ForeColor = Color.FromArgb(45, 95, 55);
            result.Text =
                $"Cleared stale type repair for {item.CustomerCode}. The current live match must now be explicitly reconfirmed.";
            RebuildIssues(item.Key);
            return;
        }

        if (item.Kind == IssueKind.TypeMismatch && item.Customer is not null &&
            item.Customer.ExistingCustomerId.HasValue && item.Customer.ExistingCustomerType.HasValue)
        {
            typeResolutions[item.Key] = new ImportTypeMismatchResolution(
                item.CustomerCode,
                item.Customer.ExistingCustomerId.Value,
                item.Customer.ExistingCustomerType.Value);
            existingDecisions[item.CustomerCode] = new ImportExistingCustomerDecision(
                item.CustomerCode,
                ImportExistingCustomerDecisionAction.AcceptMatch,
                item.Customer.ExistingCustomerId,
                item.Customer.ExistingCustomerName,
                item.Customer.ExistingCustomerName);
            result.Text = $"Confirmed {item.Customer.ExistingCustomerName}; BinTracker type {item.Customer.ExistingCustomerType} retained.";
            RebuildIssues(item.Key);
            return;
        }

        if (item.Kind == IssueKind.SourceConflict && sourceChoice.SelectedItem is string worksheet)
        {
            sourceResolutions[item.Key] = new ImportSourceConflictResolution(item.CustomerCode, worksheet);
            var replanned = ExcelImportReviewPlanner.Build(
                analysis, mappings, existingCustomers, Resolutions());
            var row = replanned.Customers.FirstOrDefault(x => SameCustomer(x.CustomerCode, item.CustomerCode));
            if (row is null || row.Status == ImportCustomerReviewStatus.SourceConflict)
            {
                sourceResolutions.Remove(item.Key);
                result.ForeColor = Color.Firebrick;
                result.Text = "Selection blocked: excluded source data contains distinct movements or an incompatible snapshot. No decision was saved.";
                return;
            }

            result.ForeColor = Color.FromArgb(45, 95, 55);
            result.Text = $"Selected {worksheet}; other source entries for {item.CustomerCode} are excluded after safe-plan validation.";
            RebuildIssues(item.Key);
            return;
        }

        if (item.Kind == IssueKind.MissingBroughtForward && item.Balance is not null)
        {
            var explanation = reason.Text.Trim();
            if (explanation.Length == 0)
            {
                result.ForeColor = Color.Firebrick;
                result.Text = "A reason is required for the verified opening value.";
                return;
            }

            openingResolutions[item.Key] = new ImportMissingBroughtForwardResolution(
                item.CustomerCode,
                item.Balance.SourceWorksheet,
                item.Balance.SourceRow,
                decimal.ToInt32(openingValue.Value),
                explanation);
            result.ForeColor = Color.FromArgb(45, 95, 55);
            result.Text = $"Verified B/Fwd {openingValue.Value:N0} saved for this wizard session; reconciliation was recalculated.";
            RebuildIssues(item.Key);
        }
    }

    private List<ImportSnapshotCandidate> RelatedSnapshots(string customerCode) =>
        analysis.SnapshotCandidates
            .Where(x => SameCustomer(x.CustomerCode, customerCode))
            .OrderBy(x => x.Worksheet)
            .ThenBy(x => x.SourceRow)
            .ToList();

    private static bool SameCustomer(string left, string right) =>
        ImportReviewIssueResolutions.CustomerKey(
            LegacyBuyerParser.Parse(left).CustomerCode) ==
        ImportReviewIssueResolutions.CustomerKey(
            LegacyBuyerParser.Parse(right).CustomerCode);

    private static string Value(int? value) => value?.ToString() ?? "missing";

    private enum IssueKind
    {
        TypeMismatch,
        StaleTypeMismatch,
        SourceConflict,
        MissingBroughtForward,
        IndependentBalance
    }

    private sealed record IssueItem(
        IssueKind Kind,
        string Key,
        string CustomerCode,
        ImportCustomerReviewRow? Customer,
        ImportBalanceReconciliationRow? Balance)
    {
        public override string ToString() => Kind switch
        {
            IssueKind.TypeMismatch => $"{CustomerCode} — type mismatch",
            IssueKind.StaleTypeMismatch => $"{CustomerCode} — stale type repair (clear and re-review)",
            IssueKind.SourceConflict => $"{CustomerCode} — source conflict",
            IssueKind.MissingBroughtForward => $"{CustomerCode} — B/Fwd missing ({Balance?.SourceWorksheet} {Balance?.SourceRow})",
            _ => $"{CustomerCode} — {Balance?.Status} ({Balance?.SourceWorksheet} {Balance?.SourceRow})"
        };
    }
}
