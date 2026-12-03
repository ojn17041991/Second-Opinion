using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Exceptions.Abstractions;

public abstract class BaseExceptionHandler : IExceptionHandler
{
    protected abstract string Title { get; }
    protected abstract Type ExceptionType { get; }
    protected abstract int ResponseCode { get; }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (!ExceptionType.IsInstanceOfType(exception))
        {
            return false;
        }

        await Results.Problem(
            statusCode: ResponseCode,
            title: Title
        ).ExecuteAsync(httpContext);

        return true;
    }
}
