using BinTracker.Core;

namespace BinTracker.Services;

public sealed record ImportTypeMismatchResolution(
    string CustomerCode,
    int ExistingCustomerId,
    CustomerType ExistingCustomerType);

public sealed record ImportSourceConflictResolution(
    string CustomerCode,
    string SelectedWorksheet);

public sealed record ImportMissingBroughtForwardResolution(
    string CustomerCode,
    string SourceWorksheet,
    string SourceRow,
    int VerifiedValue,
    string Reason);

public sealed record ImportReviewIssueResolutions(
    IReadOnlyDictionary<string, ImportTypeMismatchResolution> TypeMismatches,
    IReadOnlyDictionary<string, ImportSourceConflictResolution> SourceConflicts,
    IReadOnlyDictionary<string, ImportMissingBroughtForwardResolution> MissingBroughtForwards)
{
    public static ImportReviewIssueResolutions Empty { get; } = new(
        new Dictionary<string, ImportTypeMismatchResolution>(StringComparer.OrdinalIgnoreCase),
        new Dictionary<string, ImportSourceConflictResolution>(StringComparer.OrdinalIgnoreCase),
        new Dictionary<string, ImportMissingBroughtForwardResolution>(StringComparer.OrdinalIgnoreCase));

    public static string CustomerKey(string customerCode) =>
        CustomerNameNormalizer.ComparisonKey(customerCode);

    public static string BalanceKey(
        string customerCode,
        string sourceWorksheet,
        string sourceRow) =>
        $"{CustomerKey(customerCode)}|{sourceWorksheet.Trim()}|{sourceRow.Trim()}";
}

public sealed record ImportValidatedIssueResolutions(
    IReadOnlyDictionary<string, ImportTypeMismatchResolution> TypeMismatches,
    IReadOnlyDictionary<string, ImportSourceConflictResolution> SourceConflicts,
    IReadOnlyDictionary<string, ImportTypeMismatchResolution> StaleTypeMismatches)
{
    public static ImportValidatedIssueResolutions Empty { get; } = new(
        new Dictionary<string, ImportTypeMismatchResolution>(StringComparer.OrdinalIgnoreCase),
        new Dictionary<string, ImportSourceConflictResolution>(StringComparer.OrdinalIgnoreCase),
        new Dictionary<string, ImportTypeMismatchResolution>(StringComparer.OrdinalIgnoreCase));
}

