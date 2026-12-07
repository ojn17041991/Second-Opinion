namespace Infrastructure.Constants;

internal static class ClaudeConstants
{
    public const string MessagesRoute = "v1/messages";
    public const string ApiKeyHeader = "x-api-key";
    public const string VersionHeader = "anthropic-version";
    public const string ApiVersion = "2023-06-01";
    public const string UserRole = "user";
    public const string TextBlockType = "text";
    public const string EmptyResponseMessage = "Claude returned no text response.";
}
