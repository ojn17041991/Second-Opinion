using Contracts.Ai;
using Messaging.ServiceBus.Abstractions;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Implementations;

public class AiPromptResponseHandler(ILogger<AiPromptResponseHandler> logger) : BaseMessageHandler<PromptResponse>
{
    public override Task HandleAsync(PromptResponse message, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Received prompt response event with {AgentResponseCount} agent responses.",
            message.Responses.Count);

        return Task.CompletedTask;
    }
}
