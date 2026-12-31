namespace Infrastructure.Options;

public class GeminiOptions
{
    /// <summary>
    /// The configuration section for Gemini agent settings.
    /// </summary>
    public const string SectionName = "Agents:Gemini";

    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
