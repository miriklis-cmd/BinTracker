using BinTracker.Core;
using BinTracker.Services;
using Xunit;

namespace BinTracker.UnitTests;

public sealed class ImportReviewIssueResolutionTests
{
    [Fact]
    public void Kay_type_mismatch_reproduces_177_of_178_ready_then_releases_final_balance()
    {
        var snapshots = Enumerable.Range(2, 177)
            .Select(row => Snapshot(
                "Update Account", "OTHER", CustomerType.Account,
                row.ToString(), 0, 0, 0, 0))
            .Append(Snapshot(
                "Update Account", "KAY", CustomerType.Account,
                "179", 0, 0, 0, 0))
            .ToArray();
        var analysis = Analysis(
            [
                Candidate("Update Account", "OTHER", CustomerType.Account, "A2"),
                Candidate("Update Account", "KAY", CustomerType.Account, "A179")
            ],
            snapshots);
        var mappings = Mappings("Update Account");
        var existing = new[]
        {
            new CustomerListRow(41, "Other", "OTHER", CustomerType.Account, true, 0),
            new CustomerListRow(42, "KAY", "KAY", CustomerType.CashCod, true, 0)
        };

        var confirmed = new Dictionary<string, ImportExistingCustomerDecision>
        {
            ["OTHER"] = new(
                "OTHER", ImportExistingCustomerDecisionAction.AcceptMatch,
                41, "OTHER", "Other")
        };

        var blockedReview = ExcelImportReviewPlanner.Build(analysis, mappings, existing);
        var blocked = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, blockedReview, Containers(), [],
            existingCustomerDecisions: confirmed);

        Assert.Equal(1, blockedReview.TypeMismatchCount);
        Assert.Equal(177, blocked.ReadyCount);
        Assert.Equal(1, blocked.UnresolvedCustomerCount);

        var key = ImportReviewIssueResolutions.CustomerKey("KAY");
        var resolutions = new ImportReviewIssueResolutions(
            new Dictionary<string, ImportTypeMismatchResolution>
            {
                [key] = new("KAY", 42, CustomerType.CashCod)
            },
            new Dictionary<string, ImportSourceConflictResolution>(),
            new Dictionary<string, ImportMissingBroughtForwardResolution>());
        confirmed["KAY"] = new(
            "KAY", ImportExistingCustomerDecisionAction.AcceptMatch,
            42, "KAY", "KAY");

