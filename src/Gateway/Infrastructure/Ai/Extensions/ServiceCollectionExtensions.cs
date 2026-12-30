using Configuration.Extensions;
using Infrastructure.Ai.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Ai.Extensions;

/// <summary>
/// Provides extension methods for registering AI HTTP gateway services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Binds and validates AiHttpOptions from the Services:Ai configuration section at startup.
    /// </summary>
    /// <param name="services">The service collection to add the options to.</param>
    /// <param name="configuration">The configuration containing the AiHttpOptions section.</param>
    /// <returns>The same service collection so that additional registrations can be chained.</returns>
    public static IServiceCollection AddGatewayAiHttp(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(AiHttpOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<AiHttpOptions>();

        _ = services
            .AddOptions<AiHttpOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        return services;
    }
}
