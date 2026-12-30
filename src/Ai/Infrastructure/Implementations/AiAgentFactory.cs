using Contracts.Ai;
using Exceptions.Exceptions;
using Infrastructure.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Implementations;

public class AiAgentFactory(IServiceProvider serviceProvider) : IAiAgentFactory
{
    public IReadOnlyCollection<IAiAgent> Build(PromptRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return [.. request.Models.Select(model =>
            serviceProvider.GetKeyedService<IAiAgent>(model)
                ?? throw new BadRequestException("One or more selected AI models are not supported.")
        )];
    }
}
