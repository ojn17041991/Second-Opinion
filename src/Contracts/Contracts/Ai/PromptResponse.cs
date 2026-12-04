using Contracts.Ai.Enums;

namespace Contracts.Ai
{
    public record PromptResponse
    {
        public IDictionary<AiModel, string> Responses { get; init; } = new Dictionary<AiModel, string>();
    }
}
