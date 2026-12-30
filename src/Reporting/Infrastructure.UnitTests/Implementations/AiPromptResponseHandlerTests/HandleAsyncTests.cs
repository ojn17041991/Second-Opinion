using Communication.Email.Abstractions;
using Communication.Email.Models;
using Contracts.Ai;
using Contracts.Ai.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using ContentBuilder = Infrastructure.Implementations.PromptReportContentBuilder;
using Sut = Infrastructure.Implementations.AiPromptResponseHandler;

namespace Infrastructure.UnitTests.Implementations.AiPromptResponseHandlerTests;

public class HandleAsyncTests
{
    private const string Prompt = "What is the weather like today in London?";
    private const string Email = "user@example.com";

    [Fact]
    public async Task HandleAsync_NoEmail_DoesNotSendEmail()
    {
        // Arrange
        var emailSender = new FakeEmailSender();
        var handler = BuildHandler(emailSender);

        // Act
        await handler.HandleAsync(BuildReport(email: null), CancellationToken.None);

        // Assert
        Assert.Null(emailSender.SentRequest);
    }

    [Fact]
    public async Task HandleAsync_Email_SendsToProvidedAddress()
    {
        // Arrange
        var emailSender = new FakeEmailSender();
        var handler = BuildHandler(emailSender);

        // Act
        await handler.HandleAsync(BuildReport(Email), CancellationToken.None);

        // Assert
        Assert.Equal([Email], emailSender.SentRequest!.To);
    }

    [Fact]
    public async Task HandleAsync_Email_SendsContentFromBuilder()
    {
        // Arrange
        var emailSender = new FakeEmailSender();
        var handler = BuildHandler(emailSender);

        // Act
        await handler.HandleAsync(BuildReport(Email), CancellationToken.None);

        // Assert
        Assert.Contains(Prompt, emailSender.SentRequest!.PlainTextBody, StringComparison.Ordinal);
    }

    private static Sut BuildHandler(IEmailSender emailSender) =>
        new(emailSender, new ContentBuilder(), NullLogger<Sut>.Instance);

    private static PromptReport BuildReport(string? email) =>
        new(Prompt, new PromptResponse([new AgentResponse(AiModel.Claude, true, "claude reply")]), email);

    private sealed class FakeEmailSender : IEmailSender
    {
        public EmailRequest? SentRequest { get; private set; }

        public Task SendAsync(EmailRequest request, CancellationToken cancellationToken = default)
        {
            SentRequest = request;
            return Task.CompletedTask;
        }
    }
}
