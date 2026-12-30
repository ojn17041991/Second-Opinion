using Contracts.Ai.Enums;
using Infrastructure.Abstractions;
using Infrastructure.Extensions;
using Infrastructure.Implementations.Agents;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.UnitTests.Extensions.ServiceCollectionExtensionsTests;

public class AddAiGeminiAgentTests
{
    [Fact]
    public void AddAiGeminiAgent_ValidSection_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddAiGeminiAgent(BuildConfiguration(BuildValidValues()));

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddAiGeminiAgent_ValidSection_RegistersGeminiAgentAsKeyedAiAgent()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        _ = services.AddAiGeminiAgent(BuildConfiguration(BuildValidValues()));

        // Assert
        Assert.Contains(services, descriptor =>
            descriptor.ServiceType == typeof(IAiAgent) &&
            Equals(descriptor.ServiceKey, AiModel.Gemini) &&
            descriptor.KeyedImplementationType == typeof(GeminiAgent));
    }

    [Fact]
    public void AddAiGeminiAgent_MissingSection_ThrowsInvalidOperationException()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiGeminiAgent(BuildConfiguration([])));
    }

    [Theory]
    [InlineData("Ai:Agents:Gemini:BaseUrl")]
    [InlineData("Ai:Agents:Gemini:Model")]
    [InlineData("Ai:Agents:Gemini:ApiKey")]
    public void AddAiGeminiAgent_BlankRequiredValue_ThrowsInvalidOperationException(string blankKey)
    {
        // Arrange
        var services = new ServiceCollection();
        var values = BuildValidValues();
        values[blankKey] = "";

        // Act & Assert
        _ = Assert.Throws<InvalidOperationException>(() => services.AddAiGeminiAgent(BuildConfiguration(values)));
    }

    private static IConfiguration BuildConfiguration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();

    private static Dictionary<string, string?> BuildValidValues() => new()
    {
        ["Ai:Agents:Gemini:BaseUrl"] = "https://gemini.example.com/",
        ["Ai:Agents:Gemini:Model"] = "gemini-test",
        ["Ai:Agents:Gemini:ApiKey"] = "gemini-key"
    };
}
