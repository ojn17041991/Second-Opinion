using Contracts.Ai;
using Infrastructure.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Implementations;

public class AiAgentFactory(IServiceProvider serviceProvider) : IAiAgentFactory
{
    public IReadOnlyCollection<IAiAgent> CreateAgents(PromptRequest request)
    {
        return request.Models.Select(model =>
            serviceProvider.GetRequiredKeyedService<IAiAgent>(model)
        ).ToArray();
    }
}
