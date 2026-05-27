using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace RFPForge.Generators;

public abstract class WordGeneratorBase
{
    protected static Paragraph Paragraph(string text, bool bold = false, string? size = null, JustificationValues? justification = null)
    {
        var properties = new ParagraphProperties();
        if (justification.HasValue)
        {
            properties.Append(new Justification { Val = justification.Value });
        }

        var runProperties = new RunProperties();
        if (bold)
        {
            runProperties.Append(new Bold());
        }

        if (!string.IsNullOrWhiteSpace(size))
        {
            runProperties.Append(new FontSize { Val = size });
        }

        return new Paragraph(
            properties,
            new Run(runProperties, new Text(text) { Space = SpaceProcessingModeValues.Preserve }));
    }

    protected static Paragraph Heading(string text) => Paragraph(text, bold: true, size: "28");

    protected static Paragraph Bullet(string text) =>
        new(
            new ParagraphProperties(new NumberingProperties(new NumberingLevelReference { Val = 0 }, new NumberingId { Val = 1 })),
            new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve }));

    protected static Paragraph Numbered(string text) =>
        new(
            new ParagraphProperties(new NumberingProperties(new NumberingLevelReference { Val = 0 }, new NumberingId { Val = 2 })),
            new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve }));

    protected static Table Table(string[] headers, IEnumerable<string[]> rows)
    {
        var table = new Table(
            new TableProperties(
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 })));

        table.Append(new TableRow(headers.Select(header => Cell(header, bold: true))));
        foreach (var row in rows)
        {
            table.Append(new TableRow(row.Select(value => Cell(value))));
        }

        return table;
    }

    protected static TableCell Cell(string text, bool bold = false) =>
        new(new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Auto }), Paragraph(text, bold));

    protected static Numbering Numbering() =>
        new(
            new AbstractNum(
                new Level(
                    new NumberingFormat { Val = NumberFormatValues.Bullet },
                    new LevelText { Val = "•" }) { LevelIndex = 0 }) { AbstractNumberId = 1 },
            new AbstractNum(
                new Level(
                    new NumberingFormat { Val = NumberFormatValues.Decimal },
                    new LevelText { Val = "%1." }) { LevelIndex = 0 }) { AbstractNumberId = 2 },
            new NumberingInstance(new AbstractNumId { Val = 1 }) { NumberID = 1 },
            new NumberingInstance(new AbstractNumId { Val = 2 }) { NumberID = 2 });
}
