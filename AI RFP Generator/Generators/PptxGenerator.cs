using System.Drawing;
using RFPForge.Models;
using Spire.Presentation;
using Spire.Presentation.Drawing;

namespace RFPForge.Generators;

public sealed class PptxGenerator
{
    public byte[] Generate(RFPData data)
    {
        var presentation = new Presentation();
        presentation.SlideSize.Type = SlideSizeType.Screen16x9;
        presentation.Slides.RemoveAt(0);

        ISlide AddSlide(string title, List<string> bullets)
        {
            presentation.Slides.Append();
            var slide = presentation.Slides[presentation.Slides.Count - 1];
            slide.Layout = presentation.Masters[0].Layouts[1];

            var titleBox = slide.Shapes.AppendShape(
                ShapeType.Rectangle,
                new RectangleF(50, 30, 860, 70));
            titleBox.Fill.FillType = FillFormatType.None;
            titleBox.Line.FillType = FillFormatType.None;
            titleBox.TextFrame.Text = title;
            titleBox.TextFrame.Paragraphs[0].TextRanges[0].FontHeight = 28;
            titleBox.TextFrame.Paragraphs[0].TextRanges[0].IsBold = TriState.True;
            titleBox.TextFrame.Paragraphs[0].TextRanges[0].Fill.FillType = FillFormatType.Solid;
            titleBox.TextFrame.Paragraphs[0].TextRanges[0].Fill.SolidColor.Color = Color.FromArgb(31, 73, 125);

            if (bullets?.Count > 0)
            {
                var contentBox = slide.Shapes.AppendShape(
                    ShapeType.Rectangle,
                    new RectangleF(50, 120, 860, 380));
                contentBox.Fill.FillType = FillFormatType.None;
                contentBox.Line.FillType = FillFormatType.None;
                contentBox.TextFrame.Text = string.Join(Environment.NewLine, bullets.Select(b => "* " + b));

                for (var i = 0; i < contentBox.TextFrame.Paragraphs.Count; i++)
                {
                    if (contentBox.TextFrame.Paragraphs[i].TextRanges.Count == 0)
                    {
                        continue;
                    }

                    var range = contentBox.TextFrame.Paragraphs[i].TextRanges[0];
                    range.FontHeight = 16;
                    range.Fill.FillType = FillFormatType.Solid;
                    range.Fill.SolidColor.Color = Color.FromArgb(50, 50, 50);
                }
            }

            return slide;
        }

        void AddTitleSlide(string title, string subtitle)
        {
            presentation.Slides.Append();
            var slide = presentation.Slides[presentation.Slides.Count - 1];

            var titleBox = slide.Shapes.AppendShape(
                ShapeType.Rectangle,
                new RectangleF(50, 150, 860, 100));
            titleBox.Fill.FillType = FillFormatType.None;
            titleBox.Line.FillType = FillFormatType.None;
            titleBox.TextFrame.Text = title;
            titleBox.TextFrame.Paragraphs[0].Alignment = TextAlignmentType.Center;
            titleBox.TextFrame.Paragraphs[0].TextRanges[0].FontHeight = 36;
            titleBox.TextFrame.Paragraphs[0].TextRanges[0].IsBold = TriState.True;
            titleBox.TextFrame.Paragraphs[0].TextRanges[0].Fill.FillType = FillFormatType.Solid;
            titleBox.TextFrame.Paragraphs[0].TextRanges[0].Fill.SolidColor.Color = Color.FromArgb(31, 73, 125);

            var subBox = slide.Shapes.AppendShape(
                ShapeType.Rectangle,
                new RectangleF(50, 270, 860, 60));
            subBox.Fill.FillType = FillFormatType.None;
            subBox.Line.FillType = FillFormatType.None;
            subBox.TextFrame.Text = subtitle;
            subBox.TextFrame.Paragraphs[0].Alignment = TextAlignmentType.Center;
            subBox.TextFrame.Paragraphs[0].TextRanges[0].FontHeight = 20;
            subBox.TextFrame.Paragraphs[0].TextRanges[0].Fill.FillType = FillFormatType.Solid;
            subBox.TextFrame.Paragraphs[0].TextRanges[0].Fill.SolidColor.Color = Color.FromArgb(90, 90, 90);
        }

        AddTitleSlide(
            data.ProjectTitle ?? "Project Proposal",
            $"{data.ClientName} | {DateTime.Now:MMMM dd, yyyy}");

        AddSlide("Agenda",
        [
            "Background & Problem Statement",
            "Scope of Work",
            "Technical Requirements",
            "Key Deliverables",
            "Project Timeline",
            "Milestones",
            "Evaluation Criteria & Budget",
            "Next Steps"
        ]);

        AddSlide("Background", [data.Background ?? string.Empty]);
        AddSlide("Scope of Work", (data.ScopeOfWork ?? Array.Empty<string>()).Take(6).ToList());
        AddSlide("Technical Requirements", (data.TechnicalRequirements ?? Array.Empty<string>()).Take(6).ToList());
        AddSlide(
            "Key Deliverables",
            (data.Deliverables ?? Array.Empty<RFPData.DeliverableItem>())
                .Select(d => $"{d.Name} - Week {d.DueWeek}")
                .Take(6)
                .ToList());
        AddSlide(
            "Project Timeline",
            (data.Timeline?.Phases ?? Array.Empty<RFPData.TimelinePhase>())
                .Select(p => $"{p.Phase}: {p.Weeks} weeks - {p.Description}")
                .ToList());
        AddSlide(
            "Milestones",
            (data.Milestones ?? Array.Empty<RFPData.MilestoneItem>())
                .Select(m => $"Week {m.Week}: {m.Name}")
                .Take(6)
                .ToList());

        var evalBullets = (data.EvaluationCriteria ?? Array.Empty<string>()).Take(5).ToList();
        evalBullets.Add($"Budget: {data.BudgetRange}");
        AddSlide("Evaluation Criteria & Budget", evalBullets);

        AddSlide("Next Steps",
        [
            data.SubmissionGuidelines ?? "Contact us for submission details",
            "Review RFP document carefully",
            "Prepare technical and commercial proposal",
            "Submit before the deadline",
            "Thank you for your interest!"
        ]);

        using var stream = new MemoryStream();
        presentation.SaveToFile(stream, FileFormat.Pptx2019);
        return stream.ToArray();
    }
}
