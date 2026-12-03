using System.Diagnostics;
using System.Text.Json;
using Exceptions.Exceptions;
using Exceptions.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Handler = Exceptions.Handlers.BadRequestExceptionHandler;

namespace Exceptions.UnitTests.Handlers.BadRequestExceptionHandler;

public class TryHandleAsyncTests
{
    [Fact]
    public async Task TryHandleAsync_BadRequestException_ReturnsBadRequestProblemDetails()
    {
        // Arrange
        const string message = "A required value was missing.";
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddMetrics();
        services.AddSingleton(new DiagnosticListener("Test"));
        services.AddExceptionHandling();

        using var provider = services.BuildServiceProvider();
        var app = new ApplicationBuilder(provider);
        app.UseExceptionHandler();
        app.Run(_ => throw new BadRequestException(message));

        using var responseBody = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = provider };
        context.Response.Body = responseBody;

        // Act
        await app.Build()(context);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
        Assert.StartsWith("application/problem+json", context.Response.ContentType);

        responseBody.Position = 0;
        using var body = await JsonDocument.ParseAsync(responseBody);
        Assert.Equal(StatusCodes.Status400BadRequest, body.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("Bad Request", body.RootElement.GetProperty("title").GetString());
        Assert.Equal(message, body.RootElement.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task TryHandleAsync_OtherException_DoesNotHandleIt()
    {
        // Arrange
        var handler = new Handler();
        var context = new DefaultHttpContext();

        // Act
        var handled = await handler.TryHandleAsync(
            context,
            new InvalidOperationException("Unexpected error"),
            CancellationToken.None);

        // Assert
        Assert.False(handled);
        Assert.False(context.Response.HasStarted);
    }
}
