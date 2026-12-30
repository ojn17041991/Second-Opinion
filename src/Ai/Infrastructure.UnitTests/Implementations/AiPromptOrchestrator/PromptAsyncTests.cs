using Contracts.Ai;
using Contracts.Ai.Enums;
using Infrastructure.Abstractions;
using Infrastructure.UnitTests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Sut = Infrastructure.Implementations.AiPromptOrchestrator;

namespace Infrastructure.UnitTests.Implementations.AiPromptOrchestrator;

public class PromptAsyncTests
{
    private const string Prompt = "What is the weather like today in London?";

    [Fact]
    public async Task PromptAsync_ValidRequest_ReturnsOneResponsePerAgent()
    {
        // Arrange
        var factory = new FakeAiAgentFactory(
            new FakeAiAgent(AiModel.Claude, "claude reply"),
            new FakeAiAgent(AiModel.Gpt, "gpt reply"));
        var orchestrator = BuildOrchestrator(factory);

        // Act
        var result = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        Assert.Equal(2, result.Responses.Count);
    }

    [Fact]
    public async Task PromptAsync_SuccessfulAgent_ReturnsSuccessWithAgentText()
    {
        // Arrange
        var factory = new FakeAiAgentFactory(new FakeAiAgent(AiModel.Claude, "claude reply"));
        var orchestrator = BuildOrchestrator(factory);

        // Act
        var result = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        var response = result.Responses.Single();
        Assert.True(response.Success);
        Assert.Equal("claude reply", response.Response);
    }

    [Fact]
    public async Task PromptAsync_SuccessfulAgent_ReturnsAgentModel()
    {
        // Arrange
        var factory = new FakeAiAgentFactory(new FakeAiAgent(AiModel.Gemini, "gemini reply"));
        var orchestrator = BuildOrchestrator(factory);

        // Act
        var result = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        Assert.Equal(AiModel.Gemini, result.Responses.Single().Model);
    }

    [Fact]
    public async Task PromptAsync_FailingAgent_ReturnsUnsuccessfulResponse()
    {
        // Arrange
        var factory = new FakeAiAgentFactory(new FakeAiAgent(AiModel.Claude, exception: new HttpRequestException()));
        var orchestrator = BuildOrchestrator(factory);

        // Act
        var result = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        Assert.False(result.Responses.Single().Success);
    }

    [Fact]
    public async Task PromptAsync_FailingAgent_ReturnsFailureMessageWithModelName()
    {
        // Arrange
        var factory = new FakeAiAgentFactory(new FakeAiAgent(AiModel.Claude, exception: new HttpRequestException()));
        var orchestrator = BuildOrchestrator(factory);

        // Act
        var result = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        Assert.Equal("Failed to prompt Claude", result.Responses.Single().Response);
    }

    [Fact]
    public async Task PromptAsync_OneAgentFails_ReturnsSuccessForOtherAgents()
    {
        // Arrange
        var factory = new FakeAiAgentFactory(
            new FakeAiAgent(AiModel.Claude, exception: new HttpRequestException()),
            new FakeAiAgent(AiModel.Gpt, "gpt reply"));
        var orchestrator = BuildOrchestrator(factory);

        // Act
        var result = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        var gptResponse = result.Responses.Single(response => response.Model == AiModel.Gpt);
        Assert.True(gptResponse.Success);
    }

    [Fact]
    public async Task PromptAsync_ValidRequest_PassesPromptToAgents()
    {
        // Arrange
        var agent = new FakeAiAgent(AiModel.Claude, "claude reply");
        var orchestrator = BuildOrchestrator(new FakeAiAgentFactory(agent));

        // Act
        _ = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        Assert.Equal(Prompt, agent.LastPrompt);
    }

    [Fact]
    public async Task PromptAsync_ValidRequest_BuildsAgentsFromRequest()
    {
        // Arrange
        var factory = new FakeAiAgentFactory(new FakeAiAgent(AiModel.Claude, "claude reply"));
        var orchestrator = BuildOrchestrator(factory);
        var request = BuildRequest();

        // Act
        _ = await orchestrator.PromptAsync(request);

        // Assert
        Assert.Same(request, factory.Request);
    }

    [Fact]
    public async Task PromptAsync_ValidRequest_PublishesReportWithReturnedResponse()
    {
        // Arrange
        var publisher = new FakeAiPromptReportPublisher();
        var orchestrator = BuildOrchestrator(
            new FakeAiAgentFactory(new FakeAiAgent(AiModel.Claude, "claude reply")),
            publisher);

        // Act
        var result = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        Assert.Same(result, publisher.PublishedReport!.Response);
    }

    [Fact]
    public async Task PromptAsync_ValidRequest_PublishesReportWithPrompt()
    {
        // Arrange
        var publisher = new FakeAiPromptReportPublisher();
        var orchestrator = BuildOrchestrator(
            new FakeAiAgentFactory(new FakeAiAgent(AiModel.Claude, "claude reply")),
            publisher);

        // Act
        _ = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        Assert.Equal(Prompt, publisher.PublishedReport!.Prompt);
    }

    [Fact]
    public async Task PromptAsync_RequestWithEmail_PublishesReportWithEmail()
    {
        // Arrange
        var publisher = new FakeAiPromptReportPublisher();
        var orchestrator = BuildOrchestrator(
            new FakeAiAgentFactory(new FakeAiAgent(AiModel.Claude, "claude reply")),
            publisher);
        var request = new PromptRequest
        {
            Prompt = Prompt,
            Models = new HashSet<AiModel> { AiModel.Claude },
            Email = "user@example.com"
        };

        // Act
        _ = await orchestrator.PromptAsync(request);

        // Assert
        Assert.Equal("user@example.com", publisher.PublishedReport!.Email);
    }

    [Fact]
    public async Task PromptAsync_MultipleAgents_PublishesSingleReportWithAllAgentResponses()
    {
        // Arrange
        var publisher = new FakeAiPromptReportPublisher();
        var orchestrator = BuildOrchestrator(
            new FakeAiAgentFactory(
                new FakeAiAgent(AiModel.Claude, "claude reply"),
                new FakeAiAgent(AiModel.Gpt, "gpt reply")),
            publisher);

        // Act
        _ = await orchestrator.PromptAsync(BuildRequest());

        // Assert
        Assert.Equal(2, publisher.PublishedReport!.Response.Responses.Count);
    }

    private static Sut BuildOrchestrator(
        IAiAgentFactory factory,
        IAiPromptReportPublisher? publisher = null) =>
        new(factory, publisher ?? new FakeAiPromptReportPublisher(), NullLogger<Sut>.Instance);

    private static PromptRequest BuildRequest() =>
        new() { Prompt = Prompt, Models = new HashSet<AiModel> { AiModel.Claude } };

    private sealed class FakeAiAgentFactory(params IAiAgent[] agents) : IAiAgentFactory
    {
        public PromptRequest? Request { get; private set; }

        public IReadOnlyCollection<IAiAgent> Build(PromptRequest request)
        {
            Request = request;
            return agents;
        }
    }

    private sealed class FakeAiPromptReportPublisher : IAiPromptReportPublisher
    {
        public PromptReport? PublishedReport { get; private set; }

        public Task PublishAsync(PromptReport report)
        {
            PublishedReport = report;
            return Task.CompletedTask;
        }
    }
}
