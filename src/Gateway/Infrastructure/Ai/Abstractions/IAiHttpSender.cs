using Contracts.Ai;

namespace Infrastructure.Ai.Abstractions
{
    /// <summary>
    /// Defines a contract for sending prompt requests to the AI service.
    /// </summary>
    public interface IAiHttpSender
    {
        /// <summary>
        /// Sends a prompt to the AI service and returns its response.
        /// </summary>
        /// <param name="request">The prompt request to send.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation, containing the prompt response.</returns>
        Task<PromptResponse> SendPromptAsync(PromptRequest request, CancellationToken cancellationToken = default);
    }
}
