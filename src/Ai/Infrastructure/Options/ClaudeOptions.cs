using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Options;

public class ClaudeOptions
{
    /// <summary>
    /// The configuration section for Claude agent settings.
    /// </summary>
    public const string SectionName = "Agents:Claude";

    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int MaxTokens { get; set; }
}
