using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RFPForge.Services;

namespace RFPForge.Pages;

public sealed class DownloadModel : PageModel
{
    private readonly FileService _fileService;

    public DownloadModel(FileService fileService)
    {
        _fileService = fileService;
    }

    public IActionResult OnGet(string file, string type)
    {
        if (string.IsNullOrWhiteSpace(file) || string.IsNullOrWhiteSpace(type))
        {
            return BadRequest();
        }

        var path = _fileService.GetGeneratedFilePath(file);
        if (!System.IO.File.Exists(path))
        {
            return NotFound();
        }

        var contentType = type.ToLowerInvariant() switch
        {
            "docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            "pdf" => "application/pdf",
            _ => "application/octet-stream"
        };

        return PhysicalFile(path, contentType, Path.GetFileName(file));
    }
}
