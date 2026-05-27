using QuestPDF.Infrastructure;
using RFPForge.Generators;
using RFPForge.Services;

AppContext.SetSwitch("System.Drawing.EnableUnixSupport", true);

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddRazorPages();
builder.Services.AddHttpClient<GeminiService>();
builder.Services.AddScoped<DocumentParserService>();
builder.Services.AddScoped<FileService>();
builder.Services.AddScoped<RfpDocxGenerator>();
builder.Services.AddScoped<SowDocxGenerator>();
builder.Services.AddScoped<PptxGenerator>();
builder.Services.AddScoped<PdfGenerator>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
