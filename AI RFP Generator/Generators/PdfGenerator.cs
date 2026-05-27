using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RFPForge.Models;

namespace RFPForge.Generators;

public sealed class PdfGenerator
{
    public byte[] Generate(RFPData data)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Size(PageSizes.Letter);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Column(column =>
                {
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text(data.ProjectTitle).SemiBold();
                        row.ConstantItem(140).AlignRight().Text(DateTime.Today.ToString("MMM d, yyyy"));
                    });
                    column.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);
                });

                page.Footer().Row(row =>
                {
                    row.RelativeItem().Text("Confidential - RFPForge");
                    row.ConstantItem(120).AlignRight().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                    });
                });

                page.Content().PaddingVertical(20).Column(column =>
                {
                    Section(column, "Executive Summary", data.ExecutiveSummary);
                    Section(column, "Background", data.Background);
                    ListSection(column, "Scope of Work", data.ScopeOfWork);
                    ListSection(column, "Technical Requirements", data.TechnicalRequirements, numbered: true);
                    DeliverablesTable(column, data);
                    TimelineTable(column, data);
                    Section(column, "Budget Range", data.BudgetRange);
                    ListSection(column, "Evaluation Criteria", data.EvaluationCriteria, numbered: true);
                    Section(column, "Submission Guidelines", data.SubmissionGuidelines);
                    Section(column, "Terms & Conditions", data.TermsAndConditions);
                    ListSection(column, "Risks", data.Risks);
                    ListSection(column, "Assumptions", data.Assumptions);
                });
            });
        }).GeneratePdf();
    }

    private static void Section(ColumnDescriptor column, string title, string body)
    {
        column.Item().PaddingTop(10).Text(title).Bold().FontSize(14);
        column.Item().Text(body);
    }

    private static void ListSection(ColumnDescriptor column, string title, string[] items, bool numbered = false)
    {
        column.Item().PaddingTop(10).Text(title).Bold().FontSize(14);
        for (var i = 0; i < items.Length; i++)
        {
            var prefix = numbered ? $"{i + 1}. " : "• ";
            column.Item().Text($"{prefix}{items[i]}");
        }
    }

    private static void DeliverablesTable(ColumnDescriptor column, RFPData data)
    {
        column.Item().PaddingTop(10).Text("Deliverables").Bold().FontSize(14);
        column.Item().Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn();
                columns.RelativeColumn(2);
                columns.RelativeColumn();
            });
            Header(table, "Name", "Description", "Due Week");
            foreach (var item in data.Deliverables)
            {
                Cell(table, item.Name);
                Cell(table, item.Description);
                Cell(table, item.DueWeek);
            }
        });
    }

    private static void TimelineTable(ColumnDescriptor column, RFPData data)
    {
        column.Item().PaddingTop(10).Text("Project Timeline").Bold().FontSize(14);
        column.Item().Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn();
                columns.RelativeColumn();
                columns.RelativeColumn(2);
            });
            Header(table, "Phase", "Weeks", "Description");
            foreach (var item in data.Timeline.Phases)
            {
                Cell(table, item.Phase);
                Cell(table, item.Weeks);
                Cell(table, item.Description);
            }
        });
    }

    private static void Header(TableDescriptor table, params string[] values)
    {
        foreach (var value in values)
        {
            table.Cell().Border(1).Background(Colors.Grey.Lighten2).Padding(5).Text(value).Bold();
        }
    }

    private static void Cell(TableDescriptor table, string value)
    {
        table.Cell().Border(1).Padding(5).Text(value);
    }
}
