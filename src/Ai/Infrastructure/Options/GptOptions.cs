namespace Infrastructure.Options;

public class GptOptions
{
    public const string SectionName = "Ai:Agents:Gpt";

    public string Model { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
