using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyMCP.DTOs;
using MyMCP.Infrastructure;
using MyMCP.Models;

namespace MyMCP.Services;

public class CopilotService : ICopilotService
{
    private readonly HttpClient _httpClient;
    private readonly LlmSettings _llmSettings;
    private readonly ILogger<CopilotService> _logger;

    public CopilotService(HttpClient httpClient, IOptions<LlmSettings> llmSettings, ILogger<CopilotService> logger)
    {
        _httpClient = httpClient;
        _llmSettings = llmSettings.Value;
        _logger = logger;
    }

    public async Task<CopilotResponse> GetSuggestionAsync(CopilotRequest request)
    {
        try
        {
            // Build the LLM request in MCP style
            var llmRequest = new LlmRequest
            {
                System = "Você é um assistente especialista em programação. Forneça sugestões de código claras e explicações detalhadas.",
                User = request.UserIntent,
                Context = new Context
                {
                    CurrentFile = request.CurrentCode,
                    RelatedFiles = request.RelatedFiles,
                    Language = request.Language
                }
            };

            // Serialize to JSON
            var jsonContent = JsonSerializer.Serialize(llmRequest);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Add API key to headers if needed
            if (!string.IsNullOrEmpty(_llmSettings.ApiKey))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _llmSettings.ApiKey);
            }

            // Send request to LLM API
            var response = await _httpClient.PostAsync(_llmSettings.ApiUrl, content);
            response.EnsureSuccessStatusCode();

            // For simplicity, assume the response is a JSON with "suggestion" and "explanation"
            // In a real scenario, parse the actual LLM response format
            var responseContent = await response.Content.ReadAsStringAsync();
            var llmResponse = JsonSerializer.Deserialize<LlmResponse>(responseContent);

            return new CopilotResponse
            {
                Suggestion = llmResponse?.Suggestion ?? "No suggestion available",
                Explanation = llmResponse?.Explanation ?? "No explanation available"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting suggestion from LLM");
            return new CopilotResponse
            {
                Suggestion = "Error occurred",
                Explanation = "Unable to generate suggestion due to an error."
            };
        }
    }

    // Placeholder for LLM response
    private class LlmResponse
    {
        public string Suggestion { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
    }
}