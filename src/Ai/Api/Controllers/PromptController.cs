using Contracts.Ai;
using Infrastructure.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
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
