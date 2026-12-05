using Azure.Core;
using Configuration.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Secrets.KeyVault.Options;

namespace Secrets.KeyVault.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSecretsKeyVault(
        this IServiceCollection services,
        IConfigurationManager configuration,
        TokenCredential credential)
    {
        var section = configuration.GetSection(KeyVaultOptions.SectionName);
        section.ValidateConfigurationSection();
        section.ValidateConfigurationProperties<KeyVaultOptions>();

        configuration.AddAzureKeyVault(new Uri(section[nameof(KeyVaultOptions.Url)]!), credential);

        services
            .AddOptions<KeyVaultOptions>()
            .Configure(section.Bind)
            .ValidateOnStart();

        return services;
    }
}
