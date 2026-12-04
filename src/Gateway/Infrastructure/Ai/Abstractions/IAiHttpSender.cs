using Contracts.Ai;

namespace Infrastructure.Ai.Abstractions
{
    public interface IAiHttpSender
    {
        Task<PromptResponse> SendPromptAsync(PromptRequest request, CancellationToken cancellationToken = default);
    }
}
