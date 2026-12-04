using Contracts.Ai;
using Infrastructure.Ai.Abstractions;
using Infrastructure.Ai.Options;
using Messaging.Http.Abstractions;
using Microsoft.Extensions.Options;

namespace Infrastructure.Ai.Implementations
{
    public class AiHttpSender(
        IHttpMessageSender httpMessageSender,
        IOptions<AiHttpOptions> options
    ) : IAiHttpSender
    {
        public Task<PromptResponse> SendPromptAsync(PromptRequest request, CancellationToken cancellationToken = default)
        {
            return httpMessageSender.SendAsync<PromptRequest, PromptResponse>(
                HttpMethod.Post,
                new Uri(options.Value.BaseUrl),
                options.Value.PromptEndpoint,
                request,
                cancellationToken
            );
        }
    }
}
