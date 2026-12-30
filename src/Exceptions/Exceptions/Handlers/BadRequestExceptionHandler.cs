using Exceptions.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Exceptions.Handlers;

/// <summary>
/// Handles BadRequestException by writing a 400 Bad Request Problem Details response.
/// </summary>
public sealed class BadRequestExceptionHandler : IExceptionHandler
{
    /// <summary>
    /// Writes a 400 Bad Request Problem Details response if the exception is a BadRequestException.
    /// </summary>
    /// <param name="httpContext">The HTTP context for the failed request.</param>
    /// <param name="exception">The exception that was thrown.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// True if the exception was handled; otherwise, false.
    /// </returns>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is not BadRequestException)
        {
            return false;
        }

        await Results.Problem(
            statusCode: StatusCodes.Status400BadRequest,
            title: "Bad Request",
            detail: exception.Message
        ).ExecuteAsync(httpContext);

        return true;
    }
}
