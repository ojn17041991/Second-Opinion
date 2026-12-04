namespace Infrastructure.Ai.Options
{
    public class AiHttpOptions
    {
        public const string SectionName = "Gateway:Http:Ai";
        public string BaseUrl { get; set; } = string.Empty;
        public string PromptEndpoint { get; set; } = string.Empty;
    }
}
