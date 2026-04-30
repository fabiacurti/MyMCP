namespace MyMCP.Models;

public class LlmRequest
{
    public string System { get; set; } = string.Empty;
    public string User { get; set; } = string.Empty;
    public Context Context { get; set; } = new();
}

public class Context
{
    public string CurrentFile { get; set; } = string.Empty;
    public List<string> RelatedFiles { get; set; } = new();
    public string Language { get; set; } = string.Empty;
}