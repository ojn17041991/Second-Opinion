using Messaging.Http.Abstractions;
using Messaging.Http.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Sender = Messaging.Http.Implementations.HttpMessageSender;

namespace Messaging.UnitTests.Http.Extensions.ServiceCollectionExtensionsTests;

public class AddMessagingHttpTests
{
    [Fact]
    public void AddMessagingHttp_ValidServices_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddMessagingHttp();

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddMessagingHttp_ValidServices_RegistersHttpMessageSender()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        _ = services.AddMessagingHttp();

        // Assert
        var provider = services.BuildServiceProvider();
        _ = Assert.IsType<Sender>(provider.GetRequiredService<IHttpMessageSender>());
    }

    [Fact]
    public void AddMessagingHttp_ValidServices_RegistersMessageSenderAsSingleton()
    {
        // Arrange
        var services = new ServiceCollection();
        _ = services.AddMessagingHttp();
        var provider = services.BuildServiceProvider();

        // Act
        var first = provider.GetRequiredService<IHttpMessageSender>();
        var second = provider.GetRequiredService<IHttpMessageSender>();

        // Assert
        Assert.Same(first, second);
    }
}
