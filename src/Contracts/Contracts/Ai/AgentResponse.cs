using Contracts.Ai.Enums;

namespace Contracts.Ai
{
    /// <summary>
    /// Contains the result of querying a single AI model.
    /// </summary>
    /// <param name="Model">The AI model that produced the response.</param>
    /// <param name="Success">Whether the AI model returned a response successfully.</param>
    /// <param name="Response">The response text returned by the AI model.</param>
    public sealed record AgentResponse(AiModel Model, bool Success, string Response);
}
