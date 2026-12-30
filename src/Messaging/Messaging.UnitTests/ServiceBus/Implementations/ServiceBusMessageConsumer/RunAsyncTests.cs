using Azure.Messaging.ServiceBus;
using Messaging.ServiceBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Consumer = Messaging.ServiceBus.Implementations.ServiceBusMessageConsumer;

namespace Messaging.UnitTests.ServiceBus.Implementations.ServiceBusMessageConsumer;

public class RunAsyncTests
{
    private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(5);

    [Theory]
    [InlineData(null, "subscription", "topic")]
    [InlineData("  ", "subscription", "topic")]
    [InlineData("topic", null, "subscription")]
    [InlineData("topic", "  ", "subscription")]
    public async Task RunAsync_RejectsInvalidTopicOrSubscription(
        string? topic, string? subscription, string parameter)
    {
        // Arrange
        await using var provider = new ServiceCollection().BuildServiceProvider();
        var client = new Mock<ServiceBusClient>();
        var consumer = CreateConsumer(client.Object, provider);

        // Act
        var error = await Assert.ThrowsAsync<ArgumentException>(
            () => consumer.RunAsync(topic!, subscription!, CancellationToken.None));

        // Assert
        Assert.Equal(parameter, error.ParamName);
        client.Verify(c => c.CreateProcessor(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ServiceBusProcessorOptions>()), Times.Never);
    }

    [Fact]
    public async Task RunAsync_RejectsMissingHandlerBeforeCreatingProcessor()
    {
        // Arrange
        await using var provider = new ServiceCollection().BuildServiceProvider();
        var client = new Mock<ServiceBusClient>();
        var consumer = CreateConsumer(client.Object, provider);

        // Act
        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => consumer.RunAsync("topic", "subscription", CancellationToken.None));

