using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Options;

public class AiAgentOptions
{
    /// <summary>
    /// The configuration section for AI agent settings.
    /// </summary>
    public const string SectionName = "Agents";

    [Range(1, int.MaxValue)]
    public int TimeoutSeconds { get; set; }
}
