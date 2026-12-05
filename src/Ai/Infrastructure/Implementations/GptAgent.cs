using Infrastructure.Abstractions;
using Contracts.Ai.Enums;
using OpenAI.Chat;

namespace Infrastructure.Implementations;

public class GptAgent(ChatClient client) : IAiAgent
{
    public AiModel Model => AiModel.Gpt;

    public async Task<string> PromptAsync(string prompt)
    {
        ChatCompletion completion = await client.CompleteChatAsync(
            [new UserChatMessage(prompt)], options: null);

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
