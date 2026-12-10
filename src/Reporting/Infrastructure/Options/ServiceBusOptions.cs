namespace Infrastructure.Options;

/// <summary>
/// Represents configuration settings for the Service Bus topic and subscription the worker consumes from.
/// </summary>
public class ServiceBusOptions
{
    /// <summary>
    /// Configuration section path for Service Bus worker settings.
    /// </summary>
    public const string SectionName = "Worker:ServiceBus";

    /// <summary>
    /// Gets or sets the name of the topic to consume from.
    /// </summary>
    public string Topic { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name of the subscription to consume from.
    /// </summary>
    public string Subscription { get; set; } = string.Empty;
}
