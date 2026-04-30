namespace MyMCP.DTOs;

public class CopilotRequest
{
    public string CurrentCode { get; set; } = string.Empty;
    public List<string> RelatedFiles { get; set; } = new();
    public string UserIntent { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
}