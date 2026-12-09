using Contracts.Ai;
using Infrastructure.Ai.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Controllers
{
    /// <summary>
    /// Handles AI prompt requests by forwarding them to the AI service.
    /// </summary>
    /// <param name="aiHttpSender">The sender used to forward prompt requests.</param>
    [Route("api/[controller]")]
    [ApiController]
    public class AiController(IAiHttpSender aiHttpSender) : ControllerBase
    {
        /// <summary>
        /// Sends a prompt to the AI service and returns its response.
        /// </summary>
        /// <param name="request">The prompt request from the client.</param>
        /// <returns>An HTTP 200 result containing the prompt response.</returns>
        [HttpPost("prompt")]
        public async Task<IActionResult> PostPrompt([FromBody] PromptRequest request)
        {
            var response = await aiHttpSender.SendPromptAsync(request);

            return Ok(response);
        }
    }
}
