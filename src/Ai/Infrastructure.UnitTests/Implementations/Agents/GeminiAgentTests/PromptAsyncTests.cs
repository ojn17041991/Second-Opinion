using Infrastructure.Implementations.Agents;
using Infrastructure.Options;
using Infrastructure.UnitTests.Fakes;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using MsOptions = Microsoft.Extensions.Options.Options;
using Sut = Infrastructure.Implementations.Agents.GeminiAgent;
using GeminiParser = Infrastructure.Implementations.Agents.GeminiAiResponseParser;

namespace Infrastructure.UnitTests.Implementations.Agents.GeminiAgentTests;

public class PromptAsyncTests
{
    private const string ValidResponse = """{"candidates":[{"content":{"parts":[{"text":"Hi there"}]}}]}""";
    private const string Prompt = "What is the capital of France?";

    [Fact]
    public async Task PromptAsync_ValidResponse_ReturnsParsedText()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler, "gemini-test");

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
        var agent = BuildAgent(handler, "gemini-test");

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal(HttpMethod.Post, handler.Request!.Method);
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_RequestsGenerateContentRoute()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler, "gemini-test");

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal(new Uri(FakeHttpClientFactory.BaseUrl + "v1beta/models/gemini-test:generateContent"), handler.Request!.RequestUri);
    }

    [Fact]
    public async Task PromptAsync_ModelContainsSlash_EscapesModelInRoute()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler, "models/gemini-test");

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal(new Uri(FakeHttpClientFactory.BaseUrl + "v1beta/models/models%2Fgemini-test:generateContent"), handler.Request!.RequestUri);
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_SendsApiKeyHeader()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler, "gemini-test");

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        Assert.Equal("gemini-key", handler.Request!.Headers.GetValues("x-goog-api-key").Single());
    }

    [Fact]
    public async Task PromptAsync_ValidPrompt_BodyContainsPromptAsTextPart()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, ValidResponse);
        var agent = BuildAgent(handler, "gemini-test");

        // Act
        _ = await agent.PromptAsync(Prompt);

        // Assert
        var text = ParseBody(handler).GetProperty("contents")[0].GetProperty("parts")[0].GetProperty("text").GetString();
        Assert.Equal(Prompt, text);
    }

    [Fact]
    public async Task PromptAsync_ErrorStatusCode_ThrowsHttpRequestException()
    {
        // Arrange
        using var handler = new FakeHttpMessageHandler(HttpStatusCode.BadRequest, "{}");
        var agent = BuildAgent(handler, "gemini-test");

        // Act & Assert
        _ = await Assert.ThrowsAsync<HttpRequestException>(() => agent.PromptAsync(Prompt));
    }

    private static Sut BuildAgent(FakeHttpMessageHandler handler, string model) =>
        new(
            new FakeHttpClientFactory(handler),
            MsOptions.Create(new GeminiOptions { BaseUrl = FakeHttpClientFactory.BaseUrl, Model = model, ApiKey = "gemini-key" }),
            MsOptions.Create(new AiAgentOptions { TimeoutSeconds = 30 }),
            new GeminiParser());

    private static JsonElement ParseBody(FakeHttpMessageHandler handler) =>
        JsonDocument.Parse(handler.RequestBody!).RootElement;
}
