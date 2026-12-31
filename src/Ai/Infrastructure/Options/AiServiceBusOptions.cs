namespace Infrastructure.Options;

public class AiServiceBusOptions
{
    /// <summary>
    /// The configuration section for API Service Bus routing.
    /// </summary>
    public const string SectionName = "Api:ServiceBus";

    public string TopicName { get; set; } = string.Empty;
}
