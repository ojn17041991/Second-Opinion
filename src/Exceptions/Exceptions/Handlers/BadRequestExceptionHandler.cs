using Exceptions.Abstractions;
using Exceptions.Exceptions;
using Microsoft.AspNetCore.Http;

namespace Exceptions.Handlers;

public sealed class BadRequestExceptionHandler : BaseExceptionHandler
{
    protected override string Title => "Bad Request";
    protected override Type ExceptionType => typeof(BadRequestException);
    protected override int ResponseCode => StatusCodes.Status400BadRequest;
}