        var review = ExcelImportReviewPlanner.Build(
            analysis, mappings, existing, resolutions);
        var ready = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, review, Containers(), [],
            existingCustomerDecisions: confirmed,
            issueResolutions: resolutions);

        Assert.Equal(0, review.TypeMismatchCount);
        var kay = Assert.Single(review.Customers, x => x.CustomerCode == "KAY");
        Assert.Equal(CustomerType.CashCod, kay.ExistingCustomerType);
        Assert.Equal(178, ready.ReadyCount);
        Assert.False(ready.HasBlockingIssues);
    }

    [Fact]
    public void Combined_review_repairs_parent_issues_rechecks_three_dependents_and_verifies_zero_opening()
    {
        var analysis = Analysis(
            [
                Candidate("Update Account", "MISMATCH", CustomerType.Account, "A2"),
                Candidate("Update Account", "JOP", CustomerType.Account, "A3"),
                Candidate("Update Cash", "JOP", CustomerType.CashCod, "A3"),
                Candidate("Update Account", "MISS", CustomerType.Account, "A4")
            ],
            [
                Snapshot("Update Account", "MISMATCH", CustomerType.Account, "2", 2, 0, 0, 2),
                Snapshot("Update Account", "JOP", CustomerType.Account, "3", 4, 1, 0, 5),
                Snapshot("Update Cash", "JOP", CustomerType.CashCod, "3", null, 0, 0, null),
                Snapshot("Update Account", "MISS", CustomerType.Account, "4", null, 0, 0, 0)
            ]);
        var mappings = Mappings("Update Account", "Update Cash");
        var existing = new[]
        {
            new CustomerListRow(1, "Mismatch", "MISMATCH", CustomerType.CashCod, true, 0),
            new CustomerListRow(2, "JOP", "JOP", CustomerType.Account, true, 0),
            new CustomerListRow(3, "Missing", "MISS", CustomerType.Account, true, 0)
        };

        var initialReview = ExcelImportReviewPlanner.Build(analysis, mappings, existing);
        var initial = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, initialReview, Containers(), []);

        Assert.Equal(1, initialReview.TypeMismatchCount);
        Assert.Equal(1, initialReview.SourceConflictCount);
        Assert.Equal(3, initial.UnresolvedCustomerCount);
        Assert.Equal(1, initial.MissingBroughtForwardCount);

        var mismatchKey = ImportReviewIssueResolutions.CustomerKey("MISMATCH");
        var jopKey = ImportReviewIssueResolutions.CustomerKey("JOP");
        var missingKey = ImportReviewIssueResolutions.BalanceKey(
            "MISS", "Update Account", "4");
        var resolutions = new ImportReviewIssueResolutions(
            new Dictionary<string, ImportTypeMismatchResolution>
            {
                [mismatchKey] = new("MISMATCH", 1, CustomerType.CashCod)
            },
            new Dictionary<string, ImportSourceConflictResolution>
            {
                [jopKey] = new("JOP", "Update Account")
            },
            new Dictionary<string, ImportMissingBroughtForwardResolution>
            {
                [missingKey] = new(
                    "MISS", "Update Account", "4", 0,
                    "Verified against signed opening schedule")
            });
        var decisions = existing.ToDictionary(
            x => x.CustomerCode,
            x => new ImportExistingCustomerDecision(
                x.CustomerCode,
                ImportExistingCustomerDecisionAction.AcceptMatch,
                x.Id,
                x.Name,
                x.Name),
            StringComparer.OrdinalIgnoreCase);

        var repairedReview = ExcelImportReviewPlanner.Build(
            analysis, mappings, existing, resolutions);
        var repaired = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, repairedReview, Containers(), [],
            existingCustomerDecisions: decisions,
            issueResolutions: resolutions);

        Assert.False(repairedReview.HasBlockingCustomerConflicts);
        Assert.Equal(
            "Update Account",
            repairedReview.ValidatedIssueResolutions.SourceConflicts[jopKey].SelectedWorksheet);
        Assert.Equal(3, repaired.ReadyCount);
        Assert.False(repaired.HasBlockingIssues);
        var verified = Assert.Single(repaired.Rows, x => x.CustomerCode == "MISS");
        Assert.True(verified.BroughtForwardWasVerified);
        Assert.Equal(0, verified.ExcelBroughtForward);
        Assert.Equal("Verified against signed opening schedule", verified.BroughtForwardVerificationReason);

        var unsafeAnalysis = analysis with
        {
            SnapshotCandidates = analysis.SnapshotCandidates
                .Select(x => x.CustomerCode == "JOP" && x.Worksheet == "Update Cash"
                    ? x with { Out = 1, ExcelTotal = 1 }
                    : x)
                .ToArray()
        };
        var unsafeReview = ExcelImportReviewPlanner.Build(
            unsafeAnalysis, mappings, existing, resolutions);
        Assert.Equal(1, unsafeReview.SourceConflictCount);
    }

    [Fact]
    public void Same_type_source_selection_is_inapplicable_and_cannot_discard_distinct_movement()
    {
        var analysis = Analysis(
            [
                Candidate("Sheet A", "SAME", CustomerType.Account, "A2"),
                Candidate("Sheet B", "SAME", CustomerType.Account, "A2")
            ],
            [
                Snapshot("Sheet A", "SAME", CustomerType.Account, "2", 5, 0, 0, 5),
                Snapshot("Sheet B", "SAME", CustomerType.Account, "2", 5, 2, 0, 7)
            ]);
        var mappings = Mappings("Sheet A", "Sheet B");
        var existing = new[]
        {
            new CustomerListRow(7, "Same", "SAME", CustomerType.Account, true, 0)
        };
        var key = ImportReviewIssueResolutions.CustomerKey("SAME");
        var resolutions = new ImportReviewIssueResolutions(
            new Dictionary<string, ImportTypeMismatchResolution>(),
            new Dictionary<string, ImportSourceConflictResolution>
            {
                [key] = new("SAME", "Sheet A")
            },
            new Dictionary<string, ImportMissingBroughtForwardResolution>());
        var decisions = new Dictionary<string, ImportExistingCustomerDecision>
        {
            ["SAME"] = new(
                "SAME", ImportExistingCustomerDecisionAction.AcceptMatch,
                7, "SAME", "Same")
        };

        var review = ExcelImportReviewPlanner.Build(
            analysis, mappings, existing, resolutions);
        var reconciliation = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, review, Containers(), [],
            existingCustomerDecisions: decisions,
            issueResolutions: resolutions);

        Assert.Empty(review.ValidatedIssueResolutions.SourceConflicts);
        Assert.Equal(2, review.SnapshotRowCount);
        Assert.Equal(2, reconciliation.Rows.Count);
        Assert.Contains(reconciliation.Rows, x => x.SourceWorksheet == "Sheet B" && x.ExcelOut == 2);
    }

    [Fact]
    public void Type_repair_is_invalid_when_exact_live_customer_saved_type_changes()
    {
        var analysis = Analysis(
            [Candidate("Update Account", "KAY", CustomerType.Account, "A2")],
            [Snapshot("Update Account", "KAY", CustomerType.Account, "2", 0, 0, 0, 0)]);
        var mappings = Mappings("Update Account");
        var key = ImportReviewIssueResolutions.CustomerKey("KAY");
        var resolutions = new ImportReviewIssueResolutions(
            new Dictionary<string, ImportTypeMismatchResolution>
            {
                [key] = new("KAY", 42, CustomerType.CashCod)
            },
            new Dictionary<string, ImportSourceConflictResolution>(),
            new Dictionary<string, ImportMissingBroughtForwardResolution>());

        var review = ExcelImportReviewPlanner.Build(
            analysis,
            mappings,
            [new CustomerListRow(42, "KAY", "KAY", CustomerType.Account, true, 0)],
            resolutions);

        Assert.Empty(review.ValidatedIssueResolutions.TypeMismatches);
    }

    [Fact]
    public void Populated_duplicate_matching_is_one_to_one_and_excess_rows_are_retained()
    {
        var candidates = new[]
        {
            Candidate("Update Account", "JOP", CustomerType.Account, "A2"),
            Candidate("Update Cash", "JOP", CustomerType.CashCod, "A2")
        };
        var selected = Snapshot(
            "Update Account", "JOP", CustomerType.Account, "2", 4, 1, 0, 5);
        var excluded = Snapshot(
            "Update Cash", "JOP", CustomerType.CashCod, "2", 4, 1, 0, 5);
        var mappings = Mappings("Update Account", "Update Cash");
        var existing = new[]
        {
            new CustomerListRow(2, "JOP", "JOP", CustomerType.Account, true, 0)
        };
        var jopKey = ImportReviewIssueResolutions.CustomerKey("JOP");
        var resolutions = new ImportReviewIssueResolutions(
            new Dictionary<string, ImportTypeMismatchResolution>(),
            new Dictionary<string, ImportSourceConflictResolution>
            {
                [jopKey] = new("JOP", "Update Account")
            },
            new Dictionary<string, ImportMissingBroughtForwardResolution>());

        var safeAnalysis = Analysis(candidates, [selected, excluded]);
        var safeReview = ExcelImportReviewPlanner.Build(
            safeAnalysis, mappings, existing, resolutions);
        var confirmed = new Dictionary<string, ImportExistingCustomerDecision>
        {
            ["JOP"] = new(
                "JOP", ImportExistingCustomerDecisionAction.AcceptMatch,
                2, "JOP", "JOP")
        };
        var safeReconciliation = ImportBalanceReconciliationPlanner.Build(
            safeAnalysis, mappings, safeReview, Containers(), [],
            existingCustomerDecisions: confirmed,
            issueResolutions: resolutions);

        Assert.Equal("Update Account", safeReview.ValidatedIssueResolutions.SourceConflicts[jopKey].SelectedWorksheet);
        Assert.Equal(1, safeReview.SnapshotRowCount);
        Assert.Equal(1, safeReconciliation.ReadyCount);

        var excessAnalysis = Analysis(candidates, [selected, excluded, excluded with { SourceRow = "3" }]);
        var excessReview = ExcelImportReviewPlanner.Build(
            excessAnalysis, mappings, existing, resolutions);
        var excessReconciliation = ImportBalanceReconciliationPlanner.Build(
            excessAnalysis, mappings, excessReview, Containers(), [],
            existingCustomerDecisions: confirmed,
            issueResolutions: resolutions);

        Assert.Empty(excessReview.ValidatedIssueResolutions.SourceConflicts);
        Assert.Equal(1, excessReview.SourceConflictCount);
        Assert.Equal(3, excessReview.SnapshotRowCount);
        Assert.Equal(3, excessReconciliation.UnresolvedCustomerCount);
        Assert.Contains(excessReconciliation.Rows, x =>
            x.SourceWorksheet == "Update Cash" && x.SourceRow == "3");
    }

    [Fact]
    public void Stale_type_repair_blocks_until_cleared_then_live_match_requires_reconfirmation()
    {
        var analysis = Analysis(
            [Candidate("Update Account", "KAY", CustomerType.Account, "A2")],
            [Snapshot("Update Account", "KAY", CustomerType.Account, "2", 0, 0, 0, 0)]);
        var mappings = Mappings("Update Account");
        var existing = new[]
        {
            new CustomerListRow(42, "KAY", "KAY", CustomerType.Account, true, 0)
        };
        var key = ImportReviewIssueResolutions.CustomerKey("KAY");
        var staleResolutions = new ImportReviewIssueResolutions(
            new Dictionary<string, ImportTypeMismatchResolution>
            {
                [key] = new("KAY", 42, CustomerType.CashCod)
            },
            new Dictionary<string, ImportSourceConflictResolution>(),
            new Dictionary<string, ImportMissingBroughtForwardResolution>());
        var oldConfirmation = new Dictionary<string, ImportExistingCustomerDecision>
        {
            ["KAY"] = new(
                "KAY", ImportExistingCustomerDecisionAction.AcceptMatch,
                42, "KAY", "KAY")
        };

        var staleReview = ExcelImportReviewPlanner.Build(
            analysis, mappings, existing, staleResolutions);
        var staleReconciliation = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, staleReview, Containers(), [],
            existingCustomerDecisions: oldConfirmation,
            issueResolutions: staleResolutions);

        Assert.Equal(1, staleReview.StaleTypeMismatchCount);
        Assert.True(staleReview.HasBlockingCustomerConflicts);
        Assert.False(ImportReviewReadiness.CanAdvanceToImport(
            staleReview.StaleTypeMismatchCount,
            staleReconciliation));

        var clearedReview = ExcelImportReviewPlanner.Build(
            analysis, mappings, existing, ImportReviewIssueResolutions.Empty);
        var reconfirmation = ImportExistingCustomerDecisionPlanner.MergeDefaults(
            clearedReview,
            new Dictionary<string, ImportExistingCustomerDecision>());
        var pending = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, clearedReview, Containers(), [],
            existingCustomerDecisions: reconfirmation,
            issueResolutions: ImportReviewIssueResolutions.Empty);

        Assert.Equal(
            ImportExistingCustomerDecisionAction.Unconfirmed,
            reconfirmation["KAY"].Action);
        Assert.Equal(1, pending.ExistingCustomerPendingCount);
        Assert.False(ImportReviewReadiness.CanAdvanceToImport(0, pending));

        var confirmed = new Dictionary<string, ImportExistingCustomerDecision>(reconfirmation)
        {
            ["KAY"] = reconfirmation["KAY"] with
            {
                Action = ImportExistingCustomerDecisionAction.AcceptMatch
            }
        };
        var ready = ImportBalanceReconciliationPlanner.Build(
            analysis, mappings, clearedReview, Containers(), [],
            existingCustomerDecisions: confirmed,
            issueResolutions: ImportReviewIssueResolutions.Empty);
        Assert.True(ImportReviewReadiness.CanAdvanceToImport(0, ready));
    }

    private static ExcelImportAnalysis Analysis(
        IReadOnlyList<ImportCustomerCandidate> customers,
        IReadOnlyList<ImportSnapshotCandidate> snapshots) =>
        new(new ImportSourceDocument("fixture.xlsx", [], "fixture.xlsx"), [], customers, snapshots, []);

    private static ImportCustomerCandidate Candidate(
        string sheet, string code, CustomerType type, string cell) =>
        new(sheet, code, type, cell);

    private static ImportSnapshotCandidate Snapshot(
        string sheet,
        string code,
        CustomerType type,
        string row,
        int? broughtForward,
        int? outQuantity,
        int? inQuantity,
        int? total) =>
        new(sheet, code, type, null, outQuantity, inQuantity, broughtForward, total, row);

    private static IReadOnlyList<ImportWorksheetMapping> Mappings(params string[] sheets) =>
        sheets.Select(x => new ImportWorksheetMapping(x, ImportWorksheetRole.Source, "fixture")).ToArray();

    private static IReadOnlyList<ContainerTypeListRow> Containers() =>
        [new ContainerTypeListRow(1, "Blue Bin", string.Empty, 0, true, false, 0)];
}
