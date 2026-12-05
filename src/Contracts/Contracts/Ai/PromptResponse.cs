namespace Contracts.Ai
{
    public sealed record PromptResponse(IReadOnlyCollection<AgentResponse> Responses);
}
