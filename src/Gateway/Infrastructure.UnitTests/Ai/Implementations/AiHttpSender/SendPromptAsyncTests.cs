using Contracts.Ai;
using Contracts.Ai.Enums;
using Infrastructure.Ai.Options;
using Messaging.Http.Abstractions;
using Microsoft.Extensions.Options;
using Sut = Infrastructure.Ai.Implementations.AiHttpSender;

namespace Infrastructure.UnitTests.Ai.Implementations.AiHttpSender;

public class SendPromptAsyncTests
{
    private const string BaseUrl = "https://ai.example.com/";
    private const string PromptEndpoint = "v1/prompt";

    [Fact]
    public async Task SendPromptAsync_ValidRequest_UsesPostMethod()
    {
        // Arrange
        var fake = new FakeHttpMessageSender();
        var sender = BuildSender(fake);

        // Act
        _ = await sender.SendPromptAsync(BuildRequest());

        // Assert
        Assert.Equal(HttpMethod.Post, fake.Method);
    }

    [Fact]
    public async Task SendPromptAsync_ValidRequest_UsesBaseUrlAsBaseAddress()
    {
        // Arrange
        var fake = new FakeHttpMessageSender();
        var sender = BuildSender(fake);

        // Act
        _ = await sender.SendPromptAsync(BuildRequest());

        // Assert
        Assert.Equal(new Uri(BaseUrl), fake.BaseAddress);
    }

    [Fact]
    public async Task SendPromptAsync_ValidRequest_UsesPromptEndpointAsRoute()
    {
        // Arrange
        var fake = new FakeHttpMessageSender();
        var sender = BuildSender(fake);

        // Act
        _ = await sender.SendPromptAsync(BuildRequest());

        // Assert
        Assert.Equal(PromptEndpoint, fake.Route);
    }

    [Fact]
    public async Task SendPromptAsync_ValidRequest_SendsSameRequestMessage()
    {
        // Arrange
        var fake = new FakeHttpMessageSender();
        var sender = BuildSender(fake);
        var request = BuildRequest();

        // Act
        _ = await sender.SendPromptAsync(request);

        // Assert
        Assert.Same(request, fake.Message);
    }

    [Fact]
    public async Task SendPromptAsync_ValidRequest_ForwardsCancellationToken()
    {
        // Arrange
        var fake = new FakeHttpMessageSender();
        var sender = BuildSender(fake);
        using var cts = new CancellationTokenSource();

        // Act
        _ = await sender.SendPromptAsync(BuildRequest(), cts.Token);

        // Assert
        Assert.Equal(cts.Token, fake.CancellationToken);
    }

    [Fact]
    public async Task SendPromptAsync_ValidRequest_ReturnsSenderResponse()
    {
        // Arrange
        var expected = new PromptResponse(new List<AgentResponse>());
        var fake = new FakeHttpMessageSender { Response = expected };
        var sender = BuildSender(fake);

        // Act
        var result = await sender.SendPromptAsync(BuildRequest());

        // Assert
        Assert.Same(expected, result);
    }

    private static Sut BuildSender(FakeHttpMessageSender fake) =>
        new(fake, Options.Create(new AiHttpOptions { BaseUrl = BaseUrl, PromptEndpoint = PromptEndpoint }));

    private static PromptRequest BuildRequest() =>
        new() { Prompt = "Hello", Models = new HashSet<AiModel>() };

    private sealed class FakeHttpMessageSender : IHttpMessageSender
    {
        public HttpMethod? Method { get; private set; }
        public Uri? BaseAddress { get; private set; }
        public string? Route { get; private set; }
        public object? Message { get; private set; }
        public CancellationToken CancellationToken { get; private set; }
        public PromptResponse? Response { get; init; }

        public Task<TResponse> SendAsync<TRequest, TResponse>(HttpMethod method, Uri baseAddress, string route, TRequest message, CancellationToken cancellationToken = default)
        {
            Method = method;
            BaseAddress = baseAddress;
            Route = route;
            Message = message;
            CancellationToken = cancellationToken;

            return Task.FromResult((TResponse)(object)Response!);
        }

        public Task SendAsync<TRequest>(HttpMethod method, Uri baseAddress, string route, TRequest message, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task SendAsync(HttpMethod method, Uri baseAddress, string route, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<TResponse> SendAsync<TResponse>(HttpMethod method, Uri baseAddress, string route, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
