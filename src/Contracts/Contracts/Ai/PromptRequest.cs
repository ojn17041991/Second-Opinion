using Contracts.Ai.Enums;
using System.ComponentModel.DataAnnotations;

namespace Contracts.Ai
{
    /// <summary>
    /// Represents a request to send a prompt to one or more AI models.
    /// </summary>
    public record PromptRequest
    {
        /// <summary>
        /// Gets the prompt to send to the AI models.
        /// </summary>
        /// <value>The prompt text, between 20 and 500 characters long.</value>
        [MinLength(20, ErrorMessage = "Prompt must be at least 20 characters long.")]
        [MaxLength(500, ErrorMessage = "Prompt must be at most 500 characters long.")]
        public required string Prompt { get; init; }

        /// <summary>
        /// Gets the AI models that the prompt is sent to.
        /// </summary>
        /// <value>The set of selected AI models. Must contain at least one model.</value>
        [MinLength(1, ErrorMessage = "At least one AI model must be selected.")]
        public required HashSet<AiModel> Models { get; init; }

        /// <summary>
        /// Gets the optional email address that the prompt responses are sent to.
        /// </summary>
        /// <value>A valid email address, or <see langword="null"/> if no email should be sent.</value>
        [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
        public string? Email { get; init; }
    }
}
