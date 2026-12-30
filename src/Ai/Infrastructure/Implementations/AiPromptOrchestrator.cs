using Contracts.Ai;
using Infrastructure.Abstractions;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Implementations;

public class AiPromptOrchestrator(
    IAiAgentFactory agentFactory,
    IAiPromptReportPublisher reportPublisher,
    ILogger<AiPromptOrchestrator> logger) : IAiPromptOrchestrator
{
    public async Task<PromptResponse> PromptAsync(PromptRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var agents = agentFactory.Build(request);
        var responses = await Task.WhenAll(agents.Select(agent => PromptAgentAsync(agent, request.Prompt)));
        var promptResponse = new PromptResponse(responses);
        await reportPublisher.PublishAsync(new PromptReport(request.Prompt, promptResponse, request.Email));
        return promptResponse;
    }

    private async Task<AgentResponse> PromptAgentAsync(IAiAgent agent, string prompt)
    {
        try
        {
            var response = await agent.PromptAsync(prompt);
            return new AgentResponse(agent.Model, true, response);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to prompt {Model}", agent.Model);
            return new AgentResponse(agent.Model, false, $"Failed to prompt {agent.Model}");
        }
    }
}
