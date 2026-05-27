using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RFPForge.Models;

namespace RFPForge.Pages;

public sealed class ResultModel : PageModel
{
    public RFPData Data { get; private set; } = new();
    public string RfpFile { get; private set; } = string.Empty;
    public string SowFile { get; private set; } = string.Empty;
    public string PptxFile { get; private set; } = string.Empty;
    public string PdfFile { get; private set; } = string.Empty;

    public IActionResult OnGet()
    {
        var json = TempData.Peek("RFPData") as string;
        if (string.IsNullOrWhiteSpace(json))
        {
            return RedirectToPage("/Index");
        }

        Data = JsonSerializer.Deserialize<RFPData>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new RFPData();
        RfpFile = TempData.Peek("RfpFile") as string ?? string.Empty;
        SowFile = TempData.Peek("SowFile") as string ?? string.Empty;
        PptxFile = TempData.Peek("PptxFile") as string ?? string.Empty;
        PdfFile = TempData.Peek("PdfFile") as string ?? string.Empty;

        return Page();
    }
}
