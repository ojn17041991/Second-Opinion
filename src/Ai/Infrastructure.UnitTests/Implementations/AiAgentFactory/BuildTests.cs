using Contracts.Ai;
using Contracts.Ai.Enums;
using Exceptions.Exceptions;
using Infrastructure.Abstractions;
using Infrastructure.UnitTests.Fakes;
using Microsoft.Extensions.DependencyInjection;
using Sut = Infrastructure.Implementations.AiAgentFactory;

namespace Infrastructure.UnitTests.Implementations.AiAgentFactory;

public class BuildTests
{
    [Fact]
    public void Build_SupportedModel_ReturnsRegisteredAgent()
    {
        // Arrange
        var agent = new FakeAiAgent(AiModel.Claude);
        var factory = BuildFactory(agent);

        // Act
        var result = factory.Build(BuildRequest(AiModel.Claude));

        // Assert
        Assert.Same(agent, result.Single());
    }

    [Fact]
    public void Build_MultipleSupportedModels_ReturnsOneAgentPerModel()
    {
        // Arrange
        var factory = BuildFactory(new FakeAiAgent(AiModel.Claude), new FakeAiAgent(AiModel.Gpt));

        // Act
        var result = factory.Build(BuildRequest(AiModel.Claude, AiModel.Gpt));

        // Assert
        Assert.Equal(2, result.Count);
    }

    [Theory]
    [InlineData(AiModel.Gemini)]
    [InlineData(AiModel.Gpt)]
    public void Build_UnsupportedModel_ThrowsBadRequestException(AiModel unsupportedModel)
    {
        // Arrange
        var factory = BuildFactory(new FakeAiAgent(AiModel.Claude));

        // Act & Assert
        _ = Assert.Throws<BadRequestException>(() => factory.Build(BuildRequest(unsupportedModel)));
    }

    [Fact]
    public void Build_EmptyModels_ReturnsEmptyCollection()
    {
        // Arrange
        var factory = BuildFactory(new FakeAiAgent(AiModel.Claude));
        var request = new PromptRequest { Prompt = "What is the weather like today in London?", Models = new HashSet<AiModel>() };

        // Act
        var result = factory.Build(request);

        // Assert
        Assert.Empty(result);
    }

    private static Sut BuildFactory(params FakeAiAgent[] agents)
    {
        var services = new ServiceCollection();
        foreach (var agent in agents)
        {
            _ = services.AddKeyedSingleton<IAiAgent>(agent.Model, agent);
        }

        return new Sut(services.BuildServiceProvider());
    }

    private static PromptRequest BuildRequest(params AiModel[] models) =>
        new() { Prompt = "What is the weather like today in London?", Models = new HashSet<AiModel>(models) };
}
