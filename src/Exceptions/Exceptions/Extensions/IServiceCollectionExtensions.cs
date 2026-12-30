using Exceptions.Handlers;
using Microsoft.Extensions.DependencyInjection;

namespace Exceptions.Extensions;

/// <summary>
/// Provides services for HTTP exception handling.
/// </summary>
public static class IServiceCollectionExtensions
{
    /// <summary>
    /// Registers exception handlers and Problem Details for the exception-handling middleware.
    /// The application must also call UseExceptionHandler in its HTTP pipeline.
    /// </summary>
    /// <param name="services">The service collection to add the handlers to.</param>
    /// <returns>The same service collection so that calls can be chained.</returns>
    public static IServiceCollection AddExceptionHandling(this IServiceCollection services)
    {
        _ = services.AddExceptionHandler<BadRequestExceptionHandler>();
        _ = services.AddProblemDetails();

        return services;
    }
}
