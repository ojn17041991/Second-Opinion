using Azure.Core;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using Secrets.KeyVault.Extensions;
using Secrets.KeyVault.Options;

namespace Infrastructure.UnitTests.Extensions;

public class AddSecretsKeyVaultTests
{
    private readonly Mock<TokenCredential> _mockCredential = new();

    private Mock<IConfigurationManager> CreateConfiguration(Dictionary<string, string?> values)
    {
        var root = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();
        var configuration = new Mock<IConfigurationManager>();
        configuration.Setup(c => c.GetSection(KeyVaultOptions.SectionName))
            .Returns(root.GetSection(KeyVaultOptions.SectionName));
        configuration.Setup(c => c.Add(It.IsAny<IConfigurationSource>()))
            .Returns(configuration.Object);
        return configuration;
    }

    [Fact]
    public void AddSecretsKeyVault_WithValidConfiguration_BindsOptionsSuccessfully()
    {
        // Arrange
        var services = new ServiceCollection();
        var expectedUrl = "https://myvault.vault.azure.net/";
        var configuration = CreateConfiguration(new Dictionary<string, string?>
        {
            { "Secrets:KeyVault:Url", expectedUrl }
        });

        // Act
        var result = services.AddSecretsKeyVault(configuration.Object, _mockCredential.Object);

        // Assert
        Assert.Same(services, result);
        configuration.Verify(c => c.Add(It.IsAny<AzureKeyVaultConfigurationSource>()), Times.Once);
        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<KeyVaultOptions>>();
        Assert.Equal(expectedUrl, options.Value.Url);
    }

    [Fact]
    public void AddSecretsKeyVault_AllowsMethodChaining()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfiguration(new Dictionary<string, string?>
        {
            { "Secrets:KeyVault:Url", "https://myvault.vault.azure.net/" }
        });

        // Act
        var result = services
            .AddSecretsKeyVault(configuration.Object, _mockCredential.Object)
            .AddSingleton<IConfiguration>(configuration.Object);

        // Assert
        Assert.Same(services, result);
        Assert.NotNull(services.BuildServiceProvider().GetRequiredService<IConfiguration>());
    }
}
