using Contracts.Ai;
using Infrastructure.Abstractions;
using Infrastructure.Options;
using Messaging.ServiceBus.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Implementations;

public class AiPromptResponsePublisher(
    IMessagePublisher messagePublisher,
    IOptions<AiServiceBusOptions> options,
    ILogger<AiPromptResponsePublisher> logger) : IAiPromptResponsePublisher
{
    public async Task PublishAsync(PromptResponse response)
    {
        var topicName = options.Value.TopicName;

        try
        {
            await messagePublisher.PublishAsync(topicName, response);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Failed to publish prompt response to topic '{Topic}' with {AgentResponseCount} agent responses.",
                topicName,
                response.Responses.Count);
        }
    }
}
