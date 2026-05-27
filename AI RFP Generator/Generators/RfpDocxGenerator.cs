using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using RFPForge.Models;

namespace RFPForge.Generators;

public sealed class RfpDocxGenerator
{
    public byte[] Generate(RFPData data)
    {
        using var stream = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document, true))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            void AddHeading(string text, int level = 1)
            {
                var para = body.AppendChild(new Paragraph());
                var run = para.AppendChild(new Run());
                var rPr = new RunProperties();
                rPr.AppendChild(new Bold());
                rPr.AppendChild(new FontSize { Val = level == 1 ? "36" : "28" });
                run.PrependChild(rPr);
                run.AppendChild(new Text(text ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });
            }

            void AddParagraph(string? text)
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    return;
                }

                var para = body.AppendChild(new Paragraph());
                var run = para.AppendChild(new Run());
                run.AppendChild(new Text(text) { Space = SpaceProcessingModeValues.Preserve });
            }

            void AddBullet(string? text)
            {
                if (string.IsNullOrWhiteSpace(text))
                {
                    return;
                }

                var para = body.AppendChild(new Paragraph());
                var pPr = para.AppendChild(new ParagraphProperties());
                pPr.AppendChild(new Indentation { Left = "720" });
                var run = para.AppendChild(new Run());
                run.AppendChild(new Text("* " + text) { Space = SpaceProcessingModeValues.Preserve });
            }

            void AddBlankLine() => body.AppendChild(new Paragraph());

            void AddTable(List<string> headers, List<List<string>> rows)
            {
                var table = body.AppendChild(new Table());
                var tblPr = new TableProperties(
                    new TableBorders(
                        new TopBorder { Val = BorderValues.Single, Size = 4 },
                        new BottomBorder { Val = BorderValues.Single, Size = 4 },
                        new LeftBorder { Val = BorderValues.Single, Size = 4 },
                        new RightBorder { Val = BorderValues.Single, Size = 4 },
                        new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                        new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }));
                table.AppendChild(tblPr);

                var headerRow = table.AppendChild(new TableRow());
                foreach (var h in headers)
                {
                    var cell = headerRow.AppendChild(new TableCell());
                    var para = cell.AppendChild(new Paragraph());
                    var run = para.AppendChild(new Run());
                    run.PrependChild(new RunProperties(new Bold()));
                    run.AppendChild(new Text(h ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve });
                }

                foreach (var row in rows)
                {
                    var tableRow = table.AppendChild(new TableRow());
                    foreach (var cell in row)
                    {
                        var tc = tableRow.AppendChild(new TableCell());
                        var para = tc.AppendChild(new Paragraph());
                        para.AppendChild(new Run(new Text(cell ?? string.Empty) { Space = SpaceProcessingModeValues.Preserve }));
                    }
                }
            }

            AddHeading(data.ProjectTitle ?? "RFP Document");
            AddParagraph(data.ClientName);
            AddParagraph(DateTime.Now.ToString("MMMM dd, yyyy"));
            AddBlankLine();

            AddHeading("Executive Summary", 2);
            AddParagraph(data.ExecutiveSummary);
            AddBlankLine();

            AddHeading("Background", 2);
            AddParagraph(data.Background);
            AddBlankLine();

            AddHeading("Scope of Work", 2);
            foreach (var item in data.ScopeOfWork ?? Array.Empty<string>())
            {
                AddBullet(item);
            }
            AddBlankLine();

            AddHeading("Technical Requirements", 2);
            foreach (var item in data.TechnicalRequirements ?? Array.Empty<string>())
            {
                AddBullet(item);
            }
            AddBlankLine();

            AddHeading("Deliverables", 2);
            AddTable(
                ["Deliverable", "Description", "Due Week"],
                (data.Deliverables ?? Array.Empty<RFPData.DeliverableItem>())
                    .Select(d => new List<string> { d.Name ?? string.Empty, d.Description ?? string.Empty, $"Week {d.DueWeek}" })
                    .ToList());
            AddBlankLine();

            AddHeading("Project Timeline", 2);
            AddTable(
                ["Phase", "Weeks", "Description"],
                (data.Timeline?.Phases ?? Array.Empty<RFPData.TimelinePhase>())
                    .Select(p => new List<string> { p.Phase ?? string.Empty, p.Weeks ?? string.Empty, p.Description ?? string.Empty })
                    .ToList());
            AddBlankLine();

            AddHeading("Budget Range", 2);
            AddParagraph(data.BudgetRange);
            AddBlankLine();

            AddHeading("Evaluation Criteria", 2);
            foreach (var item in data.EvaluationCriteria ?? Array.Empty<string>())
            {
                AddBullet(item);
            }
            AddBlankLine();

            AddHeading("Submission Guidelines", 2);
            AddParagraph(data.SubmissionGuidelines);
            AddBlankLine();

            AddHeading("Terms & Conditions", 2);
            AddParagraph(data.TermsAndConditions);
            AddBlankLine();

            AddHeading("Risks", 2);
            foreach (var item in data.Risks ?? Array.Empty<string>())
            {
                AddBullet(item);
            }
            AddBlankLine();

            AddHeading("Assumptions", 2);
            foreach (var item in data.Assumptions ?? Array.Empty<string>())
            {
                AddBullet(item);
            }

            mainPart.Document.Save();
        }

        return stream.ToArray();
    }
}
