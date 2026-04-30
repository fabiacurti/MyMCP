using Microsoft.AspNetCore.Mvc;
using MyMCP.DTOs;
using MyMCP.Services;

namespace MyMCP.Controllers;

[ApiController]
[Route("copilot")]
public class CopilotController : ControllerBase
{
    private readonly ICopilotService _copilotService;

    public CopilotController(ICopilotService copilotService)
    {
        _copilotService = copilotService;
    }

    [HttpPost("suggest")]
    public async Task<IActionResult> Suggest([FromBody] CopilotRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.CurrentCode) || string.IsNullOrEmpty(request.UserIntent))
        {
            return BadRequest("Invalid request data");
        }

        var response = await _copilotService.GetSuggestionAsync(request);
        return Ok(response);
    }
}