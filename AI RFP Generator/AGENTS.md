# AGENTS.md — RFPForge Project Instructions

## Project
ASP.NET Core 8 Razor Pages application. Single project. No auth. No database.

## Tech Stack
- .NET 8 SDK
- NuGet packages: DocumentFormat.OpenXml, QuestPDF, PdfPig
- Bootstrap 5 via CDN only (no npm, no node_modules)
- Gemini 1.5 Flash REST API for AI

## Build & Run Commands
dotnet build
dotnet run
dotnet watch run

## Test Commands
dotnet build --no-incremental
# After run: manually test http://localhost:5000

## Code Conventions
- All services use constructor dependency injection
- All Gemini API calls must be async/await
- Use C# records for DTOs
- One class per file
- Folder structure:
  /Services     → GeminiService.cs, DocumentParserService.cs
  /Generators   → RfpDocxGenerator.cs, SowDocxGenerator.cs, PptxGenerator.cs, PdfGenerator.cs  
  /Models       → RFPData.cs (single model matching Gemini JSON output)
  /Pages        → Index.cshtml, Result.cshtml
  /wwwroot/generated → all output files saved here

## API Key
Read from appsettings.json key path: Gemini:ApiKey
Never hardcode the key in any .cs file.

## File Output
Save all generated documents to wwwroot/generated/
Clean files older than 24 hours on every new generation request.

## Definition of Done
App is complete when:
1. dotnet build passes with zero errors
2. Home page loads with two tabs (Paste text / Upload file)
3. Submitting requirements calls Gemini API and shows loading spinner
4. Result page appears with 4 working download buttons
5. All 4 files (RFP docx, SOW docx, PPTX, PDF) open without errors
6. File upload works for PDF and DOCX inputs
7. Start Over button returns to home page