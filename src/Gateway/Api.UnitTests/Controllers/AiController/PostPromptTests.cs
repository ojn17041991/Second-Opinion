using Contracts.Ai;
using Contracts.Ai.Enums;
using Infrastructure.Ai.Abstractions;
using Microsoft.AspNetCore.Mvc;
using Sut = Gateway.Controllers.AiController;

namespace Api.UnitTests.Controllers.AiController;

public class PostPromptTests
{
    [Fact]
    public async Task PostPrompt_ValidRequest_ReturnsOkResult()
    {
        // Arrange
        var controller = new Sut(new FakeAiHttpSender(new PromptResponse(new List<AgentResponse>())));

        // Act
        var result = await controller.PostPrompt(BuildRequest());

        // Assert
        _ = Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task PostPrompt_ValidRequest_ReturnsSenderResponseAsValue()
    {
        // Arrange
        var expected = new PromptResponse(new List<AgentResponse>());
        var controller = new Sut(new FakeAiHttpSender(expected));

        // Act
        var result = await controller.PostPrompt(BuildRequest());

        // Assert
        Assert.Same(expected, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task PostPrompt_ValidRequest_ForwardsSameRequestToSender()
    {
        // Arrange
        var fake = new FakeAiHttpSender(new PromptResponse(new List<AgentResponse>()));
        var controller = new Sut(fake);
        var request = BuildRequest();

        // Act
        _ = await controller.PostPrompt(request);

        // Assert
        Assert.Same(request, fake.ReceivedRequest);
    }

    [Fact]
    public async Task PostPrompt_SenderThrows_PropagatesException()
    {
        // Arrange
        var controller = new Sut(new FakeAiHttpSender(new InvalidOperationException("AI service unavailable")));

        // Act & Assert
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => controller.PostPrompt(BuildRequest()));
    }

    private static PromptRequest BuildRequest() =>
        new() { Prompt = "Hello", Models = new HashSet<AiModel>() };

    private sealed class FakeAiHttpSender : IAiHttpSender
    {
        private readonly PromptResponse? response;
        private readonly Exception? exception;

        public FakeAiHttpSender(PromptResponse response) => this.response = response;

        public FakeAiHttpSender(Exception exception) => this.exception = exception;

        public PromptRequest? ReceivedRequest { get; private set; }

        public Task<PromptResponse> SendPromptAsync(PromptRequest request, CancellationToken cancellationToken = default)
        {
            ReceivedRequest = request;

            if (exception is not null)
            {
                return Task.FromException<PromptResponse>(exception);
            }

            return Task.FromResult(response!);
        }
    }
}
