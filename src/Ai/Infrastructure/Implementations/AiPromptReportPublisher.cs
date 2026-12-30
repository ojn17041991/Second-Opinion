using Contracts.Ai;
using Infrastructure.Abstractions;
using Infrastructure.Options;
using Messaging.ServiceBus.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Implementations;

public class AiPromptReportPublisher(
    IMessagePublisher messagePublisher,
    IOptions<AiServiceBusOptions> options,
    ILogger<AiPromptReportPublisher> logger) : IAiPromptReportPublisher
{
    public async Task PublishAsync(PromptReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        var topicName = options.Value.TopicName;

        try
        {
            await messagePublisher.PublishAsync(topicName, report);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Failed to publish prompt report to topic '{Topic}' with {AgentResponseCount} agent responses.",
                topicName,
                report.Response.Responses.Count);
        }
    }
}
