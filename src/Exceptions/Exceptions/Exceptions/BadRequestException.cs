namespace Exceptions.Exceptions;

/// <summary>
/// Indicates a bad request. Its message is included in the HTTP response and must be safe for clients.
/// </summary>
public sealed class BadRequestException(string message) : Exception(message);