        // Assert
        Assert.Equal("No message handler registered.", error.Message);
        client.Verify(c => c.CreateProcessor(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ServiceBusProcessorOptions>()), Times.Never);
    }

    [Fact]
    public async Task RunAsync_ValidArguments_CreatesProcessorWithAutoCompleteEnabled()
    {
        // Arrange
        await using var fixture = new ConsumerFixture();

        // Act
        await fixture.StartAsync();

        // Assert
        fixture.Client.Verify(c => c.CreateProcessor(
            "topic",
            "subscription",
            It.Is<ServiceBusProcessorOptions>(options => options.AutoCompleteMessages)), Times.Once);
    }

    [Fact]
    public async Task RunAsync_MessageReceived_PassesBodyToHandler()
    {
        // Arrange
        await using var fixture = new ConsumerFixture();
        await fixture.StartAsync();

        // Act
        await fixture.DeliverAsync("first");

        // Assert
        Assert.Equal(new[] { "first" }, fixture.Handled.Select(item => item.Body));
    }

    [Fact]
    public async Task RunAsync_MessageReceived_PassesProcessorCancellationTokenToHandler()
    {
        // Arrange
        await using var fixture = new ConsumerFixture();
        await fixture.StartAsync();
        using var messageCancellation = new CancellationTokenSource();

        // Act
        await fixture.DeliverAsync("first", messageCancellation.Token);

        // Assert
        Assert.Equal(messageCancellation.Token, fixture.Handled.Single().Token);
    }

    [Fact]
    public async Task RunAsync_MessageHandled_DisposesHandlerScope()
    {
        // Arrange
        await using var fixture = new ConsumerFixture();
        await fixture.StartAsync();
        await fixture.DeliverAsync("first");

        // Assert
        Assert.Contains(fixture.Handled.Single().ScopeId, fixture.DisposedScopes);
    }

    [Fact]
    public async Task RunAsync_MultipleMessages_HandlesEachMessageInNewScope()
    {
        // Arrange
        await using var fixture = new ConsumerFixture();
        await fixture.StartAsync();

        // Act
        await fixture.DeliverAsync("first");
        await fixture.DeliverAsync("second");

        // Assert
        Assert.NotEqual(fixture.Handled[0].ScopeId, fixture.Handled[1].ScopeId);
    }

    [Fact]
    public async Task RunAsync_ProcessorReportsError_KeepsProcessingMessages()
    {
        // Arrange
        await using var fixture = new ConsumerFixture();
        await fixture.StartAsync();
        await fixture.ReportErrorAsync(new InvalidOperationException("Transient failure."));

        // Act
        await fixture.DeliverAsync("after-error");

        // Assert
        Assert.Equal(new[] { "after-error" }, fixture.Handled.Select(item => item.Body));
    }

    [Fact]
    public async Task RunAsync_HandlerFails_PropagatesHandlerException()
    {
        // Arrange
        await using var fixture = new ConsumerFixture(failingHandler: true);
        await fixture.StartAsync();

        // Act
        var exception = await Record.ExceptionAsync(() => fixture.DeliverAsync("message"));

        // Assert
        _ = Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public async Task RunAsync_Cancelled_StopsProcessor()
    {
        // Arrange
        await using var fixture = new ConsumerFixture();
        await fixture.StartAsync();

        // Act
        fixture.Cancel();
        await fixture.Run.WaitAsync(WaitTimeout);

        // Assert
        Assert.True(fixture.Processor.Stopped);
    }

    [Fact]
    public async Task RunAsync_Cancelled_CompletesWithoutThrowing()
    {
        // Arrange
        await using var fixture = new ConsumerFixture();
        await fixture.StartAsync();

        // Act
        fixture.Cancel();
        var exception = await Record.ExceptionAsync(() => fixture.Run.WaitAsync(WaitTimeout));

        // Assert
        Assert.Null(exception);
    }

    private static Consumer CreateConsumer(ServiceBusClient client, ServiceProvider provider) =>
        new(client, provider.GetRequiredService<IServiceScopeFactory>(), NullLogger<Consumer>.Instance);

    private sealed record HandledMessage(string Body, Guid ScopeId, CancellationToken Token);

    private sealed class ConsumerFixture : IAsyncDisposable
    {
        private readonly CancellationTokenSource _cancellation = new();
        private readonly ServiceProvider _provider;
        private readonly Consumer _consumer;

        public ConsumerFixture(bool failingHandler = false)
        {
            var services = new ServiceCollection();
            _ = services.AddScoped(_ => new ScopeMarker(DisposedScopes));
            if (failingHandler)
            {
                _ = services.AddScoped<IMessageHandler, FailingHandler>();
            }
            else
            {
                _ = services.AddScoped<IMessageHandler>(sp =>
                    new RecordingHandler(sp.GetRequiredService<ScopeMarker>(), Handled));
            }

            _provider = services.BuildServiceProvider();
            _ = Client.Setup(c => c.CreateProcessor("topic", "subscription", It.IsAny<ServiceBusProcessorOptions>()))
                .Returns(Processor);
            _consumer = CreateConsumer(Client.Object, _provider);
        }

        public List<HandledMessage> Handled { get; } = [];

        public List<Guid> DisposedScopes { get; } = [];

        public TestProcessor Processor { get; } = new();

        public Mock<ServiceBusClient> Client { get; } = new();

        public Task Run { get; private set; } = Task.CompletedTask;

        public async Task StartAsync()
        {
            Run = _consumer.RunAsync("topic", "subscription", _cancellation.Token);
            await Processor.Started.Task.WaitAsync(WaitTimeout);
        }

        public Task DeliverAsync(string body, CancellationToken cancellationToken = default) =>
            Processor.DeliverAsync(body, cancellationToken);

        public Task ReportErrorAsync(Exception exception) => Processor.ReportErrorAsync(exception);

        public void Cancel() => _cancellation.Cancel();

        public async ValueTask DisposeAsync()
        {
            _cancellation.Cancel();
            await Run.WaitAsync(WaitTimeout);
            _cancellation.Dispose();
            await _provider.DisposeAsync();
        }
    }

    private sealed class ScopeMarker(List<Guid> disposedScopes) : IDisposable
    {
        public Guid Id { get; } = Guid.NewGuid();

        public void Dispose() => disposedScopes.Add(Id);
    }

    private sealed class RecordingHandler(ScopeMarker marker, List<HandledMessage> handled) : IMessageHandler
    {
        public Task HandleAsync(BinaryData body, CancellationToken cancellationToken)
        {
            handled.Add(new HandledMessage(body.ToString(), marker.Id, cancellationToken));
            return Task.CompletedTask;
        }
    }

    private sealed class FailingHandler : IMessageHandler
    {
        public Task HandleAsync(BinaryData body, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Handler failed.");
    }

    private sealed class TestProcessor : ServiceBusProcessor
    {
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public bool Stopped { get; private set; }

        public override Task StartProcessingAsync(CancellationToken cancellationToken = default)
        {
            Started.SetResult();
            return Task.CompletedTask;
        }

        public override Task StopProcessingAsync(CancellationToken cancellationToken = default)
        {
            Stopped = true;
            return Task.CompletedTask;
        }

        public override Task CloseAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task DeliverAsync(string body, CancellationToken cancellationToken)
        {
            var message = ServiceBusModelFactory.ServiceBusReceivedMessage(BinaryData.FromString(body));
            var args = new ProcessMessageEventArgs(message, Mock.Of<ServiceBusReceiver>(), cancellationToken);
            return OnProcessMessageAsync(args);
        }

        public Task ReportErrorAsync(Exception exception)
        {
            var args = new ProcessErrorEventArgs(
                exception,
                ServiceBusErrorSource.Receive,
                "test.servicebus.windows.net",
                "topic/subscriptions/subscription",
                "test-identifier",
                CancellationToken.None);
            return OnProcessErrorAsync(args);
        }
    }
}
