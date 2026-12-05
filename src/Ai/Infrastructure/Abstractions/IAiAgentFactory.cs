using Contracts.Ai;

namespace Infrastructure.Abstractions;

public interface IAiAgentFactory
{
    IReadOnlyCollection<IAiAgent> CreateAgents(PromptRequest request);
}
