namespace Infrastructure.Constants;

internal static class GeminiConstants
{
    public const string GenerateContentRoute = "v1beta/models/{0}:generateContent";
    public const string ApiKeyHeader = "x-goog-api-key";
    public const string Candidates = "candidates";
    public const string Content = "content";
    public const string Parts = "parts";
    public const string Thought = "thought";
    public const string Text = "text";
    public const string EmptyResponseMessage = "Gemini returned no text response.";
}
