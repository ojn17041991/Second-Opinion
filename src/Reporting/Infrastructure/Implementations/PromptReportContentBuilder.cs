using Contracts.Ai;
using Infrastructure.Abstractions;
using Infrastructure.Models;
using System.Globalization;
using System.Text;

namespace Infrastructure.Implementations;

public class PromptReportContentBuilder : IPromptReportContentBuilder
{
    private const string Subject = "Second Opinion Responses";

    public PromptReportContent Build(PromptReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        var builder = new StringBuilder();
        _ = builder.AppendLine("Prompt:");
        _ = builder.AppendLine(report.Prompt);
        _ = builder.AppendLine();

        foreach (var response in report.Response.Responses)
        {
            _ = builder.AppendLine(CultureInfo.InvariantCulture, $"{response.Model}:");
            _ = builder.AppendLine(response.Response);
            _ = builder.AppendLine();
        }

        return new PromptReportContent(Subject, builder.ToString());
    }
}
