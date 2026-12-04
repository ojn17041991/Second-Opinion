using Contracts.Ai;
using Infrastructure.Ai.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiController(IAiHttpSender aiHttpSender) : ControllerBase
    {
        [HttpPost("prompt")]
        public async Task<IActionResult> PostPrompt([FromBody] PromptRequest request)
        {
            var response = await aiHttpSender.SendPromptAsync(request);

            return Ok(response);
        }
    }
}
