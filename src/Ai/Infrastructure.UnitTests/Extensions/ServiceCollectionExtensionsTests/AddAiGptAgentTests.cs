using Infrastructure.Abstractions;
using Infrastructure.Extensions;
using Infrastructure.Implementations.Agents;
using Infrastructure.Options;
using Contracts.Ai.Enums;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.UnitTests.Extensions.ServiceCollectionExtensionsTests;

public class AddAiGptAgentTests
{
    [Fact]
    public void AddAiGptAgent_ValidSection_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddAiGptAgent(BuildConfiguration(BuildValidValues()));

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddAiGptAgent_ValidSection_RegistersGptAgentAsKeyedAiAgent()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        _ = services.AddAiGptAgent(BuildConfiguration(BuildValidValues()));

        // Assert
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IAiAgent) &&
            Equals(descriptor.ServiceKey, AiModel.Gpt) &&
            descriptor.KeyedImplementationType == typeof(GptAgent));
    }

    [Fact]
    public void AddAiGptAgent_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiGptAgent(BuildConfiguration([])));
    }

    [Theory]
    [InlineData("Ai:Agents:Gpt:Model")]
    [InlineData("Ai:Agents:Gpt:ApiKey")]
    public void AddAiGptAgent_BlankRequiredValue_ThrowsInvalidOperationException(string blankKey)
    {
        // Arrange
        var services = new ServiceCollection();
        var values = BuildValidValues();
        values[blankKey] = "";

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiGptAgent(BuildConfiguration(values)));
    }

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    private static Dictionary<string, string?> BuildValidValues() => new()
    {
        ["Ai:Agents:Gpt:Model"] = "gpt-test",
        ["Ai:Agents:Gpt:ApiKey"] = "gpt-key"
    };
}
