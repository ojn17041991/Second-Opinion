using Contracts.Ai.Enums;
using Infrastructure.Abstractions;
using Infrastructure.Constants;
using Infrastructure.Options;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Implementations.Agents;

public class GeminiAgent(
    IHttpClientFactory httpClientFactory,
    IOptions<GeminiOptions> geminiOptions,
    IOptions<AiAgentOptions> options,
    IAiResponseParser<JsonDocument> responseParser) : IAiAgent
{
    private static readonly CompositeFormat GenerateContentRoute = CompositeFormat.Parse(GeminiConstants.GenerateContentRoute);

    public AiModel Model => AiModel.Gemini;

    public async Task<string> PromptAsync(string prompt)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(options.Value.TimeoutSeconds));

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            string.Format(
                CultureInfo.InvariantCulture,
                GenerateContentRoute,
                Uri.EscapeDataString(geminiOptions.Value.Model)));
        request.Headers.Add(GeminiConstants.ApiKeyHeader, geminiOptions.Value.ApiKey);
        request.Content = JsonContent.Create(new
        {
            contents = new[] { new { parts = new[] { new { text = prompt } } } }
        });

        using var client = httpClientFactory.CreateClient(nameof(GeminiAgent));
        using var response = await client.SendAsync(request, timeout.Token);

        _ = response.EnsureSuccessStatusCode();

        using var result = await response.Content.ReadFromJsonAsync<JsonDocument>(timeout.Token);
        return responseParser.Parse(result);
    }
}
