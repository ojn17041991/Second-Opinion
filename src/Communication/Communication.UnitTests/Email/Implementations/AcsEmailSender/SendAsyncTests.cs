using Azure;
using Azure.Communication.Email;
using Communication.Email.Implementations;
using Communication.Email.Models;
using Communication.Email.Options;
using Microsoft.Extensions.Options;
using Moq;

namespace Communication.UnitTests.Email.Implementations;

public class SendAsyncTests
{
    private const string SenderAddress = "DoNotReply@test.azurecomm.net";

    [Fact]
    public async Task SendAsync_ValidRequest_SendsOneMessage()
    {
        // Arrange
        var sentMessages = new List<EmailMessage>();
        var clientMock = CreateClientMock(sentMessages);
        var sender = CreateSender(clientMock.Object);
        var request = new EmailRequest(new[] { "first@example.com" }, "Subject", "Body");

        // Act
        await sender.SendAsync(request);

        // Assert
        _ = Assert.Single(sentMessages);
    }

    [Fact]
    public async Task SendAsync_ValidRequest_UsesConfiguredSenderAddress()
    {
        // Arrange
        var sentMessages = new List<EmailMessage>();
        var clientMock = CreateClientMock(sentMessages);
        var sender = CreateSender(clientMock.Object);
        var request = new EmailRequest(new[] { "first@example.com" }, "Subject", "Body");

        // Act
        await sender.SendAsync(request);

        // Assert
        Assert.Equal(SenderAddress, sentMessages[0].SenderAddress);
    }

    [Fact]
    public async Task SendAsync_ValidRequest_AddressesAllRecipients()
    {
        // Arrange
        var sentMessages = new List<EmailMessage>();
        var clientMock = CreateClientMock(sentMessages);
        var sender = CreateSender(clientMock.Object);
        var request = new EmailRequest(new[] { "first@example.com", "second@example.com" }, "Subject", "Body");

        // Act
        await sender.SendAsync(request);

        // Assert
        Assert.Equal(new[] { "first@example.com", "second@example.com" }, sentMessages[0].Recipients.To.Select(a => a.Address));
    }

    [Fact]
    public async Task SendAsync_ValidRequest_SetsSubjectAndPlainTextBody()
    {
        // Arrange
        var sentMessages = new List<EmailMessage>();
        var clientMock = CreateClientMock(sentMessages);
        var sender = CreateSender(clientMock.Object);
        var request = new EmailRequest(new[] { "first@example.com" }, "Subject", "Body");

        // Act
        await sender.SendAsync(request);

        // Assert
        Assert.Equal("Subject", sentMessages[0].Content.Subject);
        Assert.Equal("Body", sentMessages[0].Content.PlainText);
    }

    [Fact]
    public async Task SendAsync_NoRecipients_ThrowsArgumentException()
    {
        // Arrange
        var clientMock = new Mock<EmailClient>();
        var sender = CreateSender(clientMock.Object);
        var request = new EmailRequest(Array.Empty<string>(), "Subject", "Body");

        // Act & Assert
        _ = await Assert.ThrowsAsync<ArgumentException>(() => sender.SendAsync(request));
    }

    [Fact]
    public async Task SendAsync_NoRecipients_DoesNotSendMessage()
    {
        // Arrange
        var clientMock = new Mock<EmailClient>();
        var sender = CreateSender(clientMock.Object);
        var request = new EmailRequest(Array.Empty<string>(), "Subject", "Body");

        // Act
        _ = await Assert.ThrowsAsync<ArgumentException>(() => sender.SendAsync(request));

        // Assert
        clientMock.Verify(c => c.SendAsync(It.IsAny<WaitUntil>(), It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SendAsync_NullRequest_ThrowsArgumentNullException()
    {
        // Arrange
        var clientMock = new Mock<EmailClient>();
        var sender = CreateSender(clientMock.Object);

        // Act & Assert
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => sender.SendAsync(null!));
    }

    private static Mock<EmailClient> CreateClientMock(List<EmailMessage> sentMessages)
    {
        var clientMock = new Mock<EmailClient>();
        _ = clientMock
            .Setup(c => c.SendAsync(WaitUntil.Completed, It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
            .Callback<WaitUntil, EmailMessage, CancellationToken>((_, message, _) => sentMessages.Add(message))
            .ReturnsAsync((EmailSendOperation)null!);

        return clientMock;
    }

    private static AcsEmailSender CreateSender(EmailClient client)
    {
        var options = Options.Create(new EmailOptions
        {
            Endpoint = "https://test.communication.azure.com",
            SenderAddress = SenderAddress
        });

        return new AcsEmailSender(client, options);
    }
}
