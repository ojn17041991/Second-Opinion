using Contracts.Ai;

namespace Infrastructure.Abstractions;

public interface IAiPromptReportPublisher
{
    Task PublishAsync(PromptReport report);
}
