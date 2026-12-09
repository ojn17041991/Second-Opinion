namespace Messaging.ServiceBus.Options;

/// <summary>
/// Represents configuration settings for connecting to an Azure Service Bus namespace. Set FullyQualifiedNamespace to the Service Bus host name.
/// </summary>
public sealed class ServiceBusOptions
{
    /// <summary>
    /// Configuration section key for Service Bus messaging settings.
    /// </summary>
    public const string SectionName = "Messaging:ServiceBus";

    /// <summary>
    /// Gets or sets the fully qualified namespace. Use a dot-separated namespace path, for example Company.Product.Feature.
    /// </summary>
    public string FullyQualifiedNamespace { get; set; } = string.Empty;
}