namespace Contracts.Ai
{
    /// <summary>
    /// Contains the responses returned by each AI model for a prompt.
    /// </summary>
    /// <param name="Responses">The responses from the AI models that were queried.</param>
    public sealed record PromptResponse(IReadOnlyCollection<AgentResponse> Responses);
}
