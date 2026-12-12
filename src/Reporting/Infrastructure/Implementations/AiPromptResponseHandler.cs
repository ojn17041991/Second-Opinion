using Contracts.Ai;
using Messaging.ServiceBus.Abstractions;

namespace Infrastructure.Implementations;

public class AiPromptResponseHandler : BaseMessageHandler<PromptResponse>
{
    public override Task HandleAsync(PromptResponse message, CancellationToken cancellationToken)
    {
        // TODO: Generate the report from the prompt response.
        return Task.CompletedTask;
    }
}
