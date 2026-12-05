using Contracts.Ai;

namespace Infrastructure.Abstractions;

public interface IAiPromptOrchestrator
{
    Task<PromptResponse> PromptAsync(PromptRequest request);
}
