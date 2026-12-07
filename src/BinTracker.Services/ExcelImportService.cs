using System.Xml;
using BinTracker.Core;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;

namespace BinTracker.Services;

public sealed record ImportWorksheetAnalysis(
    string Name,
    int UsedRows,
    int UsedColumns,
    int BuyerColumns,
    int BuyerCandidates,
    string Status);


public sealed record ImportSourceDocument(
    string FileName,
    byte[] Content,
    string? ClientPath = null,
    DateTime ClientLastWriteUtc = default)
{
    public long Length => Content.LongLength;
}

public enum ImportWorksheetRole
{
    Source = 0,
    Validation = 1,
    Report = 2,
    Ignore = 3
}

public sealed record ImportWorksheetMapping(
    string Worksheet,
    ImportWorksheetRole Role,
    string Reason);

public sealed record LegacyBuyerIdentity(
    string RawValue,
    string CustomerCode,
    string? ContainerHint);

public static class LegacyBuyerParser
{
    /// <summary>
    /// Legacy Jack Miriklis workbook convention:
    /// a leading parenthesised token is a container hint, e.g.
    /// "(Bulk) Clamms" => customer "Clamms", hint "Bulk"
    /// "(Y) Barwon"    => customer "Barwon", hint "Y".
    ///
    /// Values without that pattern are left unchanged.
    /// </summary>
    public static LegacyBuyerIdentity Parse(string? rawValue)
    {
        var raw = (rawValue ?? string.Empty).Trim();

        if (raw.Length >= 4 && raw[0] == '(')
        {
            var close = raw.IndexOf(')');

            if (close > 1 && close < raw.Length - 1)
            {
                var hint = raw[1..close].Trim();
                var customer = raw[(close + 1)..].Trim();

                if (!string.IsNullOrWhiteSpace(hint) &&
                    !string.IsNullOrWhiteSpace(customer))
                {
                    return new LegacyBuyerIdentity(raw, customer, hint);
                }
            }
        }

        return new LegacyBuyerIdentity(raw, raw, null);
    }
}

public enum ImportCustomerReviewStatus
{
    Existing = 0,
    New = 1,
    TypeMismatch = 2,
    SourceConflict = 3
}

public sealed record ImportCustomerReviewRow(
    string CustomerCode,
    CustomerType DetectedType,
    string SourceWorksheets,
    string LegacyVariants,
    string ContainerHints,
    ImportCustomerReviewStatus Status,
    int? ExistingCustomerId,
    string ExistingCustomerName,
    CustomerType? ExistingCustomerType,
    CustomerMatchKind MatchKind,
    string MatchReason);

public sealed record ImportReviewPlan(
    IReadOnlyList<ImportCustomerReviewRow> Customers,
    int SourceSheetCount,
    int SourceOccurrenceCount,
    int SnapshotRowCount,
    int SnapshotTotalMismatchCount)
{
    public ImportValidatedIssueResolutions ValidatedIssueResolutions { get; init; } =
        ImportValidatedIssueResolutions.Empty;
    public int UniqueCustomerCount => Customers.Count;
    public int ExistingCount => Customers.Count(x => x.Status == ImportCustomerReviewStatus.Existing);
    public int NewCount => Customers.Count(x => x.Status == ImportCustomerReviewStatus.New);
    public int TypeMismatchCount => Customers.Count(x => x.Status == ImportCustomerReviewStatus.TypeMismatch);
    public int SourceConflictCount => Customers.Count(x => x.Status == ImportCustomerReviewStatus.SourceConflict);
    public int StaleTypeMismatchCount =>
        ValidatedIssueResolutions.StaleTypeMismatches.Count;
    public bool HasBlockingCustomerConflicts =>
        TypeMismatchCount > 0 ||
        SourceConflictCount > 0 ||
        StaleTypeMismatchCount > 0;
}

