using Contracts.Ai.Enums;
using Infrastructure.Abstractions;
using Infrastructure.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json;

namespace Infrastructure.Implementations;

public class GeminiAgent(
    IHttpClientFactory httpClientFactory,
    IOptions<GeminiOptions> geminiOptions,
    IOptions<AiAgentOptions> options) : IAiAgent
{
    public AiModel Model => AiModel.Gemini;

    public async Task<string> PromptAsync(string prompt)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(options.Value.TimeoutSeconds));
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"v1beta/models/{Uri.EscapeDataString(geminiOptions.Value.Model)}:generateContent");
        request.Headers.Add("x-goog-api-key", geminiOptions.Value.ApiKey);
        request.Content = JsonContent.Create(new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } }
        });

        using var client = httpClientFactory.CreateClient(nameof(GeminiAgent));
        using var response = await client.SendAsync(request, timeout.Token);
        response.EnsureSuccessStatusCode();

        using var result = await response.Content.ReadFromJsonAsync<JsonDocument>(timeout.Token);
        var text = string.Empty;
        if (result?.RootElement.TryGetProperty("candidates", out var candidates) == true &&
            candidates.ValueKind == JsonValueKind.Array &&
            candidates.GetArrayLength() > 0 &&
            candidates[0].TryGetProperty("content", out var content) &&
            content.TryGetProperty("parts", out var parts) &&
            parts.ValueKind == JsonValueKind.Array)
        {
            text = string.Concat(parts.EnumerateArray()
                .Where(part => (!part.TryGetProperty("thought", out var thought) || thought.ValueKind != JsonValueKind.True)
                    && part.TryGetProperty("text", out var value) && value.ValueKind == JsonValueKind.String)
                .Select(part => part.GetProperty("text").GetString()));
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("Gemini returned no text response.");
        }

        return text;
    }
}
