using System.Text.Json.Serialization;

namespace Contracts.Ai.Enums
{
    /// <summary>
    /// Identifies an AI model that a prompt can be sent to.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AiModel
    {
        Claude,
        Gemini,
        Gpt
    }
}
