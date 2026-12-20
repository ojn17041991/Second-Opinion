using Contracts.Ai;
using Infrastructure.Abstractions;
using Infrastructure.Models;
using System.Text;

namespace Infrastructure.Implementations;

public class PromptReportContentBuilder : IPromptReportContentBuilder
{
    private const string Subject = "Second Opinion Responses";

    public PromptReportContent Build(PromptReport report)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Prompt:");
        builder.AppendLine(report.Prompt);
        builder.AppendLine();

        foreach (var response in report.Response.Responses)
        {
            builder.AppendLine($"{response.Model}:");
            builder.AppendLine(response.Response);
            builder.AppendLine();
        }

        return new PromptReportContent(Subject, builder.ToString());
    }
}
