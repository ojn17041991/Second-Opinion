using Infrastructure.Implementations.Agents;
using Infrastructure.Options;
using Infrastructure.UnitTests.Fakes;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using MsOptions = Microsoft.Extensions.Options.Options;
using Sut = Infrastructure.Implementations.Agents.ClaudeAgent;
using ClaudeParser = Infrastructure.Implementations.Agents.ClaudeAiResponseParser;

namespace Infrastructure.UnitTests.Implementations.Agents.ClaudeAgentTests;

public class PromptAsyncTests
{
    private const string ValidResponse = """{"content":[{"type":"text","text":"Hi there"}]}""";
    private const string Prompt = "What is the capital of France?";

    [Fact]
    public async Task PromptAsync_ValidResponse_ReturnsParsedText()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler);

        // Act
        var result = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal("Hi there", result);
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_UsesPostMethod()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler);

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal(HttpMethod.Post, handler.Request!.Method);
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_RequestsMessagesRoute()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler);

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal(new Uri(FakeHttpClientFactory.BaseUrl + "v1/messages"), handler.Request!.RequestUri);
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_SendsApiKeyHeader()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler);

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal("claude-key", handler.Request!.Headers.GetValues("x-api-key").Single());
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_SendsApiVersionHeader()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler);

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal("2023-06-01", handler.Request!.Headers.GetValues("anthropic-version").Single());
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_BodyContainsPromptAsUserMessage()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler);

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        var message = ParseBody(handler).GetProperty("messages")[0];
        Assert.Equal(Prompt, message.GetProperty("content").GetString());
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_BodyContainsModel()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler);

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal("claude-test", ParseBody(handler).GetProperty("model").GetString());
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_BodyContainsMaxTokens()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler);

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal(1024, ParseBody(handler).GetProperty("max_tokens").GetInt32());
    }

    [Fact]
    public async Task PromptAsync_ErrorStatusCode_ThrowsHttpRequestException()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.InternalServerError, "{}");
        var agent = BuildAgent(handler);

        // Act & Assert
        _ = await Assert.ThrowsAsync<HttpRequestException>(() => agent.PromptAsync(Prompt));
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_RequestsNamedHttpClient()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var factory = new FakeHttpClientFactory(handler);
        var agent = new Sut(factory, BuildClaudeOptions(), MsOptions.Create(new AiAgentOptions { TimeoutSeconds = 30 }), new ClaudeParser());

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal("ClaudeAgent", factory.RequestedName);
    }

    private static Sut BuildAgent(FakeHttpMessageHandler handler) =>
        new(new FakeHttpClientFactory(handler), BuildClaudeOptions(), MsOptions.Create(new AiAgentOptions { TimeoutSeconds = 30 }), new ClaudeParser());

    private static IOptions<ClaudeOptions> BuildClaudeOptions() =>
        MsOptions.Create(new ClaudeOptions
        {
            BaseUrl = FakeHttpClientFactory.BaseUrl,
            Model = "claude-test",
            ApiKey = "claude-key",
            MaxTokens = 1024
        });

    private static JsonElement ParseBody(FakeHttpMessageHandler handler) =>
        JsonDocument.Parse(handler.RequestBody!).RootElement;
}
