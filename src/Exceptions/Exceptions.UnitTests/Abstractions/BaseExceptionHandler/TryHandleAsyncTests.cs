using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using BaseHandler = Exceptions.Abstractions.BaseExceptionHandler;

namespace Exceptions.UnitTests.Abstractions.BaseExceptionHandler;

public class TryHandleAsyncTests
{
    [Fact]
    public async Task TryHandleAsync_DerivedException_UsesHandlerProperties()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging();
        using var provider = services.BuildServiceProvider();
        using var responseBody = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = provider };
        context.Response.Body = responseBody;
        var handler = new ArgumentExceptionHandler();

        // Act
        var handled = await handler.TryHandleAsync(
            context,
            new ArgumentOutOfRangeException("value"),
            CancellationToken.None);

        // Assert
        Assert.True(handled);
        Assert.Equal(StatusCodes.Status422UnprocessableEntity, context.Response.StatusCode);
        responseBody.Position = 0;
        using var body = await JsonDocument.ParseAsync(responseBody);
        Assert.Equal(StatusCodes.Status422UnprocessableEntity, body.RootElement.GetProperty("status").GetInt32());
        Assert.Equal("Invalid argument", body.RootElement.GetProperty("title").GetString());
    }

    private sealed class ArgumentExceptionHandler : BaseHandler
    {
        protected override string Title => "Invalid argument";
        protected override Type ExceptionType => typeof(ArgumentException);
        protected override int ResponseCode => StatusCodes.Status422UnprocessableEntity;
    }
}
