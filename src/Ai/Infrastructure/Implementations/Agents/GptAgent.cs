using Contracts.Ai.Enums;
using Infrastructure.Options;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using Infrastructure.Abstractions;

namespace Infrastructure.Implementations.Agents;

public class GptAgent(ChatClient client, IOptions<AiAgentOptions> options) : IAiAgent
{
    public AiModel Model => AiModel.Gpt;

    public async Task<string> PromptAsync(string prompt)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(options.Value.TimeoutSeconds));

        ChatCompletion completion = await client.CompleteChatAsync(
            [new UserChatMessage(prompt)], options: null, cancellationToken: timeout.Token);

        var text = string.Concat(completion.Content
            .Where(part => part.Kind == ChatMessageContentPartKind.Text)
            .Select(part => part.Text));

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException("GPT returned no text response.");
        }

        return text;
    }
}
