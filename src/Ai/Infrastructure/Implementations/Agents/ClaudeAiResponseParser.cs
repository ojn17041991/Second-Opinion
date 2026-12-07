using Infrastructure.Abstractions;
using Infrastructure.Constants;
using Infrastructure.Models;

namespace Infrastructure.Implementations.Agents;

public class ClaudeAiResponseParser : IAiResponseParser<ClaudeMessageResponse>
{
    public string Parse(ClaudeMessageResponse? response)
    {
        var text = string.Concat(response?.Content?
            .Where(block => block.Type == ClaudeConstants.TextBlockType)
            .Select(block => block.Text)
            .Where(value => !string.IsNullOrEmpty(value)));

        if (string.IsNullOrWhiteSpace(text))
        {
            throw new InvalidOperationException(ClaudeConstants.EmptyResponseMessage);
        }

        return text;
    }
}
