using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BinTracker.Services;

internal static class ReportPdfTableCells
{
    public static void Header(TableDescriptor table, string text) =>
        table.Cell()
            .Background(Colors.Grey.Lighten2)
            .Padding(4)
            .Text(text)
            .SemiBold();

    public static void Body(TableDescriptor table, string text) =>
        table.Cell()
            .BorderBottom(0.5f)
            .BorderColor(Colors.Grey.Lighten2)
            .PaddingVertical(2.2f)
            .PaddingHorizontal(3)
            .Text(text);
}
