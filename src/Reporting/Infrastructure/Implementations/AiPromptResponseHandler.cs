using Communication.Email.Abstractions;
using Communication.Email.Models;
using Contracts.Ai;
using Infrastructure.Abstractions;
using Messaging.ServiceBus.Abstractions;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Implementations;

public class AiPromptResponseHandler(
    IEmailSender emailSender,
    IPromptReportContentBuilder contentBuilder,
    ILogger<AiPromptResponseHandler> logger) : BaseMessageHandler<PromptReport>
{
    public override async Task HandleAsync(PromptReport message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (string.IsNullOrWhiteSpace(message.Email))
        {
            logger.LogInformation("Prompt report has no email address, skipping email.");
            return;
        }

        var content = contentBuilder.Build(message);
        var request = new EmailRequest([message.Email], content.Subject, content.PlainTextBody);
        await emailSender.SendAsync(request, cancellationToken);
    }
}
