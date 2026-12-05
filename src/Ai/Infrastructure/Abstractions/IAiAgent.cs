using Contracts.Ai.Enums;

namespace Infrastructure.Abstractions;

/// <summary>
/// Prompts a single AI model and returns its text response.
/// </summary>
public interface IAiAgent
{
    /// <summary>
    /// The model this agent represents.
    /// </summary>
    AiModel Model { get; }

    /// <summary>
    /// Sends the prompt to the model and returns its response.
    /// </summary>
    /// <param name="prompt">The prompt to send.</param>
    /// <returns>The model's text response.</returns>
    Task<string> PromptAsync(string prompt);
}
