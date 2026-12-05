using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Options;

public class AiAgentOptions
{
    public const string SectionName = "Ai:Agents";

    [Range(1, int.MaxValue)]
    public int TimeoutSeconds { get; set; }
}
