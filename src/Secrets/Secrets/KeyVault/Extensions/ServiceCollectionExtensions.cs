using Azure.Core;
using Configuration.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Secrets.KeyVault.Options;

namespace Secrets.KeyVault.Extensions;

/// <summary>
/// Provides extension methods for registering Azure Key Vault secrets services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Azure Key Vault as a configuration source and binds and validates KeyVaultOptions from configuration.
    /// </summary>
    /// <param name="services">The service collection to add the options to.</param>
    /// <param name="configuration">The configuration manager containing the KeyVaultOptions section.</param>
    /// <param name="credential">The token credential used to authenticate to Key Vault.</param>
    /// <returns>The same service collection so that additional registrations can be chained.</returns>
    public static IServiceCollection AddSecretsKeyVault(
        this IServiceCollection services,
        IConfigurationManager configuration,
        TokenCredential credential)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(KeyVaultOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<KeyVaultOptions>();

        _ = configuration.AddAzureKeyVault(new Uri(section[nameof(KeyVaultOptions.Url)]!), credential);

        _ = services
            .AddOptions<KeyVaultOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        return services;
    }
}
