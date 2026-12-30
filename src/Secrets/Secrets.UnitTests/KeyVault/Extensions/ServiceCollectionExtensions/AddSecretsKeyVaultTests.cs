using Azure.Core;
using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using Secrets.KeyVault.Extensions;
using Secrets.KeyVault.Options;

namespace Secrets.UnitTests.KeyVault.Extensions.ServiceCollectionExtensions;

public class AddSecretsKeyVaultTests
{
    private const string ValidUrl = "https://myvault.vault.azure.net/";
    private readonly Mock<TokenCredential> _mockCredential = new();

    [Fact]
    public void AddSecretsKeyVault_ValidConfiguration_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithUrl(ValidUrl);

        // Act
        var result = services.AddSecretsKeyVault(configuration.Object, _mockCredential.Object);

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddSecretsKeyVault_ValidConfiguration_AddsKeyVaultConfigurationSource()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithUrl(ValidUrl);

        // Act
        _ = services.AddSecretsKeyVault(configuration.Object, _mockCredential.Object);

        // Assert
        configuration.Verify(c => c.Add(It.IsAny<AzureKeyVaultConfigurationSource>()), Times.Once);
    }

    [Fact]
    public void AddSecretsKeyVault_ValidConfiguration_BindsUrlToOptions()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithUrl(ValidUrl);

        // Act
        _ = services.AddSecretsKeyVault(configuration.Object, _mockCredential.Object);

        // Assert
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<KeyVaultOptions>>();
        Assert.Equal(ValidUrl, options.Value.Url);
    }

    [Fact]
    public void AddSecretsKeyVault_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfiguration(new Dictionary<string, string?>());

        // Act
        var exception = Record.Exception(() =>
            services.AddSecretsKeyVault(configuration.Object, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddSecretsKeyVault_BlankUrl_ThrowsInvalidOperationException(string? url)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithUrl(url);

        // Act
        var exception = Record.Exception(() =>
            services.AddSecretsKeyVault(configuration.Object, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public void AddSecretsKeyVault_NonAbsoluteUrl_ThrowsUriFormatException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithUrl("not-a-valid-url");

        // Act
        var exception = Record.Exception(() =>
            services.AddSecretsKeyVault(configuration.Object, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<UriFormatException>(exception);
    }

    private static Mock<IConfigurationManager> CreateConfigurationWithUrl(string? url)
    {
        return CreateConfiguration(new Dictionary<string, string?>
        {
            { $"{KeyVaultOptions.SectionName}:{nameof(KeyVaultOptions.Url)}", url }
        });
    }

    private static Mock<IConfigurationManager> CreateConfiguration(Dictionary<string, string?> values)
    {
        var root = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();
        var configuration = new Mock<IConfigurationManager>();
        _ = configuration.Setup(c => c.GetSection(KeyVaultOptions.SectionName))
            .Returns(root.GetSection(KeyVaultOptions.SectionName));
        _ = configuration.Setup(c => c.Add(It.IsAny<IConfigurationSource>()))
            .Returns(configuration.Object);
        return configuration;
    }
}
