using System.Text.Json;
using Exceptions.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Handler = Exceptions.Handlers.BadRequestExceptionHandler;

namespace Exceptions.UnitTests.Handlers.BadRequestExceptionHandlerTests;

public class TryHandleAsyncTests
{
    [Fact]
    public async Task TryHandleAsync_BadRequestException_ReturnsTrue()
    {
        // Arrange
        using var body = new MemoryStream();
        var context = CreateHttpContext(body);
        var handler = new Handler();

        // Act
        var handled = await handler.TryHandleAsync(context, new BadRequestException("Invalid."), CancellationToken.None);

        // Assert
        Assert.True(handled);
    }

    [Fact]
    public async Task TryHandleAsync_BadRequestException_SetsStatusCodeTo400()
    {
        // Arrange
        using var body = new MemoryStream();
        var context = CreateHttpContext(body);
        var handler = new Handler();

        // Act
        _ = await handler.TryHandleAsync(context, new BadRequestException("Invalid."), CancellationToken.None);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_BadRequestException_SetsProblemJsonContentType()
    {
        // Arrange
        using var body = new MemoryStream();
        var context = CreateHttpContext(body);
        var handler = new Handler();

        // Act
        _ = await handler.TryHandleAsync(context, new BadRequestException("Invalid."), CancellationToken.None);

        // Assert
        Assert.StartsWith("application/problem+json", context.Response.ContentType, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TryHandleAsync_BadRequestException_WritesBadRequestTitle()
    {
        // Arrange
        using var body = new MemoryStream();
        var context = CreateHttpContext(body);
        var handler = new Handler();

        // Act
        _ = await handler.TryHandleAsync(context, new BadRequestException("Invalid."), CancellationToken.None);

        // Assert
        using var problem = await ReadProblemDetailsAsync(body);
        Assert.Equal("Bad Request", problem.RootElement.GetProperty("title").GetString());
    }

    [Fact]
    public async Task TryHandleAsync_BadRequestException_WritesExceptionMessageAsDetail()
    {
        // Arrange
        const string message = "A required value was missing.";
        using var body = new MemoryStream();
        var context = CreateHttpContext(body);
        var handler = new Handler();

        // Act
        _ = await handler.TryHandleAsync(context, new BadRequestException(message), CancellationToken.None);

        // Assert
        using var problem = await ReadProblemDetailsAsync(body);
        Assert.Equal(message, problem.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task TryHandleAsync_OtherException_ReturnsFalse()
    {
        // Arrange
        using var body = new MemoryStream();
        var context = CreateHttpContext(body);
        var handler = new Handler();

        // Act
        var handled = await handler.TryHandleAsync(
            context,
            new InvalidOperationException("Unexpected error"),
            CancellationToken.None);

        // Assert
        Assert.False(handled);
    }

    [Fact]
    public async Task TryHandleAsync_OtherException_DoesNotWriteResponse()
    {
        // Arrange
        using var body = new MemoryStream();
        var context = CreateHttpContext(body);
        var handler = new Handler();

        // Act
        _ = await handler.TryHandleAsync(
            context,
            new InvalidOperationException("Unexpected error"),
            CancellationToken.None);

        // Assert
        Assert.False(context.Response.HasStarted);
        Assert.Equal(0, body.Length);
    }

    private static DefaultHttpContext CreateHttpContext(MemoryStream body)
    {
        var services = new ServiceCollection();
        _ = services.AddLogging();
        _ = services.AddProblemDetails();

        var context = new DefaultHttpContext { RequestServices = services.BuildServiceProvider() };
        context.Response.Body = body;

        return context;
    }

    private static async Task<JsonDocument> ReadProblemDetailsAsync(MemoryStream body)
    {
        body.Position = 0;
        return await JsonDocument.ParseAsync(body);
    }
}
