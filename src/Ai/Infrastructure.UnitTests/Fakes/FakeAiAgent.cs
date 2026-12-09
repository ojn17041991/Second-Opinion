using Contracts.Ai.Enums;
using Infrastructure.Abstractions;

namespace Infrastructure.UnitTests.Fakes;

internal sealed class FakeAiAgent(AiModel model, string response = "", Exception? exception = null) : IAiAgent
{
    public AiModel Model { get; } = model;

    public string? LastPrompt { get; private set; }

    public Task<string> PromptAsync(string prompt)
    {
        LastPrompt = prompt;

        return exception is null
            ? Task.FromResult(response)
            : Task.FromException<string>(exception);
    }
}
