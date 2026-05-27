using System.Text.RegularExpressions;

namespace RFPForge.Services;

public sealed partial class FileService
{
    private readonly IWebHostEnvironment _environment;

    public FileService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public string GeneratedDirectory
    {
        get
        {
            var path = Path.Combine(_environment.WebRootPath, "generated");
            Directory.CreateDirectory(path);
            return path;
        }
    }

    public void CleanOldFiles()
    {
        var cutoff = DateTime.UtcNow.AddHours(-24);
        foreach (var file in Directory.EnumerateFiles(GeneratedDirectory))
        {
            var info = new FileInfo(file);
            if (info.Name.StartsWith(".", StringComparison.Ordinal))
            {
                continue;
            }

            if (info.LastWriteTimeUtc < cutoff)
            {
                info.Delete();
            }
        }
    }

    public async Task<string> SaveAsync(string projectTitle, string documentType, string extension, byte[] content, CancellationToken cancellationToken = default)
    {
        var safeProjectTitle = FileNameUnsafeCharacters().Replace(projectTitle, string.Empty);
        if (string.IsNullOrWhiteSpace(safeProjectTitle))
        {
            safeProjectTitle = "Project";
        }

        var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        var fileName = $"{safeProjectTitle}_{documentType}_{timestamp}.{extension.TrimStart('.')}";
        var path = Path.Combine(GeneratedDirectory, fileName);
        await File.WriteAllBytesAsync(path, content, cancellationToken);
        return fileName;
    }

    public string GetGeneratedFilePath(string fileName)
    {
        var safeName = Path.GetFileName(fileName);
        return Path.Combine(GeneratedDirectory, safeName);
    }

    [GeneratedRegex(@"[^A-Za-z0-9]+")]
    private static partial Regex FileNameUnsafeCharacters();
}
