using Configuration.AppConfiguration.Extensions;
using Configuration.AppConfiguration.Options;
using Azure.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;

namespace Configuration.UnitTests.AppConfiguration.Extensions.ServiceCollectionExtensionsTests;

public class AddAppConfigurationTests
{
    private const string ValidEndpoint = "https://ac-so-dev-test.azconfig.io";
    private readonly Mock<TokenCredential> _mockCredential = new();

    [Fact]
    public void AddAppConfiguration_ValidConfiguration_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithEndpoint(ValidEndpoint);

        // Act
        var result = services.AddAppConfiguration(configuration.Object, _mockCredential.Object);

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddAppConfiguration_ValidConfiguration_AddsAppConfigurationConfigurationSource()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithEndpoint(ValidEndpoint);

        // Act
        _ = services.AddAppConfiguration(configuration.Object, _mockCredential.Object);

        // Assert
        configuration.Verify(c => c.Add(It.IsAny<IConfigurationSource>()), Times.Once);
    }

    [Fact]
    public void AddAppConfiguration_ValidConfiguration_BindsEndpointToOptions()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithEndpoint(ValidEndpoint);

        // Act
        _ = services.AddAppConfiguration(configuration.Object, _mockCredential.Object);

        // Assert
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<AppConfigurationOptions>>();
        Assert.Equal(ValidEndpoint, options.Value.Endpoint);
    }

    [Fact]
    public void AddAppConfiguration_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfiguration([]);

        // Act
        var exception = Record.Exception(() =>
            services.AddAppConfiguration(configuration.Object, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddAppConfiguration_BlankEndpoint_ThrowsInvalidOperationException(string? endpoint)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithEndpoint(endpoint);

        // Act
        var exception = Record.Exception(() =>
            services.AddAppConfiguration(configuration.Object, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public void AddAppConfiguration_NonAbsoluteEndpoint_ThrowsUriFormatException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = CreateConfigurationWithEndpoint("not-a-valid-endpoint");

        // Act
        var exception = Record.Exception(() =>
            services.AddAppConfiguration(configuration.Object, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<UriFormatException>(exception);
    }

    private static Mock<IConfigurationManager> CreateConfigurationWithEndpoint(string? endpoint)
    {
        return CreateConfiguration(new Dictionary<string, string?>
        {
            { $"{AppConfigurationOptions.SectionName}:{nameof(AppConfigurationOptions.Endpoint)}", endpoint }
        });
    }

    private static Mock<IConfigurationManager> CreateConfiguration(Dictionary<string, string?> values)
    {
        var root = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();
        var configuration = new Mock<IConfigurationManager>();
        _ = configuration.Setup(c => c.GetSection(AppConfigurationOptions.SectionName))
            .Returns(root.GetSection(AppConfigurationOptions.SectionName));
        _ = configuration.Setup(c => c.Add(It.IsAny<IConfigurationSource>()))
            .Returns(configuration.Object);
        return configuration;
    }
}
