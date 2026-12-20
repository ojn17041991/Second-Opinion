using Contracts.Ai;
using Infrastructure.Ai.Abstractions;
using Infrastructure.Ai.Options;
using Messaging.Http.Abstractions;
using Microsoft.Extensions.Options;

namespace Infrastructure.Ai.Implementations
{
    /// <summary>
    /// Sends prompt requests to the AI service over HTTP.
    /// </summary>
    /// <param name="httpMessageSender">The sender used to make the HTTP request.</param>
    /// <param name="options">The options containing the AI service base URL and prompt endpoint.</param>
    public class AiHttpSender(
        IHttpMessageSender httpMessageSender,
        IOptions<AiHttpOptions> options
    ) : IAiHttpSender
    {
        /// <inheritdoc />
        public async Task<PromptResponse> SendPromptAsync(PromptRequest request, CancellationToken cancellationToken = default)
        {
            return await httpMessageSender.SendAsync<PromptRequest, PromptResponse>(
                HttpMethod.Post,
                new Uri(options.Value.BaseUrl),
                options.Value.PromptEndpoint,
                request,
                cancellationToken
            );
        }
    }
}
