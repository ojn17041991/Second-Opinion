using Azure.Core;
using Azure.Messaging.ServiceBus;
using Configuration.Extensions;
using Messaging.ServiceBus.Abstractions;
using Messaging.ServiceBus.Implementations;
using Messaging.ServiceBus.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Messaging.ServiceBus.Extensions;

/// <summary>
/// Provides extension methods for registering Azure Service Bus messaging services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Azure Service Bus messaging services and binds and validates ServiceBusOptions from configuration at startup.
    /// The application must start the consumer.
    /// </summary>
    /// <param name="services">The service collection to add messaging services to.</param>
    /// <param name="configuration">The application configuration containing the ServiceBusOptions section.</param>
    /// <param name="credential">The token credential used to authenticate the ServiceBusClient.</param>
    /// <returns>The same service collection so that additional registrations can be chained.</returns>
    public static IServiceCollection AddMessagingServiceBus(
        this IServiceCollection services,
        IConfiguration configuration,
        TokenCredential credential)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(ServiceBusOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<ServiceBusOptions>();

        _ = services
            .AddOptions<ServiceBusOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        _ = services.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<ServiceBusOptions>>();
            return new ServiceBusClient(options.Value.FullyQualifiedNamespace, credential);
        });

        _ = services.AddSingleton<IMessagePublisher, ServiceBusMessagePublisher>();
        _ = services.AddSingleton<IMessageConsumer, ServiceBusMessageConsumer>();

        return services;
    }
}