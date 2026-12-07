using Contracts.Ai.Enums;
using Infrastructure.Abstractions;
using Infrastructure.Constants;
using Infrastructure.Models;
using Infrastructure.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace Infrastructure.Implementations.Agents;

public class ClaudeAgent(
    IHttpClientFactory httpClientFactory,
    IOptions<ClaudeOptions> claudeOptions,
    IOptions<AiAgentOptions> options,
    IAiResponseParser<ClaudeMessageResponse> responseParser) : IAiAgent
{
    public AiModel Model => AiModel.Claude;

    public async Task<string> PromptAsync(string prompt)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(options.Value.TimeoutSeconds));

        using var request = new HttpRequestMessage(HttpMethod.Post, ClaudeConstants.MessagesRoute);
        request.Headers.Add(ClaudeConstants.ApiKeyHeader, claudeOptions.Value.ApiKey);
        request.Headers.Add(ClaudeConstants.VersionHeader, ClaudeConstants.ApiVersion);
        request.Content = JsonContent.Create(new
        {
            model = claudeOptions.Value.Model,
            max_tokens = claudeOptions.Value.MaxTokens,
            messages = new[] { new { role = ClaudeConstants.UserRole, content = prompt } }
        });

        using var client = httpClientFactory.CreateClient(nameof(ClaudeAgent));
        using var response = await client.SendAsync(request, timeout.Token);
        
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ClaudeMessageResponse>(timeout.Token);
        return responseParser.Parse(result);
    }
}
