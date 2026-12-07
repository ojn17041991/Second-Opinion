using System.Text.Json.Serialization;

namespace Infrastructure.Models;

public sealed class ClaudeMessageResponse
{
    [JsonPropertyName("content")]
    public IReadOnlyCollection<ClaudeContentBlock>? Content { get; init; }
}

public sealed class ClaudeContentBlock
{
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    [JsonPropertyName("text")]
    public string? Text { get; init; }
}
