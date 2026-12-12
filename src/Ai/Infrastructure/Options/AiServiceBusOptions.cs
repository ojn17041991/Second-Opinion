namespace Infrastructure.Options;

public class AiServiceBusOptions
{
    public const string SectionName = "Ai:Messaging:ServiceBus";

    public string TopicName { get; set; } = string.Empty;
}
