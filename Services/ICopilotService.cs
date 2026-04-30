using MyMCP.DTOs;

namespace MyMCP.Services;

public interface ICopilotService
{
    Task<CopilotResponse> GetSuggestionAsync(CopilotRequest request);
}