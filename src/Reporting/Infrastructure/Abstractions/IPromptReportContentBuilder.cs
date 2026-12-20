using Contracts.Ai;
using Infrastructure.Models;

namespace Infrastructure.Abstractions;

public interface IPromptReportContentBuilder
{
    PromptReportContent Build(PromptReport report);
}
