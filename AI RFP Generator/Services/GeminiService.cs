using System.Net.Http.Json;
using System.Text.Json;
using RFPForge.Models;

namespace RFPForge.Services;

public sealed class GeminiService
{
    private const string SystemPrompt = "You are a senior RFP consultant. Given project requirements, return ONLY valid JSON. No markdown, no backticks, pure JSON.";
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _jsonOptions.Converters.Add(new FlexibleStringJsonConverter());
    }

    public async Task<RFPData> GenerateAsync(string requirements, string projectName, string clientName, CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["Gemini:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "PASTE_YOUR_KEY_HERE")
        {
            throw new InvalidOperationException("Gemini API key is missing. Add it to appsettings.json under Gemini:ApiKey.");
        }

        var prompt = $$"""
        Project Name: {{projectName}}
        Client Name: {{clientName}}

        Return JSON with exactly these camelCase fields:
        projectTitle, clientName, executiveSummary, background,
        scopeOfWork: string[],
        technicalRequirements: string[],
        deliverables: [{ name, description, dueWeek }],
        timeline: { totalWeeks, phases: [{ phase, weeks, description }] },
        budgetRange,
        evaluationCriteria: string[],
        submissionGuidelines,
        termsAndConditions,
        risks: string[],
        assumptions: string[],
        milestones: [{ name, week, deliverable }]

        Requirements:
        {{requirements}}
        """;

        var requestBody = new
        {
            system_instruction = new
            {
                parts = new[] { new { text = SystemPrompt } }
            },
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = prompt } }
                }
            },
            generationConfig = new
            {
                temperature = 0.3,
                maxOutputTokens = 8192,
                responseMimeType = "application/json"
            }
        };

        var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={Uri.EscapeDataString(apiKey)}";
        HttpResponseMessage? response = null;

        for (var attempt = 0; attempt < 3; attempt++)
        {
            response = await _httpClient.PostAsJsonAsync(endpoint, requestBody, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                break;
            }

            if (attempt < 2)
            {
                await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
            }
        }

        if (response is null || !response.IsSuccessStatusCode)
        {
            var error = response is null ? "No response from Gemini." : await response.Content.ReadAsStringAsync(cancellationToken);
            throw new HttpRequestException($"Gemini API request failed. {error}");
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var geminiResponse = await JsonSerializer.DeserializeAsync<GeminiResponse>(stream, _jsonOptions, cancellationToken);
        var json = geminiResponse?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;

        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidOperationException("Gemini returned an empty response.");
        }

        json = CleanJson(json);
        var data = JsonSerializer.Deserialize<RFPData>(json, _jsonOptions);
        if (data is null)
        {
            throw new InvalidOperationException("Gemini returned JSON that could not be mapped to RFPData.");
        }

        return Normalize(data, projectName, clientName);
    }

    private static RFPData Normalize(RFPData data, string projectName, string clientName)
    {
        return data with
        {
            ProjectTitle = string.IsNullOrWhiteSpace(data.ProjectTitle) ? projectName : data.ProjectTitle,
            ClientName = string.IsNullOrWhiteSpace(data.ClientName) ? clientName : data.ClientName,
            ScopeOfWork = data.ScopeOfWork ?? [],
            TechnicalRequirements = data.TechnicalRequirements ?? [],
            Deliverables = data.Deliverables ?? [],
            Timeline = data.Timeline is null ? new RFPData.TimelineInfo() : data.Timeline with { Phases = data.Timeline.Phases ?? [] },
            EvaluationCriteria = data.EvaluationCriteria ?? [],
            Risks = data.Risks ?? [],
            Assumptions = data.Assumptions ?? [],
            Milestones = data.Milestones ?? []
        };
    }

    private static string CleanJson(string json)
    {
        var trimmed = json.Trim();
        if (trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            trimmed = trimmed.Trim('`').Trim();
            if (trimmed.StartsWith("json", StringComparison.OrdinalIgnoreCase))
            {
                trimmed = trimmed[4..].Trim();
            }
        }

        var firstBrace = trimmed.IndexOf('{');
        var lastBrace = trimmed.LastIndexOf('}');
        return firstBrace >= 0 && lastBrace > firstBrace
            ? trimmed[firstBrace..(lastBrace + 1)]
            : trimmed;
    }

    private sealed record GeminiResponse(GeminiCandidate[]? Candidates);
    private sealed record GeminiCandidate(GeminiContent? Content);
    private sealed record GeminiContent(GeminiPart[]? Parts);
    private sealed record GeminiPart(string? Text);
}
