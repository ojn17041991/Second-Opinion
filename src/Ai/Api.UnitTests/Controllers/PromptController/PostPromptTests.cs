using Contracts.Ai;
using Contracts.Ai.Enums;
using Infrastructure.Abstractions;
using Sut = Api.Controllers.PromptController;

namespace Api.UnitTests.Controllers.PromptController;

public class PostPromptTests
{
    [Fact]
    public async Task PostPrompt_ValidRequest_ReturnsOkResult()
    {
        // Arrange
        var controller = new Sut(new FakeAiPromptOrchestrator(new PromptResponse([])));

        // Act
        var result = await controller.PostPrompt(BuildRequest());

        // Assert
        _ = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(result);
    }

    [Fact]
    public async Task PostPrompt_ValidRequest_ReturnsOrchestratorResponse()
    {
        // Arrange
        var expected = new PromptResponse([new AgentResponse(AiModel.Claude, true, "reply")]);
        var controller = new Sut(new FakeAiPromptOrchestrator(expected));

        // Act
        var result = await controller.PostPrompt(BuildRequest()) as Microsoft.AspNetCore.Mvc.OkObjectResult;

        // Assert
        Assert.Same(expected, result!.Value);
    }

    [Fact]
    public async Task PostPrompt_ValidRequest_ForwardsRequestToOrchestrator()
    {
        // Arrange
        var orchestrator = new FakeAiPromptOrchestrator(new PromptResponse([]));
        var controller = new Sut(orchestrator);
        var request = BuildRequest();

        // Act
        _ = await controller.PostPrompt(request);

        // Assert
        Assert.Same(request, orchestrator.Request);
    }

    private static PromptRequest BuildRequest() =>
        new() { Prompt = "What is the weather like today in London?", Models = new HashSet<AiModel> { AiModel.Claude } };

    private sealed class FakeAiPromptOrchestrator(PromptResponse response) : IAiPromptOrchestrator
    {
        public PromptRequest? Request { get; private set; }

        public Task<PromptResponse> PromptAsync(PromptRequest request)
        {
            Request = request;
            return Task.FromResult(response);
        }
    }
}
