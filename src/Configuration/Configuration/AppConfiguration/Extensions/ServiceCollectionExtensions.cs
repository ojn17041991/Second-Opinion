using Azure.Core;
using Configuration.AppConfiguration.Options;
using Configuration.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Configuration.AppConfiguration.Extensions;

/// <summary>
/// Provides extension methods for registering Azure App Configuration services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Azure App Configuration as a configuration source and binds and validates AppConfigurationOptions from configuration.
    /// </summary>
    /// <param name="services">The service collection to add the options to.</param>
    /// <param name="configuration">The configuration manager containing the AppConfigurationOptions section.</param>
    /// <param name="credential">The token credential used to authenticate to App Configuration and to resolve Key Vault references.</param>
    /// <returns>The same service collection so that additional registrations can be chained.</returns>
    /// <exception cref="InvalidOperationException">The AppConfiguration section or its required properties are missing or blank.</exception>
    /// <exception cref="UriFormatException">The configured endpoint is not an absolute URI.</exception>
    public static IServiceCollection AddAppConfiguration(
        this IServiceCollection services,
        IConfigurationManager configuration,
        TokenCredential credential)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(AppConfigurationOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<AppConfigurationOptions>();

        var endpoint = new Uri(section[nameof(AppConfigurationOptions.Endpoint)]!);

        _ = configuration.AddAzureAppConfiguration(options =>
            options
                .Connect(endpoint, credential)
                .ConfigureKeyVault(keyVault => keyVault.SetCredential(credential)));

        _ = services
            .AddOptions<AppConfigurationOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        return services;
    }
}
