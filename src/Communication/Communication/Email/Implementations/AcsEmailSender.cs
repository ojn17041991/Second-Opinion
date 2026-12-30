using Azure;
using Azure.Communication.Email;
using Communication.Email.Abstractions;
using Communication.Email.Models;
using Communication.Email.Options;
using Microsoft.Extensions.Options;

namespace Communication.Email.Implementations;

/// <summary>
/// Sends email through the Azure Communication Services Email client.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="AcsEmailSender"/> class.
/// </remarks>
/// <param name="client">The Azure Communication Services Email client.</param>
/// <param name="options">The email options containing the sender address.</param>
public sealed class AcsEmailSender(EmailClient client, IOptions<EmailOptions> options) : IEmailSender
{
    private readonly EmailClient _client = client;
    private readonly EmailOptions _options = options.Value;

    /// <inheritdoc />
    public async Task SendAsync(EmailRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.To.Count == 0)
        {
            throw new ArgumentException("At least one recipient is required.", nameof(request));
        }

        var recipients = new EmailRecipients(request.To.Select(address => new EmailAddress(address)));
        var content = new EmailContent(request.Subject) { PlainText = request.PlainTextBody };
        var message = new EmailMessage(_options.SenderAddress, recipients, content);

        _ = await _client.SendAsync(WaitUntil.Completed, message, cancellationToken);
    }
}
