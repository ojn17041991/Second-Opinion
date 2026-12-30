using Contracts.Ai.Enums;
using Infrastructure.Abstractions;
using Infrastructure.Extensions;
using Infrastructure.Implementations.Agents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.UnitTests.Extensions.ServiceCollectionExtensionsTests;

public class AddAiClaudeAgentTests
{
    [Fact]
    public void AddAiClaudeAgent_ValidSection_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddAiClaudeAgent(BuildConfiguration(BuildValidValues()));

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddAiClaudeAgent_ValidSection_RegistersClaudeAgentAsKeyedAiAgent()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        _ = services.AddAiClaudeAgent(BuildConfiguration(BuildValidValues()));

        // Assert
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IAiAgent) &&
            Equals(descriptor.ServiceKey, AiModel.Claude) &&
            descriptor.KeyedImplementationType == typeof(ClaudeAgent));
    }

    [Fact]
    public void AddAiClaudeAgent_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiClaudeAgent(BuildConfiguration([])));
    }

    [Theory]
    [InlineData("Ai:Agents:Claude:BaseUrl")]
    [InlineData("Ai:Agents:Claude:Model")]
    [InlineData("Ai:Agents:Claude:ApiKey")]
    [InlineData("Ai:Agents:Claude:MaxTokens")]
    public void AddAiClaudeAgent_BlankRequiredValue_ThrowsInvalidOperationException(string blankKey)
    {
        // Arrange
        var services = new ServiceCollection();
        var values = BuildValidValues();
        values[blankKey] = "";

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiClaudeAgent(BuildConfiguration(values)));
    }

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    private static Dictionary<string, string?> BuildValidValues() => new()
    {
        ["Ai:Agents:Claude:BaseUrl"] = "https://claude.example.com/",
        ["Ai:Agents:Claude:Model"] = "claude-test",
        ["Ai:Agents:Claude:ApiKey"] = "claude-key",
        ["Ai:Agents:Claude:MaxTokens"] = "1024"
    };
}
