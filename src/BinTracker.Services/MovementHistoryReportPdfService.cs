using BinTracker.Core;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BinTracker.Services;

public interface IMovementHistoryReportPdfService
{
    Task<byte[]> BuildPdfAsync(
        MovementHistoryReportResult result,
        bool includeNotes = false,
        CancellationToken cancellationToken = default);
}

internal sealed class MovementHistoryReportPdfService(
    IAuditService audit,
    IBusinessInformationService businessInformation,
    ICurrentAccountAuthorization authorization)
    : IMovementHistoryReportPdfService
{
    public async Task<byte[]> BuildPdfAsync(
        MovementHistoryReportResult result,
        bool includeNotes = false,
        CancellationToken cancellationToken = default)
    {
        await authorization.RequireAuthenticatedAsync(cancellationToken);
        var business =
            await businessInformation.GetAsync(cancellationToken);

        QuestPDF.Settings.License = LicenseType.Community;
        using var output = new MemoryStream();

        Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(18);
                page.DefaultTextStyle(x =>
                    x.FontFamily("Arial")
                        .FontSize(includeNotes ? 7.4f : 8.0f));

                page.Header().Column(header =>
                {
                    header.Item()
                        .Text($"{business.ReportHeader} - Movement History")
                        .FontSize(17)
                        .SemiBold();

                    header.Item()
                        .PaddingTop(3)
                        .Text(
                            $"{result.StartDate:dd/MM/yyyy} - {result.EndDate:dd/MM/yyyy}")
                        .FontSize(11)
                        .SemiBold();

                    var totals = result.ContainerTotals.Select(x =>
                        $"{x.ContainerType}: {x.OutQuantity:N0} OUT / " +
                        $"{x.InQuantity:N0} IN / Net {x.NetQuantity:+#;-#;0}");

                    header.Item()
                        .PaddingTop(2)
                        .Text(
                            $"{result.Rows.Count:N0} row(s) • " +
                            $"{result.OutQuantity:N0} OUT • " +
                            $"{result.InQuantity:N0} IN • " +
                            $"Net {result.NetQuantity:+#;-#;0}" +
                            (result.ContainerTotals.Count > 0
                                ? "   •   " +
                                  string.Join("   •   ", totals)
                                : ""))
                        .FontColor(Colors.Grey.Darken1);
                });

                page.Content()
                    .PaddingVertical(8)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(0.95f); // date
                            columns.RelativeColumn(0.70f); // movement ID
                            columns.RelativeColumn(1.10f); // code
                            columns.RelativeColumn(includeNotes ? 1.45f : 1.75f); // customer
                            columns.RelativeColumn(1.00f); // type
                            columns.RelativeColumn(1.20f); // container
                            columns.RelativeColumn(0.78f); // dir
                            columns.RelativeColumn(0.65f); // qty
                            columns.RelativeColumn(1.15f); // source
                            columns.RelativeColumn(includeNotes ? 0.95f : 1.10f); // ref
                            columns.RelativeColumn(1.35f); // status
                            if (includeNotes)
                                columns.RelativeColumn(1.75f);
                            columns.RelativeColumn(1.00f); // entered by
                        });

                        ReportPdfTableCells.Header(table, "Date");
                        ReportPdfTableCells.Header(table, "Movement ID");
                        ReportPdfTableCells.Header(table, "Code");
                        ReportPdfTableCells.Header(table, "Customer");
                        ReportPdfTableCells.Header(table, "Type");
                        ReportPdfTableCells.Header(table, "Container");
                        ReportPdfTableCells.Header(table, "Direction");
                        ReportPdfTableCells.Header(table, "Qty");
                        ReportPdfTableCells.Header(table, "Source");
                        ReportPdfTableCells.Header(table, "Reference");
                        ReportPdfTableCells.Header(table, "Status");
                        if (includeNotes)
                            ReportPdfTableCells.Header(table, "Notes");
                        ReportPdfTableCells.Header(table, "Entered by");

                        if (result.Rows.Count == 0)
                        {
                            table.Cell()
                                .ColumnSpan((uint)(includeNotes ? 13 : 12))
                                .Padding(6)
                                .Text("No matching movements.")
                                .Italic();
                        }
                        else
                        {
                            foreach (var row in result.Rows)
                            {
                                ReportPdfTableCells.Body(table, row.MovementDate.ToString("dd/MM/yyyy"));
                                ReportPdfTableCells.Body(table, row.MovementId.ToString(System.Globalization.CultureInfo.InvariantCulture));
                                ReportPdfTableCells.Body(table, row.CustomerCode);
                                ReportPdfTableCells.Body(table, row.CustomerName);
                                ReportPdfTableCells.Body(
                                    table,
                                    row.CustomerType ==
                                        BinTracker.Core.CustomerType.Account
                                            ? "Account"
                                            : "Cash / COD");
                                ReportPdfTableCells.Body(table, row.ContainerType);
                                ReportPdfTableCells.Body(table, row.DirectionText);
                                ReportPdfTableCells.Body(table, row.Quantity.ToString("N0"));
                                ReportPdfTableCells.Body(table, row.SourceText);
                                ReportPdfTableCells.Body(table, row.Reference);
                                ReportPdfTableCells.Body(table, ExportStatus(row));
                                if (includeNotes)
                                    ReportPdfTableCells.Body(table, row.Notes);
                                ReportPdfTableCells.Body(table, row.EnteredBy);
                            }
                        }
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span("BinTracker Movement History • Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        }).GeneratePdf(output);

        await audit.WriteAsync(
            "MOVEMENT_HISTORY_REPORT_GENERATED",
            "Report",
            $"{result.StartDate:yyyy-MM-dd}:{result.EndDate:yyyy-MM-dd}",
            $"Movement History PDF generated for " +
            $"{result.StartDate:dd/MM/yyyy} - {result.EndDate:dd/MM/yyyy}: " +
            $"{result.Rows.Count:N0} row(s), " +
            $"{result.OutQuantity:N0} OUT, " +
            $"{result.InQuantity:N0} IN.",
            after: new
            {
                result.StartDate,
                result.EndDate,
                RowCount = result.Rows.Count,
                result.OutQuantity,
                result.InQuantity,
                result.NetQuantity,
                IncludeNotes = includeNotes,
            },
            cancellationToken: cancellationToken);

        return output.ToArray();
    }

    private static string ExportStatus(MovementHistoryReportRow row)
    {
        if (row.TransformationRole == LogicalMovementTransformationRole.Restoration)
            return $"Restoration - #{row.ReversesMovementId}";

        if (row.IsCorrectionRelated)
            return row.Status;

        if (row.ReversesMovementId.HasValue)
            return $"Reversal - #{row.ReversesMovementId.Value}";

        if (row.CorrectedByMovementId.HasValue)
        {
            var reference = row.LinkedReversalReference;
            return string.IsNullOrWhiteSpace(reference)
                ? "Reversed"
                : $"Reversed - {reference}";
        }

        return row.Status;
    }
}
