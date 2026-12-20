namespace Communication.Email.Options;

/// <summary>
/// Represents configuration settings for sending email through Azure Communication Services.
/// </summary>
public sealed class EmailOptions
{
    /// <summary>
    /// Configuration section key for email settings.
    /// </summary>
    public const string SectionName = "Communication:Email";

    /// <summary>
    /// Gets or sets the Azure Communication Services endpoint, for example https://name.communication.azure.com.
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the sender address on a verified domain, for example DoNotReply@guid.azurecomm.net.
    /// </summary>
    public string SenderAddress { get; set; } = string.Empty;
}
