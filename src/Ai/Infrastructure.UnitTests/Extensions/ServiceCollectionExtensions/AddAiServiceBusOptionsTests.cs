using Infrastructure.Extensions;
using Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.UnitTests.Extensions.ServiceCollectionExtensions;

public class AddAiServiceBusOptionsTests
{
    [Fact]
    public void AddAiServiceBusOptions_ValidSection_BindsTopicName()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(new Dictionary<string, string?>
        {
            ["Ai:Messaging:ServiceBus:TopicName"] = "sbt-so-prompt"
        });

        // Act
        _ = services.AddAiServiceBusOptions(configuration);
        var options = services.BuildServiceProvider().GetRequiredService<IOptions<AiServiceBusOptions>>().Value;

        // Assert
        Assert.Equal("sbt-so-prompt", options.TopicName);
    }

    [Fact]
    public void AddAiServiceBusOptions_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(new Dictionary<string, string?>());

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiServiceBusOptions(configuration));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void AddAiServiceBusOptions_BlankTopicName_ThrowsInvalidOperationException(string? topicName)
    {
        // Arrange
        var services = new ServiceCollection();
        var configuration = BuildConfiguration(new Dictionary<string, string?>
        {
            ["Ai:Messaging:ServiceBus:TopicName"] = topicName
        });

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiServiceBusOptions(configuration));
    }

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();
}
