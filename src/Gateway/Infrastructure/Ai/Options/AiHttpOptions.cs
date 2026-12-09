namespace Infrastructure.Ai.Options
{
    /// <summary>
    /// Represents configuration settings for the HTTP connection to the AI service.
    /// </summary>
    public class AiHttpOptions
    {
        /// <summary>
        /// Configuration section path for AI HTTP settings.
        /// </summary>
        public const string SectionName = "Gateway:Http:Ai";

        /// <summary>
        /// Gets or sets the absolute base URL of the AI service.
        /// </summary>
        public string BaseUrl { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the route of the prompt endpoint, relative to the base URL.
        /// </summary>
        public string PromptEndpoint { get; set; } = string.Empty;
    }
}
