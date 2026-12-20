namespace Communication.Email.Models;

/// <summary>
/// Represents a plain text email to send to one or more recipients in a single message.
/// </summary>
/// <param name="To">The recipient email addresses. At least one is required.</param>
/// <param name="Subject">The subject line of the email.</param>
/// <param name="PlainTextBody">The plain text body of the email.</param>
public sealed record EmailRequest(IReadOnlyCollection<string> To, string Subject, string PlainTextBody);
