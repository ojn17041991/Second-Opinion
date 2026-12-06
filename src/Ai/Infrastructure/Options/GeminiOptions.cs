namespace Infrastructure.Options;

public class GeminiOptions
{
    public const string SectionName = "Ai:Agents:Gemini";

    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}
