using Infrastructure.Options;
using Messaging.ServiceBus.Abstractions;
using Microsoft.Extensions.Options;

namespace Worker;

/// <summary>
/// Runs a background service that consumes messages from the configured Service Bus topic subscription.
/// </summary>
public class Worker(IMessageConsumer messageConsumer, IOptions<ServiceBusOptions> options) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await messageConsumer.RunAsync(
            options.Value.Topic,
            options.Value.Subscription,
            stoppingToken);
    }
}
