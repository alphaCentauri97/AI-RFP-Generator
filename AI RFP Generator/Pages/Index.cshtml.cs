using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RFPForge.Generators;
using RFPForge.Services;

namespace RFPForge.Pages;

public sealed class IndexModel : PageModel
{
    private readonly GeminiService _geminiService;
    private readonly DocumentParserService _documentParserService;
    private readonly RfpDocxGenerator _rfpDocxGenerator;
    private readonly SowDocxGenerator _sowDocxGenerator;
    private readonly PptxGenerator _pptxGenerator;
    private readonly PdfGenerator _pdfGenerator;
    private readonly FileService _fileService;

    public IndexModel(
        GeminiService geminiService,
        DocumentParserService documentParserService,
        RfpDocxGenerator rfpDocxGenerator,
        SowDocxGenerator sowDocxGenerator,
        PptxGenerator pptxGenerator,
        PdfGenerator pdfGenerator,
        FileService fileService)
    {
        _geminiService = geminiService;
        _documentParserService = documentParserService;
        _rfpDocxGenerator = rfpDocxGenerator;
        _sowDocxGenerator = sowDocxGenerator;
        _pptxGenerator = pptxGenerator;
        _pdfGenerator = pdfGenerator;
        _fileService = fileService;
    }

    [BindProperty, Display(Name = "Project Name"), Required]
    public string ProjectName { get; set; } = string.Empty;

    [BindProperty, Display(Name = "Client Name"), Required]
    public string ClientName { get; set; } = string.Empty;

    [BindProperty, Display(Name = "Requirements"), Required]
    public string Requirements { get; set; } = string.Empty;

    public string? ErrorMessage { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostParseFileAsync(IFormFile upload, CancellationToken cancellationToken)
    {
        if (upload is null || upload.Length == 0)
        {
            return BadRequest(new { error = "Choose a PDF, DOCX, or TXT file." });
        }

        try
        {
            var text = await _documentParserService.ExtractTextAsync(upload, cancellationToken);
            return new JsonResult(new { text });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    public async Task<IActionResult> OnPostGenerateAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            _fileService.CleanOldFiles();
            var data = await _geminiService.GenerateAsync(Requirements, ProjectName, ClientName, cancellationToken);

            var rfpFile = await _fileService.SaveAsync(data.ProjectTitle, "RFP", "docx", _rfpDocxGenerator.Generate(data), cancellationToken);
            var sowFile = await _fileService.SaveAsync(data.ProjectTitle, "SOW", "docx", _sowDocxGenerator.Generate(data), cancellationToken);
            var pptxFile = await _fileService.SaveAsync(data.ProjectTitle, "Presentation", "pptx", _pptxGenerator.Generate(data), cancellationToken);
            var pdfFile = await _fileService.SaveAsync(data.ProjectTitle, "PDF", "pdf", _pdfGenerator.Generate(data), cancellationToken);

            TempData["RFPData"] = JsonSerializer.Serialize(data);
            TempData["RfpFile"] = rfpFile;
            TempData["SowFile"] = sowFile;
            TempData["PptxFile"] = pptxFile;
            TempData["PdfFile"] = pdfFile;

            return RedirectToPage("/Result");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            return Page();
        }
    }
}
