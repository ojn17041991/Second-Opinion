using Infrastructure.Abstractions;
using Infrastructure.Constants;
using System.Text.Json;

namespace Infrastructure.Implementations.Agents;

public class GeminiAiResponseParser : IAiResponseParser<JsonDocument>
{
    public string Parse(JsonDocument? response)
    {
        var text = string.Empty;
        
        if (response?.RootElement.TryGetProperty(GeminiConstants.Candidates, out var candidates) == true &&
            candidates.ValueKind == JsonValueKind.Array &&
            candidates.GetArrayLength() > 0 &&
            candidates[0].TryGetProperty(GeminiConstants.Content, out var content) &&
            content.TryGetProperty(GeminiConstants.Parts, out var parts) &&
            parts.ValueKind == JsonValueKind.Array)
        {
            text = string.Concat(parts.EnumerateArray()
                .Where(part => (!part.TryGetProperty(GeminiConstants.Thought, out var thought) || thought.ValueKind != JsonValueKind.True)
                    && part.TryGetProperty(GeminiConstants.Text, out var value) && value.ValueKind == JsonValueKind.String)
                .Select(part => part.GetProperty(GeminiConstants.Text).GetString()));
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException(GeminiConstants.EmptyResponseMessage);
        }

        return text;
    }
}
