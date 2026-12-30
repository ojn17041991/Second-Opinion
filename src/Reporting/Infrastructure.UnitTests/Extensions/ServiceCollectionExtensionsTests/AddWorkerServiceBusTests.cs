using Infrastructure.Extensions;
using Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.UnitTests.Extensions.ServiceCollectionExtensionsTests;

public class AddWorkerServiceBusTests
{
    [Fact]
    public void AddWorkerServiceBus_ValidSection_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration();

        // Act
        var result = services.AddWorkerServiceBus(configuration);

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddWorkerServiceBus_ValidSection_BindsTopic()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(topic: "orders");

        // Act
        _ = services.AddWorkerServiceBus(configuration);
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<ServiceBusOptions>>().Value;

        // Assert
        Assert.Equal("orders", options.Topic);
    }

    [Fact]
    public void AddWorkerServiceBus_ValidSection_BindsSubscription()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(subscription: "worker");

        // Act
        _ = services.AddWorkerServiceBus(configuration);
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<ServiceBusOptions>>().Value;

        // Assert
        Assert.Equal("worker", options.Subscription);
    }

    [Fact]
    public void AddWorkerServiceBus_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration([]);

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddWorkerServiceBus(configuration));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AddWorkerServiceBus_BlankTopic_ThrowsInvalidOperationException(string? topic)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(topic: topic);

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddWorkerServiceBus(configuration));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AddWorkerServiceBus_BlankSubscription_ThrowsInvalidOperationException(string? subscription)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(subscription: subscription);

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddWorkerServiceBus(configuration));
    }

    [Fact]
    public void AddWorkerServiceBus_BlankSubscription_ExceptionMessageNamesSubscription()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildValidConfiguration(subscription: " ");

        // Act
        var exception = Assert.Throws<InvalidOperationException>(() => services.AddWorkerServiceBus(configuration));

        // Assert
        Assert.Contains("Subscription", exception.Message, StringComparison.Ordinal);
    }

    private static IConfiguration BuildValidConfiguration(string? topic = "orders", string? subscription = "worker") =>
        BuildConfiguration(new Dictionary<string, string?>
        {
            ["Worker:ServiceBus:Topic"] = topic,
            ["Worker:ServiceBus:Subscription"] = subscription
        });

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();
}
