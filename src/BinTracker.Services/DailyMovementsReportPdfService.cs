using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BinTracker.Services;

public interface IDailyMovementsReportPdfService
{
    Task<byte[]> BuildPdfAsync(
        DailyMovementsReportResult result,
        bool includeNotes = false,
        CancellationToken cancellationToken = default);
}

internal sealed class DailyMovementsReportPdfService(
    IAuditService audit,
    IBusinessInformationService businessInformation,
    ICurrentAccountAuthorization authorization)
    : IDailyMovementsReportPdfService
{
    public async Task<byte[]> BuildPdfAsync(
        DailyMovementsReportResult result,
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
                page.DefaultTextStyle(
                    x => x.FontFamily("Arial").FontSize(includeNotes ? 7.6f : 8.0f));

                page.Header().Column(header =>
                {
                    header.Item()
                        .Text($"{business.ReportHeader} - Daily Movements")
                        .FontSize(17)
                        .SemiBold();

                    header.Item()
                        .PaddingTop(3)
                        .Text($"{result.ReportDate:dddd, dd/MM/yyyy}")
                        .FontSize(11)
                        .SemiBold();

                    var totals = result.ContainerTotals.Select(x =>
                        $"{x.ContainerType}: {x.OutQuantity:N0} OUT / {x.InQuantity:N0} IN");

                    header.Item()
                        .PaddingTop(2)
                        .Text(
                            $"{result.OutQuantity:N0} OUT • {result.InQuantity:N0} IN" +
                            (result.ContainerTotals.Count > 0
                                ? "   •   " + string.Join("   •   ", totals)
                                : ""))
                        .FontColor(Colors.Grey.Darken1);
                });

                page.Content()
                    .PaddingVertical(8)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.20f); // code
                            columns.RelativeColumn(includeNotes ? 1.85f : 2.20f); // customer
                            columns.RelativeColumn(1.10f); // type
                            columns.RelativeColumn(1.30f); // container
                            columns.RelativeColumn(0.80f); // direction
                            columns.RelativeColumn(0.70f); // qty
                            columns.RelativeColumn(1.25f); // source
                            columns.RelativeColumn(includeNotes ? 1.20f : 1.50f); // reference

                            if (includeNotes)
                                columns.RelativeColumn(2.00f); // notes

                            columns.RelativeColumn(1.10f); // entered
                        });

                        ReportPdfTableCells.Header(table, "Code");
                        ReportPdfTableCells.Header(table, "Customer");
                        ReportPdfTableCells.Header(table, "Type");
                        ReportPdfTableCells.Header(table, "Container");
                        ReportPdfTableCells.Header(table, "Direction");
                        ReportPdfTableCells.Header(table, "Qty");
                        ReportPdfTableCells.Header(table, "Source");
                        ReportPdfTableCells.Header(table, "Reference");

                        if (includeNotes)
                            ReportPdfTableCells.Header(table, "Notes");

                        ReportPdfTableCells.Header(table, "Entered by");

                        if (result.Rows.Count == 0)
                        {
                            table.Cell()
                                .ColumnSpan((uint)(includeNotes ? 10 : 9))
                                .Padding(6)
                                .Text("No matching movements.")
                                .Italic();
                        }
                        else
                        {
                            foreach (var row in result.Rows)
                            {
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
                        text.Span("BinTracker Daily Movements • Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        }).GeneratePdf(output);

        await audit.WriteAsync(
            "DAILY_MOVEMENTS_REPORT_GENERATED",
            "Report",
            result.ReportDate.ToString("yyyy-MM-dd"),
            $"Daily Movements PDF generated for {result.ReportDate:dd/MM/yyyy}: " +
            $"{result.Rows.Count:N0} row(s), " +
            $"{result.OutQuantity:N0} OUT, {result.InQuantity:N0} IN.",
            after: new
            {
                result.ReportDate,
                RowCount = result.Rows.Count,
                result.OutQuantity,
                result.InQuantity,
                IncludeNotes = includeNotes,
            },
            cancellationToken: cancellationToken);

        return output.ToArray();
    }
}
