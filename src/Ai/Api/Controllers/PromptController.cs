using Contracts.Ai;
using Contracts.Ai.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromptController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> PostPrompt([FromBody] PromptRequest request)
        {
            PromptResponse response = new()
            {
                Responses = new Dictionary<AiModel, string>
                {
                    { AiModel.Claude, "Sample Claude response" },
                    { AiModel.Gpt, "Sample GPT response" },
                    { AiModel.Gemini, "Sample Gemini response" }
                }
            };

            return Ok(response);
        }
    }
}
