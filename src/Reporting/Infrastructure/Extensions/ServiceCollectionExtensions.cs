using Configuration.Extensions;
using Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

/// <summary>
/// Provides extension methods for registering worker services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Binds and validates ServiceBusOptions from the Worker:ServiceBus configuration section at startup.
    /// </summary>
    /// <param name="services">The service collection to add the options to.</param>
    /// <param name="configuration">The configuration containing the ServiceBusOptions section.</param>
    /// <returns>The same service collection so that additional registrations can be chained.</returns>
    public static IServiceCollection AddWorkerServiceBus(
        this IServiceCollection services,
        IConfiguration configuration)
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

        return services;
    }
}
