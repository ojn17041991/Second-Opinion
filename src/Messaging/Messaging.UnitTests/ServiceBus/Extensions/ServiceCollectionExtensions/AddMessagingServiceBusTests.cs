using Azure.Core;
using Azure.Messaging.ServiceBus;
using Messaging.ServiceBus.Abstractions;
using Messaging.ServiceBus.Extensions;
using Messaging.ServiceBus.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
using Consumer = Messaging.ServiceBus.Implementations.ServiceBusMessageConsumer;
using Publisher = Messaging.ServiceBus.Implementations.ServiceBusMessagePublisher;

namespace Messaging.UnitTests.ServiceBus.Extensions.ServiceCollectionExtensions;

public class AddMessagingServiceBusTests
{
    private const string ValidNamespace = "test.servicebus.windows.net";
    private readonly Mock<TokenCredential> _mockCredential = new();

    [Fact]
    public void AddMessagingServiceBus_ValidConfiguration_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = CreateServices();
        var configuration = CreateConfigurationWithNamespace(ValidNamespace);

        // Act
        var result = services.AddMessagingServiceBus(configuration, _mockCredential.Object);

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddMessagingServiceBus_ValidConfiguration_RegistersClientForConfiguredNamespace()
    {
        // Arrange
        var services = CreateServices();
        var configuration = CreateConfigurationWithNamespace(ValidNamespace);

        // Act
        _ = services.AddMessagingServiceBus(configuration, _mockCredential.Object);

        // Assert
        var client = services.BuildServiceProvider().GetRequiredService<ServiceBusClient>();
        Assert.Equal(ValidNamespace, client.FullyQualifiedNamespace);
    }

    [Fact]
    public void AddMessagingServiceBus_ValidConfiguration_RegistersPublisher()
    {
        // Arrange
        var services = CreateServices();
        var configuration = CreateConfigurationWithNamespace(ValidNamespace);

        // Act
        _ = services.AddMessagingServiceBus(configuration, _mockCredential.Object);

        // Assert
        var publisher = services.BuildServiceProvider().GetRequiredService<IMessagePublisher>();
        _ = Assert.IsType<Publisher>(publisher);
    }

    [Fact]
    public void AddMessagingServiceBus_ValidConfiguration_RegistersConsumer()
    {
        // Arrange
        var services = CreateServices();
        var configuration = CreateConfigurationWithNamespace(ValidNamespace);

        // Act
        _ = services.AddMessagingServiceBus(configuration, _mockCredential.Object);

        // Assert
        var consumer = services.BuildServiceProvider().GetRequiredService<IMessageConsumer>();
        _ = Assert.IsType<Consumer>(consumer);
    }

    [Fact]
    public void AddMessagingServiceBus_ValidConfiguration_BindsOptionsFromConfiguration()
    {
        // Arrange
        var services = CreateServices();
        var configuration = CreateConfigurationWithNamespace(ValidNamespace);

        // Act
        _ = services.AddMessagingServiceBus(configuration, _mockCredential.Object);

        // Assert
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<ServiceBusOptions>>();
        Assert.Equal(ValidNamespace, options.Value.FullyQualifiedNamespace);
    }

    [Fact]
    public void AddMessagingServiceBus_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = CreateServices();
        var configuration = CreateConfiguration(new Dictionary<string, string?>());

        // Act
        var exception = Record.Exception(() =>
            services.AddMessagingServiceBus(configuration, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddMessagingServiceBus_BlankNamespace_ThrowsInvalidOperationException(string? fullyQualifiedNamespace)
    {
        // Arrange
        var services = CreateServices();
        var configuration = CreateConfigurationWithNamespace(fullyQualifiedNamespace);

        // Act
        var exception = Record.Exception(() =>
            services.AddMessagingServiceBus(configuration, _mockCredential.Object));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    private static IServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        _ = services.AddLogging();
        return services;
    }

    private static IConfiguration CreateConfiguration(Dictionary<string, string?> values)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();
    }

    private static IConfiguration CreateConfigurationWithNamespace(string? fullyQualifiedNamespace)
    {
        return CreateConfiguration(new Dictionary<string, string?>
        {
            { $"{ServiceBusOptions.SectionName}:{nameof(ServiceBusOptions.FullyQualifiedNamespace)}", fullyQualifiedNamespace }
        });
    }
}
