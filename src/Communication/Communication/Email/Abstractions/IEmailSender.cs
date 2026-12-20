using Communication.Email.Models;

namespace Communication.Email.Abstractions;

/// <summary>
/// Sends email messages.
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Sends the email as a single message to all recipients and completes once Azure Communication Services has finished sending it.
    /// </summary>
    /// <param name="request">The email to send.</param>
    /// <param name="cancellationToken">A token to cancel the send operation.</param>
    /// <returns>A task that completes when the email has been sent.</returns>
    Task SendAsync(EmailRequest request, CancellationToken cancellationToken = default);
}
