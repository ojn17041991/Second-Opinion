using Contracts.Ai;

namespace Infrastructure.Abstractions;

public interface IAiPromptResponsePublisher
{
    Task PublishAsync(PromptResponse response);
}
