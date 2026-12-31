using Contracts.Ai;
using Infrastructure.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    /// <summary>
    /// Handles prompt requests for the AI service.
    /// </summary>
    /// <param name="orchestrator">The orchestrator used to process prompt requests.</param>
    [Route(AiEndpoints.Prompt)]
    [ApiController]
    public class PromptController(IAiPromptOrchestrator orchestrator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> PostPrompt([FromBody] PromptRequest request)
        {
            return Ok(await orchestrator.PromptAsync(request));
        }
    }
}
