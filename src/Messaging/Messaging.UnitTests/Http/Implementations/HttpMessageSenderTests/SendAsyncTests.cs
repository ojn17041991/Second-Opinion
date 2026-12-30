using System.Net;
using System.Text;
using Moq;
using Sender = Messaging.Http.Implementations.HttpMessageSender;

namespace Messaging.UnitTests.Http.Implementations.HttpMessageSenderTests;

public class SendAsyncTests
{
    private static readonly Uri BaseAddress = new("https://host/api/");

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    [InlineData("DELETE")]
    public async Task SendAsync_WithMethod_SendsRequestWithThatMethodToCombinedUri(string verb)
    {
        // Arrange
        var method = new HttpMethod(verb);
        using var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        await sender.SendAsync(method, BaseAddress, "orders", new { Id = 1 });

        // Assert
        Assert.Equal(method, handler.Request!.Method);
        Assert.Equal("https://host/api/orders", handler.Request.RequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task SendAsync_WithMessage_SerialisesBodyAsJson()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        await sender.SendAsync(HttpMethod.Post, BaseAddress, "orders", new { Id = 1, Name = "Test" });

        // Assert
        Assert.Equal("{\"id\":1,\"name\":\"Test\"}", handler.RequestBody);
    }

    [Fact]
    public async Task SendAsync_WithBaseAddressWithoutTrailingSlash_ThrowsArgumentException()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var exception = await Record.ExceptionAsync(() =>
            sender.SendAsync(HttpMethod.Post, new Uri("https://host/api"), "orders", new { Id = 1 }));

        // Assert
        _ = Assert.IsType<ArgumentException>(exception);
    }

    [Fact]
    public async Task SendAsync_WithRouteStartingWithSlash_ThrowsArgumentException()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var exception = await Record.ExceptionAsync(() =>
            sender.SendAsync(HttpMethod.Post, BaseAddress, "/orders", new { Id = 1 }));

        // Assert
        _ = Assert.IsType<ArgumentException>(exception);
    }

    [Fact]
    public async Task SendAsync_WithoutMessage_SendsRequestWithNoBody()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.NoContent);
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        await sender.SendAsync(HttpMethod.Get, BaseAddress, "orders/42");

        // Assert
        Assert.Equal(HttpMethod.Get, handler.Request!.Method);
        Assert.Equal("https://host/api/orders/42", handler.Request.RequestUri!.AbsoluteUri);
        Assert.Null(handler.RequestBody);
    }

    [Fact]
    public async Task SendAsync_WithoutMessageExpectingResponse_ReturnsDeserialisedResponse()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"Id\":42}", Encoding.UTF8, "application/json")
        };
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var result = await sender.SendAsync<Reply>(HttpMethod.Get, BaseAddress, "orders/42");

        // Assert
        Assert.Equal(42, result.Id);
    }

    [Fact]
    public async Task SendAsync_WithNonSuccessStatus_ThrowsHttpRequestExceptionWithStatusCode()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent("{\"title\":\"Invalid\"}", Encoding.UTF8, "application/problem+json")
        };
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() =>
            sender.SendAsync(HttpMethod.Post, BaseAddress, "orders", new { Id = 1 }));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
    }

    [Fact]
    public async Task SendAsync_WithLongErrorBody_IncludesFullBodyInMessage()
    {
        // Arrange
        var longBody = new string('x', 2000);
        using var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent(longBody, Encoding.UTF8, "text/plain")
        };
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() =>
            sender.SendAsync(HttpMethod.Put, BaseAddress, "orders", new { Id = 1 }));

        // Assert
        Assert.Contains(longBody, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SendAsync_WithMessageExpectingResponse_ReturnsDeserialisedResponse()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"Id\":7}", Encoding.UTF8, "application/json")
        };
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var result = await sender.SendAsync<object, Reply>(HttpMethod.Post, BaseAddress, "orders", new { Id = 1 });

        // Assert
        Assert.Equal(7, result.Id);
    }

    [Fact]
    public async Task SendAsync_WithNonJsonResponse_ThrowsHttpRequestException()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("plain text", Encoding.UTF8, "text/plain")
        };
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var exception = await Record.ExceptionAsync(() =>
            sender.SendAsync<object, Reply>(HttpMethod.Get, BaseAddress, "orders", new { Id = 1 }));

        // Assert
        _ = Assert.IsType<HttpRequestException>(exception);
    }

    [Fact]
    public async Task SendAsync_WithoutContentType_ThrowsHttpRequestException()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(Encoding.UTF8.GetBytes("{\"Id\":1}"))
        };
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var exception = await Record.ExceptionAsync(() =>
            sender.SendAsync<Reply>(HttpMethod.Get, BaseAddress, "orders"));

        // Assert
        _ = Assert.IsType<HttpRequestException>(exception);
    }

    [Fact]
    public async Task SendAsync_WithNullJsonBody_ThrowsHttpRequestExceptionWithEmptyBodyMessage()
    {
        // Arrange
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null", Encoding.UTF8, "application/json")
        };
        using var handler = new StubHandler(response);
        var sender = CreateSender(handler);

        // Act
        var exception = await Assert.ThrowsAsync<HttpRequestException>(() =>
            sender.SendAsync<Reply>(HttpMethod.Get, BaseAddress, "orders"));

        // Assert
        Assert.Equal("Response body was empty.", exception.Message);
    }

    private static Sender CreateSender(StubHandler handler)
    {
        var factory = new Mock<IHttpClientFactory>();
        _ = factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(() => new HttpClient(handler));
        return new Sender(factory.Object);
    }

    private sealed record Reply(int Id);

    private sealed class StubHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        public HttpRequestMessage? Request { get; private set; }

        public string? RequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request;
            RequestBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return response;
        }
    }
}
