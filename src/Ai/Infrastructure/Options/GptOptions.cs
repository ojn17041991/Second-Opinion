namespace Infrastructure.Options;

public class GptOptions
{
    /// <summary>
    /// The configuration section for GPT agent settings.
    /// </summary>
    public const string SectionName = "Agents:Gpt";

    public string Model { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
