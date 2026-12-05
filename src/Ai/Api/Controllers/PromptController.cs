using Contracts.Ai;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromptController : ControllerBase
    {
        [HttpPost]
        public IActionResult PostPrompt([FromBody] PromptRequest request)
        {
            return Problem(statusCode: StatusCodes.Status501NotImplemented, detail: "Prompt handling is not yet implemented.");
        }
    }
}
