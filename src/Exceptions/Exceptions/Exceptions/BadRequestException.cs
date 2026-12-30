namespace Exceptions.Exceptions;

/// <summary>
/// Indicates a bad request. Its message is included in the HTTP response and must be safe for clients.
/// </summary>
public sealed class BadRequestException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BadRequestException"/> class.
    /// </summary>
    public BadRequestException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BadRequestException"/> class.
    /// </summary>
    /// <param name="message">A client-safe message describing the bad request.</param>
    public BadRequestException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BadRequestException"/> class.
    /// </summary>
    /// <param name="message">A client-safe message describing the bad request.</param>
    /// <param name="innerException">The exception that caused the bad request.</param>
    public BadRequestException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
