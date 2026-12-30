using Infrastructure.Options;
using Infrastructure.UnitTests.Fakes;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Net;
using System.Text.Json;
using MsOptions = Microsoft.Extensions.Options.Options;
using Sut = Infrastructure.Implementations.Agents.GptAgent;

namespace Infrastructure.UnitTests.Implementations.Agents.GptAgentTests;

public class PromptAsyncTests
{
    private const string ValidResponse = """{"id":"1","object":"chat.completion","created":0,"model":"gpt-test","choices":[{"index":0,"message":{"role":"assistant","content":"Hi there"},"finish_reason":"stop"}]}""";
    private const string EmptyResponse = """{"id":"1","object":"chat.completion","created":0,"model":"gpt-test","choices":[{"index":0,"message":{"role":"assistant","content":""},"finish_reason":"stop"}]}""";
    private const string Prompt = "What is the capital of France?";

    [Fact]
    public async Task PromptAsync_ValidResponse_ReturnsCompletionText()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        using var httpClient = new HttpClient(handler, disposeHandler: false);
        var agent = BuildAgent(httpClient);

        // Act
        var result = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal("Hi there", result);
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_SendsPromptAsUserMessage()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        using var httpClient = new HttpClient(handler, disposeHandler: false);
        var agent = BuildAgent(httpClient);

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        var message = JsonDocument.Parse(handler.RequestBody!).RootElement.GetProperty("messages")[0];
        Assert.Equal("user", message.GetProperty("role").GetString());
        Assert.Equal(Prompt, message.GetProperty("content").GetString());
    }

    [Fact]
    public async Task PromptAsync_EmptyCompletion_ThrowsInvalidOperationException()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, EmptyResponse);
        using var httpClient = new HttpClient(handler, disposeHandler: false);
        var agent = BuildAgent(httpClient);

        // Act & Assert
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => agent.PromptAsync(Prompt));
    }

    private static Sut BuildAgent(HttpClient httpClient)
    {
        var client = new ChatClient(
            "gpt-test",
            new ApiKeyCredential("gpt-key"),
            new OpenAIClientOptions
            {
                Endpoint = new Uri(FakeHttpClientFactory.BaseUrl),
                Transport = new HttpClientPipelineTransport(httpClient)
            });

        return new Sut(client, MsOptions.Create(new AiAgentOptions { TimeoutSeconds = 30 }));
    }
}
