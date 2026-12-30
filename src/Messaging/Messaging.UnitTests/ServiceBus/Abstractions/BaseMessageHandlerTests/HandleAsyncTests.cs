using Messaging.ServiceBus.Abstractions;
using System.Text.Json;

namespace Messaging.UnitTests.ServiceBus.Abstractions.BaseMessageHandlerTests;

public class HandleAsyncTests
{
    [Fact]
    public async Task HandleAsync_ValidBody_DeserializesMessageToHandler()
    {
        // Arrange
        var handler = new TestHandler();

        // Act
        await ((IMessageHandler)handler).HandleAsync(
            BinaryData.FromString("""{"Id":42}"""), CancellationToken.None);

        // Assert
        Assert.Equal(42, handler.Message?.Id);
    }

    [Fact]
    public async Task HandleAsync_ValidBody_PassesCancellationTokenToHandler()
    {
        // Arrange
        var handler = new TestHandler();
        using var cancellation = new CancellationTokenSource();

        // Act
        await ((IMessageHandler)handler).HandleAsync(
            BinaryData.FromString("""{"Id":42}"""), cancellation.Token);

        // Assert
        Assert.Equal(cancellation.Token, handler.CancellationToken);
    }

    [Fact]
    public async Task HandleAsync_NullMessage_ThrowsInvalidOperationException()
    {
        // Arrange
        var handler = new TestHandler();

        // Act
        var exception = await Record.ExceptionAsync(() =>
            ((IMessageHandler)handler).HandleAsync(BinaryData.FromString("null"), CancellationToken.None));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public async Task HandleAsync_NullMessage_DoesNotInvokeHandler()
    {
        // Arrange
        var handler = new TestHandler();

        // Act
        _ = await Record.ExceptionAsync(() =>
            ((IMessageHandler)handler).HandleAsync(BinaryData.FromString("null"), CancellationToken.None));

        // Assert
        Assert.Null(handler.Message);
    }

    [Fact]
    public async Task HandleAsync_InvalidJson_ThrowsJsonException()
    {
        // Arrange
        var handler = new TestHandler();

        // Act
        var exception = await Record.ExceptionAsync(() =>
            ((IMessageHandler)handler).HandleAsync(BinaryData.FromString("not-json"), CancellationToken.None));

        // Assert
        _ = Assert.IsType<JsonException>(exception);
    }

    [Fact]
    public async Task HandleAsync_InvalidJson_DoesNotInvokeHandler()
    {
        // Arrange
        var handler = new TestHandler();

        // Act
        _ = await Record.ExceptionAsync(() =>
            ((IMessageHandler)handler).HandleAsync(BinaryData.FromString("not-json"), CancellationToken.None));

        // Assert
        Assert.Null(handler.Message);
    }

    private sealed record TestMessage(int Id);

    private sealed class TestHandler : Messaging.ServiceBus.Abstractions.BaseMessageHandler<TestMessage>
    {
        public TestMessage? Message { get; private set; }
        public CancellationToken CancellationToken { get; private set; }

        public override Task HandleAsync(TestMessage message, CancellationToken cancellationToken)
        {
            Message = message;
            CancellationToken = cancellationToken;
            return Task.CompletedTask;
        }
    }
}
