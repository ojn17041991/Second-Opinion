using Contracts.Ai.Enums;

namespace Contracts.Ai
{
    public sealed record AgentResponse(AiModel Model, bool Success, string Response);
}
