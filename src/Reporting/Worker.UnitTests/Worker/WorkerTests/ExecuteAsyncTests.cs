using Infrastructure.Options;
using Messaging.ServiceBus.Abstractions;
using Microsoft.Extensions.Options;
using Sut = Worker.Worker;

namespace Worker.UnitTests.Worker.WorkerTests;

public class ExecuteAsyncTests
{
    [Fact]
    public async Task ExecuteAsync_ValidOptions_RunsConsumerWithTopic()
    {
        // Arrange
        var consumer = new FakeMessageConsumer();
        using var worker = CreateWorker(consumer, topic: "orders");

        // Act
        await worker.StartAsync(CancellationToken.None);
        await consumer.Invoked.WaitAsync(WaitTimeout);

        // Assert
        Assert.Equal("orders", consumer.Topic);
    }

    [Fact]
    public async Task ExecuteAsync_ValidOptions_RunsConsumerWithSubscription()
    {
        // Arrange
        var consumer = new FakeMessageConsumer();
        using var worker = CreateWorker(consumer, subscription: "worker");

        // Act
        await worker.StartAsync(CancellationToken.None);
        await consumer.Invoked.WaitAsync(WaitTimeout);

        // Assert
        Assert.Equal("worker", consumer.Subscription);
    }

    [Fact]
    public async Task ExecuteAsync_StoppingToken_PassesTokenToConsumer()
    {
        // Arrange
        var consumer = new FakeMessageConsumer();
        using var worker = CreateWorker(consumer);
        using var cancellationTokenSource = new CancellationTokenSource();

        // Act
        await worker.StartAsync(cancellationTokenSource.Token);
        await consumer.Invoked.WaitAsync(WaitTimeout);
        await cancellationTokenSource.CancelAsync();

        // Assert
        Assert.True(consumer.CancellationToken.IsCancellationRequested);
    }

    private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(5);

    private static Sut CreateWorker(IMessageConsumer consumer, string topic = "orders", string subscription = "worker")
    {
        var options = Options.Create(new ServiceBusOptions { Topic = topic, Subscription = subscription });
        return new Sut(consumer, options);
    }

    private sealed class FakeMessageConsumer : IMessageConsumer
    {
        private readonly TaskCompletionSource _invoked = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Invoked => _invoked.Task;

        public string? Topic { get; private set; }

        public string? Subscription { get; private set; }

        public CancellationToken CancellationToken { get; private set; }

        public Task RunAsync(string topic, string subscription, CancellationToken cancellationToken)
        {
            Topic = topic;
            Subscription = subscription;
            CancellationToken = cancellationToken;
            _ = _invoked.TrySetResult();
            return Task.CompletedTask;
        }
    }
}
