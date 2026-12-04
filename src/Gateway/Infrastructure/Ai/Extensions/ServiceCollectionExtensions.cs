using Configuration.Extensions;
using Infrastructure.Ai.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Ai.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGatewayAiHttp(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(AiHttpOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<AiHttpOptions>();

        services
            .AddOptions<AiHttpOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        return services;
    }
}