public static class ExcelImportReviewPlanner
{
    public static ImportReviewPlan Build(
        ExcelImportAnalysis analysis,
        IReadOnlyCollection<ImportWorksheetMapping> mappings,
        IReadOnlyCollection<CustomerListRow> existingCustomers,
        ImportReviewIssueResolutions? issueResolutions = null)
    {
        ArgumentNullException.ThrowIfNull(analysis);
        ArgumentNullException.ThrowIfNull(mappings);
        ArgumentNullException.ThrowIfNull(existingCustomers);
        foreach (var mapping in mappings)
            ProviderNeutralValidation.RequireDefined(mapping.Role, nameof(mapping.Role));

        var sourceSheets = mappings
            .Where(x => x.Role == ImportWorksheetRole.Source)
            .Select(x => x.Worksheet)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var sourceCandidates = analysis.CustomerCandidates
            .Where(x => sourceSheets.Contains(x.Worksheet))
            .Where(x => !string.IsNullOrWhiteSpace(x.CustomerCode))
            .Select(x => new
            {
                Candidate = x,
                Identity = LegacyBuyerParser.Parse(x.CustomerCode)
            })
            .Where(x => !string.IsNullOrWhiteSpace(x.Identity.CustomerCode))
            .ToList();

        issueResolutions ??= ImportReviewIssueResolutions.Empty;
        var validatedIssueResolutions =
            ImportReviewIssueResolutionValidator.Validate(
                analysis,
                mappings,
                existingCustomers,
                issueResolutions);
        var rows = new List<ImportCustomerReviewRow>();

        foreach (var group in sourceCandidates
                     .GroupBy(
                         x => CustomerNameNormalizer.ComparisonKey(x.Identity.CustomerCode),
                         StringComparer.OrdinalIgnoreCase)
                     .Where(x => !string.IsNullOrWhiteSpace(x.Key))
                     .OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
        {
            var customerResolutionKey =
                ImportReviewIssueResolutions.CustomerKey(
                    group.First().Identity.CustomerCode);
            var effectiveGroup = group.ToList();

            if (validatedIssueResolutions.SourceConflicts.TryGetValue(
                    customerResolutionKey,
                    out var sourceResolution))
            {
                effectiveGroup = effectiveGroup
                    .Where(x => x.Candidate.Worksheet.Equals(
                        sourceResolution.SelectedWorksheet,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var detectedTypes = effectiveGroup
                .Select(x => x.Candidate.CustomerType)
                .Distinct()
                .ToList();

            // Prefer the human-readable form already used in an exact existing
            // customer code when available; otherwise use the first unprefixed
            // legacy value, then fall back to the first parsed customer value.
            var parsedCustomerValues = group
                .Select(x => x.Identity.CustomerCode.Trim())
                .Where(x => x.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var exactExistingDisplay = existingCustomers
                .Select(x => x.CustomerCode)
                .FirstOrDefault(code =>
                    CustomerNameNormalizer.ComparisonKey(code) == group.Key);

            var unprefixedDisplay = group
                .Where(x => string.IsNullOrWhiteSpace(x.Identity.ContainerHint))
                .Select(x => x.Identity.CustomerCode.Trim())
                .FirstOrDefault(x => x.Length > 0);

            var customerCode =
                exactExistingDisplay ??
                unprefixedDisplay ??
                parsedCustomerValues.First();

            var worksheets = string.Join(
                ", ",
                group.Select(x => x.Candidate.Worksheet)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x, StringComparer.OrdinalIgnoreCase));

            var legacyVariants = string.Join(
                ", ",
                group.Select(x => x.Identity.RawValue)
                    .Where(x => !x.Equals(customerCode, StringComparison.OrdinalIgnoreCase))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x, StringComparer.OrdinalIgnoreCase));

            var containerHints = string.Join(
                ", ",
                group.Select(x => x.Identity.ContainerHint)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x!)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x, StringComparer.OrdinalIgnoreCase));

            if (detectedTypes.Count != 1)
            {
                rows.Add(new ImportCustomerReviewRow(
                    customerCode,
                    detectedTypes.FirstOrDefault(),
                    worksheets,
                    legacyVariants,
                    containerHints,
                    ImportCustomerReviewStatus.SourceConflict,
                    null,
                    string.Empty,
                    null,
                    CustomerMatchKind.None,
                    "Conflicting customer type across Source sheets"));
                continue;
            }

            var detectedType = detectedTypes[0];
            var match = CustomerNameNormalizer.FindBestMatch(
                customerCode,
                existingCustomers);

            if (!match.IsMatch || match.Customer is null)
            {
                rows.Add(new ImportCustomerReviewRow(
                    customerCode,
                    detectedType,
                    worksheets,
                    legacyVariants,
                    containerHints,
                    ImportCustomerReviewStatus.New,
                    null,
                    string.Empty,
                    null,
                    CustomerMatchKind.None,
                    match.Reason));
                continue;
            }

            var existing = match.Customer;
            var status = existing.CustomerType == detectedType
                ? ImportCustomerReviewStatus.Existing
                : TypeMismatchIsConfirmed(
                    validatedIssueResolutions,
                    customerResolutionKey,
                    existing)
                    ? ImportCustomerReviewStatus.Existing
                    : ImportCustomerReviewStatus.TypeMismatch;

            rows.Add(new ImportCustomerReviewRow(
                customerCode,
                detectedType,
                worksheets,
                legacyVariants,
                containerHints,
                status,
                existing.Id,
                existing.Name,
                existing.CustomerType,
                match.Kind,
                match.Reason));
        }

        var sourceSnapshots = analysis.SnapshotCandidates
            .Where(x => sourceSheets.Contains(x.Worksheet))
            .Where(x => SnapshotIsSelected(x, validatedIssueResolutions))
            .ToList();

        return new ImportReviewPlan(
            rows,
            sourceSheets.Count,
            sourceCandidates.Count,
            sourceSnapshots.Count,
            sourceSnapshots.Count(x => !SnapshotTotalMatches(x, issueResolutions)))
        {
            ValidatedIssueResolutions = validatedIssueResolutions
        };
    }

    private static bool SnapshotIsSelected(
        ImportSnapshotCandidate snapshot,
        ImportValidatedIssueResolutions resolutions)
    {
        var key = ImportReviewIssueResolutions.CustomerKey(
            LegacyBuyerParser.Parse(snapshot.CustomerCode).CustomerCode);
        return !resolutions.SourceConflicts.TryGetValue(key, out var selection) ||
            snapshot.Worksheet.Equals(
                selection.SelectedWorksheet,
                StringComparison.OrdinalIgnoreCase);
    }

    private static bool SnapshotTotalMatches(
        ImportSnapshotCandidate snapshot,
        ImportReviewIssueResolutions resolutions)
    {
        var key = ImportReviewIssueResolutions.BalanceKey(
            LegacyBuyerParser.Parse(snapshot.CustomerCode).CustomerCode,
            snapshot.Worksheet,
            snapshot.SourceRow);
        resolutions.MissingBroughtForwards.TryGetValue(key, out var resolution);
        var broughtForward = snapshot.BroughtForward ?? resolution?.VerifiedValue;
        if (!broughtForward.HasValue || !snapshot.ExcelTotal.HasValue)
            return true;

        var calculated = QuantityMath.SumToInt32(
            broughtForward.Value,
            snapshot.Out ?? 0,
            -(long)(snapshot.In ?? 0));
        return calculated == snapshot.ExcelTotal.Value;
    }

    private static bool TypeMismatchIsConfirmed(
        ImportValidatedIssueResolutions resolutions,
        string key,
        CustomerListRow existing) =>
        resolutions.TypeMismatches.TryGetValue(key, out var decision) &&
        decision.ExistingCustomerId == existing.Id &&
        decision.ExistingCustomerType == existing.CustomerType;
}

public sealed record ImportCustomerCandidate(
    string Worksheet,
    string CustomerCode,
    CustomerType CustomerType,
    string SourceCell);

public sealed record ImportSnapshotCandidate(
    string Worksheet,
    string CustomerCode,
    CustomerType CustomerType,
    string? ContainerHint,
    int? Out,
    int? In,
    int? BroughtForward,
    int? ExcelTotal,
    string SourceRow)
{
    public int? CalculatedTotal =>
        BroughtForward.HasValue || Out.HasValue || In.HasValue
            ? QuantityMath.SumToInt32(
                BroughtForward ?? 0,
                Out ?? 0,
                -(long)(In ?? 0))
            : null;

    public bool TotalMatches =>
        !ExcelTotal.HasValue ||
        !CalculatedTotal.HasValue ||
        ExcelTotal.Value == CalculatedTotal.Value;
}

public sealed record ExcelImportAnalysis(
    ImportSourceDocument Source,
    IReadOnlyList<ImportWorksheetAnalysis> Worksheets,
    IReadOnlyList<ImportCustomerCandidate> CustomerCandidates,
    IReadOnlyList<ImportSnapshotCandidate> SnapshotCandidates,
    IReadOnlyList<string> Warnings)
{
    public string FileName => Source.FileName;
    public int WorksheetCount => Worksheets.Count;
    public int CustomerCandidateCount => CustomerCandidates.Count;
    public int UniqueCustomerCount => CustomerCandidates
        .Where(x => !string.IsNullOrWhiteSpace(x.CustomerCode))
        .Select(x => x.CustomerCode.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .Count();
    public int SnapshotCandidateCount => SnapshotCandidates.Count;
}

public interface IExcelImportService
{
    Task<ExcelImportAnalysis> AnalyzeAsync(
        ImportSourceDocument source,
        CancellationToken cancellationToken = default);
}

internal sealed class ExcelImportService(
    IAuditService audit,
    ICurrentAccountAuthorization authorization) : IExcelImportService
{
    private static readonly string[] ExpectedOperationalSheets =
    [
        "Update Account",
        "Update Cash",
        "Summary",
        "CREDITS",
        "Print This",
        "Print this on reverse side"
    ];

    public async Task<ExcelImportAnalysis> AnalyzeAsync(
        ImportSourceDocument source,
        CancellationToken cancellationToken = default)
    {
        await authorization.RequireAdministratorAsync(cancellationToken);

        if (source is null || source.Content is null || source.Content.Length == 0)
            throw new ArgumentException("Choose an Excel workbook first.");

        var extension = Path.GetExtension(source.FileName);
        if (!extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase) &&
            !extension.Equals(".xlsm", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "BinTracker import currently supports .xlsx and .xlsm workbooks.");
        }

        ExcelWorkbookResourceGuard.ValidateForAnalysis(source, cancellationToken);

        var worksheets = new List<ImportWorksheetAnalysis>();
        var candidates = new List<ImportCustomerCandidate>();
        var snapshots = new List<ImportSnapshotCandidate>();
        var warnings = new List<string>();

        using var stream = new MemoryStream(source.Content, writable: false);
        using var workbook = OpenWorkbook(stream);

        foreach (var sheet in workbook.Worksheets)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var range = sheet.RangeUsed();
            if (range is null)
            {
                worksheets.Add(new ImportWorksheetAnalysis(
                    sheet.Name, 0, 0, 0, 0, "Empty"));
                continue;
            }

            var usedRows = range.RowCount();
            var usedColumns = range.ColumnCount();

            var buyerHeaders = FindBuyerHeaders(sheet, range);
            var sheetCandidates = new List<ImportCustomerCandidate>();

            foreach (var header in buyerHeaders)
            {
                var customerType = GuessCustomerType(sheet.Name);
                sheetCandidates.AddRange(ReadBuyerColumn(
                    sheet,
                    header.Address.RowNumber,
                    header.Address.ColumnNumber,
                    customerType));
            }

            candidates.AddRange(sheetCandidates);

            // Snapshot-style legacy sheets commonly expose today's Out / In,
            // a carried-forward B/Fwd and a calculated Total. Detect that shape
            // now so Mapping can import opening position + today's real movements
            // without pretending the workbook contains full historical detail.
            snapshots.AddRange(ReadSnapshotRows(sheet, range));

            var status = buyerHeaders.Count > 0
                ? $"Detected {buyerHeaders.Count} Buyer column(s)"
                : "No Buyer header detected";

            worksheets.Add(new ImportWorksheetAnalysis(
                sheet.Name,
                usedRows,
                usedColumns,
                buyerHeaders.Count,
                sheetCandidates.Count,
                status));
        }

        foreach (var expected in ExpectedOperationalSheets)
        {
            if (!workbook.Worksheets.Any(x =>
                    x.Name.Equals(expected, StringComparison.OrdinalIgnoreCase)))
            {
                warnings.Add($"Expected worksheet not found: {expected}");
            }
        }

        // We deliberately de-duplicate only for the analysis summary. Source
        // cells remain visible so conflicts can be reviewed before a real import.
        var duplicateCodes = candidates
            .Where(x => !string.IsNullOrWhiteSpace(x.CustomerCode))
            .GroupBy(
                x => x.CustomerCode.Trim(),
                StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .Take(25)
            .ToList();

        if (duplicateCodes.Count > 0)
        {
            warnings.Add(
                $"Potential duplicate customer codes detected ({duplicateCodes.Count} shown): " +
                string.Join(", ", duplicateCodes));
        }

        var analysis = new ExcelImportAnalysis(
            source,
            worksheets,
            candidates,
            snapshots,
            warnings);

        await audit.WriteAsync(
            "IMPORT_WORKBOOK_ANALYSED",
            "Import",
            null,
            $"Excel workbook '{analysis.FileName}' analysed. " +
            $"{analysis.WorksheetCount} worksheet(s), " +
            $"{analysis.UniqueCustomerCount} unique customer(s), " +
            $"{analysis.CustomerCandidateCount} occurrence(s), " +
            $"{analysis.SnapshotCandidateCount} snapshot row(s).",
            after: new
            {
                analysis.FileName,
                analysis.WorksheetCount,
                analysis.UniqueCustomerCount,
                analysis.CustomerCandidateCount,
                analysis.SnapshotCandidateCount,
                WarningCount = analysis.Warnings.Count
            },
            cancellationToken: cancellationToken);

        return analysis;
    }

    private static List<IXLCell> FindBuyerHeaders(
        IXLWorksheet sheet,
        IXLRange range)
    {
        var result = new List<IXLCell>();

        // Search only the used range. "Buyer" is the workbook's established
        // heading for customer lists on the operational print/update sheets.
        foreach (var cell in range.Cells())
        {
            var value = cell.GetFormattedString().Trim();
            if (value.Equals("Buyer", StringComparison.OrdinalIgnoreCase))
                result.Add(cell);
        }

        return result;
    }

    private static IEnumerable<ImportCustomerCandidate> ReadBuyerColumn(
        IXLWorksheet sheet,
        int headerRow,
        int column,
        CustomerType customerType)
    {
        var lastUsedRow = sheet.LastRowUsed()?.RowNumber() ?? headerRow;

        for (var row = headerRow + 1; row <= lastUsedRow; row++)
        {
            var cell = sheet.Cell(row, column);
            var value = cell.GetFormattedString().Trim();

            if (string.IsNullOrWhiteSpace(value))
                continue;

            if (LooksLikeSectionHeading(value))
                continue;

            yield return new ImportCustomerCandidate(
                sheet.Name,
                value,
                customerType,
                cell.Address?.ToString() ?? string.Empty);
        }
    }


    private static IEnumerable<ImportSnapshotCandidate> ReadSnapshotRows(
        IXLWorksheet sheet,
        IXLRange range)
    {
        // Find one row containing Buyer plus at least two of Out/In/B-Fwd/Total.
        // This is deliberately conservative: custom workbook mapping will be
        // confirmed by the user before any database write is enabled.
        for (var row = range.FirstRow().RowNumber();
             row <= range.LastRow().RowNumber();
             row++)
        {
            var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            for (var col = range.FirstColumn().ColumnNumber();
                 col <= range.LastColumn().ColumnNumber();
                 col++)
            {
                var value = sheet.Cell(row, col).GetFormattedString().Trim();
                var normalized = NormalizeHeader(value);

                if (normalized is not null && !headers.ContainsKey(normalized))
                    headers[normalized] = col;
            }

            if (!headers.TryGetValue("BUYER", out var buyerCol))
                continue;

            var movementHeaderCount = new[] { "OUT", "IN", "BFWD", "TOTAL" }
                .Count(headers.ContainsKey);

            if (movementHeaderCount < 2)
                continue;

            var lastUsedRow = sheet.LastRowUsed()?.RowNumber() ?? row;

            for (var dataRow = row + 1; dataRow <= lastUsedRow; dataRow++)
            {
                var buyer = sheet.Cell(dataRow, buyerCol).GetFormattedString().Trim();
                if (string.IsNullOrWhiteSpace(buyer) || LooksLikeSectionHeading(buyer))
                    continue;

                var identity = LegacyBuyerParser.Parse(buyer);

                yield return new ImportSnapshotCandidate(
                    sheet.Name,
                    identity.CustomerCode,
                    GuessCustomerType(sheet.Name),
                    ContainerHint: identity.ContainerHint,
                    Out: ReadInt(sheet, dataRow, headers, "OUT"),
                    In: ReadInt(sheet, dataRow, headers, "IN"),
                    BroughtForward: ReadInt(sheet, dataRow, headers, "BFWD"),
                    ExcelTotal: ReadInt(sheet, dataRow, headers, "TOTAL"),
                    SourceRow: dataRow.ToString());
            }

            // One detected header row per worksheet is enough for this pass.
            yield break;
        }
    }

    private static string? NormalizeHeader(string value)
    {
        var normalized = value
            .Trim()
            .Replace("/", string.Empty)
            .Replace(".", string.Empty)
            .Replace(" ", string.Empty)
            .ToUpperInvariant();

        return normalized switch
        {
            "BUYER" => "BUYER",
            "OUT" => "OUT",
            "IN" => "IN",
            "BFWD" or "BFORWARD" or "BROUGHTFORWARD" => "BFWD",
            "TOTAL" => "TOTAL",
            _ => null
        };
    }

    private static int? ReadInt(
        IXLWorksheet sheet,
        int row,
        IReadOnlyDictionary<string, int> headers,
        string key)
    {
        if (!headers.TryGetValue(key, out var column))
            return null;

        var cell = sheet.Cell(row, column);

        if (cell.TryGetValue<double>(out var numeric))
            return Convert.ToInt32(Math.Round(numeric, MidpointRounding.AwayFromZero));

        var text = cell.GetFormattedString().Trim();

        if (string.IsNullOrWhiteSpace(text))
            return null;

        // Legacy sheets often display credits as "12 CREDIT".
        var credit = text.Contains("CREDIT", StringComparison.OrdinalIgnoreCase);
        var digits = new string(text
            .Where(ch => char.IsDigit(ch) || ch == '-' || ch == '+')
            .ToArray());

        if (!int.TryParse(digits, out var parsed))
            return null;

        return credit ? QuantityMath.Negate(QuantityMath.Absolute(parsed)) : parsed;
    }

    private static bool LooksLikeSectionHeading(string value)
    {
        var normalized = value.Trim().Trim(':').ToUpperInvariant();

        return normalized is
            "BUYER" or
            "CREDIT" or
            "CREDITS" or
            "TOTAL" or
            "(BLANK)" or
            "BLANK";
    }

    private static CustomerType GuessCustomerType(string worksheetName)
    {
        return worksheetName.Contains("cash", StringComparison.OrdinalIgnoreCase)
            ? CustomerType.CashCod
            : CustomerType.Account;
    }

    private static XLWorkbook OpenWorkbook(Stream stream)
    {
        try
        {
            return new XLWorkbook(stream);
        }
        catch (Exception ex) when (ex is InvalidDataException or XmlException or
                                   OpenXmlPackageException or ArgumentException or
                                   FormatException or NotSupportedException)
        {
            throw new InvalidOperationException(
                "The selected file is not a valid, readable Excel workbook.", ex);
        }
    }

}
