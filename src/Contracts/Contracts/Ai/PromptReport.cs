namespace Contracts.Ai;

/// <summary>
/// Contains a prompt, the responses it produced, and the optional email address to report them to.
/// </summary>
/// <param name="Prompt">The prompt that was sent to the AI models.</param>
/// <param name="Response">The responses returned by each AI model for the prompt.</param>
/// <param name="Email">The optional email address to send the report to.</param>
public sealed record PromptReport(string Prompt, PromptResponse Response, string? Email);
