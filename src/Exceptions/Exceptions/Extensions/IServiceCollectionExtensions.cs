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
    public static IServiceCollection AddExceptionHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<BadRequestExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