public static class ImportReviewIssueResolutionValidator
{
    public static ImportValidatedIssueResolutions Validate(
        ExcelImportAnalysis analysis,
        IReadOnlyCollection<ImportWorksheetMapping> mappings,
        IReadOnlyCollection<CustomerListRow> existingCustomers,
        ImportReviewIssueResolutions resolutions)
    {
        ArgumentNullException.ThrowIfNull(analysis);
        ArgumentNullException.ThrowIfNull(mappings);
        ArgumentNullException.ThrowIfNull(existingCustomers);
        ArgumentNullException.ThrowIfNull(resolutions);

        var sourceSheets = mappings
            .Where(x => x.Role == ImportWorksheetRole.Source)
            .Select(x => x.Worksheet)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var candidates = analysis.CustomerCandidates
            .Where(x => sourceSheets.Contains(x.Worksheet))
            .Select(x => new
            {
                Candidate = x,
                Identity = LegacyBuyerParser.Parse(x.CustomerCode)
            })
            .Where(x => !string.IsNullOrWhiteSpace(x.Identity.CustomerCode))
            .ToList();
        var validatedSources = new Dictionary<string, ImportSourceConflictResolution>(
            StringComparer.OrdinalIgnoreCase);
        var validatedTypes = new Dictionary<string, ImportTypeMismatchResolution>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var group in candidates.GroupBy(
                     x => ImportReviewIssueResolutions.CustomerKey(x.Identity.CustomerCode),
                     StringComparer.OrdinalIgnoreCase))
        {
            var all = group.ToList();
            var types = all.Select(x => x.Candidate.CustomerType).Distinct().ToList();
            ImportSourceConflictResolution? sourceSelection = null;

            if (types.Count > 1 &&
                resolutions.SourceConflicts.TryGetValue(group.Key, out var requested) &&
                all.Any(x => x.Candidate.Worksheet.Equals(
                    requested.SelectedWorksheet,
                    StringComparison.OrdinalIgnoreCase)) &&
                SelectionPreservesSourceData(
                    analysis,
                    sourceSheets,
                    group.Key,
                    requested.SelectedWorksheet))
            {
                sourceSelection = requested;
                validatedSources[group.Key] = requested;
            }

            var effective = sourceSelection is null
                ? all
                : all.Where(x => x.Candidate.Worksheet.Equals(
                    sourceSelection.SelectedWorksheet,
                    StringComparison.OrdinalIgnoreCase)).ToList();
            var effectiveTypes = effective
                .Select(x => x.Candidate.CustomerType)
                .Distinct()
                .ToList();
            if (effectiveTypes.Count != 1)
                continue;

            var displayCode = effective[0].Identity.CustomerCode;
            var match = CustomerNameNormalizer.FindBestMatch(
                displayCode,
                existingCustomers);
            if (!match.IsMatch || match.Customer is null ||
                match.Customer.CustomerType == effectiveTypes[0] ||
                !resolutions.TypeMismatches.TryGetValue(group.Key, out var typeResolution) ||
                typeResolution.ExistingCustomerId != match.Customer.Id ||
                typeResolution.ExistingCustomerType != match.Customer.CustomerType ||
                !ImportReviewIssueResolutions.CustomerKey(typeResolution.CustomerCode)
                    .Equals(group.Key, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            validatedTypes[group.Key] = typeResolution;
        }

        var staleTypes = resolutions.TypeMismatches
            .Where(x => !validatedTypes.ContainsKey(x.Key))
            .ToDictionary(x => x.Key, x => x.Value, StringComparer.OrdinalIgnoreCase);

        return new ImportValidatedIssueResolutions(
            validatedTypes,
            validatedSources,
            staleTypes);
    }

    private static bool SelectionPreservesSourceData(
        ExcelImportAnalysis analysis,
        IReadOnlySet<string> sourceSheets,
        string customerKey,
        string selectedWorksheet)
    {
        var snapshots = analysis.SnapshotCandidates
            .Where(x => sourceSheets.Contains(x.Worksheet))
            .Where(x => ImportReviewIssueResolutions.CustomerKey(
                    LegacyBuyerParser.Parse(x.CustomerCode).CustomerCode)
                .Equals(customerKey, StringComparison.OrdinalIgnoreCase))
            .ToList();
        var included = snapshots
            .Where(x => x.Worksheet.Equals(
                selectedWorksheet,
                StringComparison.OrdinalIgnoreCase))
            .ToList();
        var unmatchedIncluded = included.ToList();

        foreach (var excluded in snapshots.Where(x => !x.Worksheet.Equals(
                     selectedWorksheet,
                     StringComparison.OrdinalIgnoreCase)))
        {
            var carriesData =
                (excluded.Out ?? 0) != 0 ||
                (excluded.In ?? 0) != 0 ||
                excluded.BroughtForward.HasValue ||
                excluded.ExcelTotal.HasValue;
            if (!carriesData)
                continue;

            var duplicateIndex = unmatchedIncluded.FindIndex(x =>
                string.Equals(x.ContainerHint, excluded.ContainerHint, StringComparison.OrdinalIgnoreCase) &&
                x.Out == excluded.Out &&
                x.In == excluded.In &&
                x.BroughtForward == excluded.BroughtForward &&
                x.ExcelTotal == excluded.ExcelTotal);
            if (duplicateIndex < 0)
                return false;

            // Duplicate equivalence is one-to-one. A selected row cannot
            // justify dropping multiple populated rows from other sources.
            unmatchedIncluded.RemoveAt(duplicateIndex);
        }

        return true;
    }
}
