using System.Diagnostics;
using Exceptions.Exceptions;
using Exceptions.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Handler = Exceptions.Handlers.BadRequestExceptionHandler;

namespace Exceptions.UnitTests.Extensions.IServiceCollectionExtensionsTests;

public class AddExceptionHandlingTests
{
    [Fact]
    public void AddExceptionHandling_ValidServices_ReturnsSameServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddExceptionHandling();

        // Assert
        Assert.Same(services, result);
    }

    [Fact]
    public void AddExceptionHandling_ValidServices_RegistersBadRequestExceptionHandler()
    {
        // Arrange
        var services = new ServiceCollection();
        _ = services.AddExceptionHandling();
        using var provider = services.BuildServiceProvider();

        // Act
        var handlers = provider.GetServices<IExceptionHandler>();

        // Assert
        Assert.Contains(handlers, handler => handler is Handler);
    }

    [Fact]
    public void AddExceptionHandling_ValidServices_RegistersProblemDetailsService()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        _ = services.AddExceptionHandling();

        // Assert
        Assert.Contains(services, descriptor => descriptor.ServiceType == typeof(IProblemDetailsService));
    }

    [Fact]
    public async Task AddExceptionHandling_BadRequestExceptionThrown_SetsStatusCodeTo400()
    {
        // Arrange
        var services = new ServiceCollection();
        _ = services.AddLogging();
        _ = services.AddMetrics();
        using var listener = new DiagnosticListener("Test");
        _ = services.AddSingleton(listener);
        _ = services.AddExceptionHandling();

        using var provider = services.BuildServiceProvider();
        var app = new ApplicationBuilder(provider);
        _ = app.UseExceptionHandler();
        app.Run(_ => throw new BadRequestException("A required value was missing."));

        using var responseBody = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = provider };
        context.Response.Body = responseBody;

        // Act
        await app.Build()(context);

        // Assert
        Assert.Equal(StatusCodes.Status400BadRequest, context.Response.StatusCode);
    }
}
