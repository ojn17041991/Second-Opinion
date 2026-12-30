using Contracts.Ai;
using Contracts.Ai.Enums;
using Infrastructure.Options;
using Messaging.ServiceBus.Abstractions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Sut = Infrastructure.Implementations.AiPromptReportPublisher;

namespace Infrastructure.UnitTests.Implementations.AiPromptReportPublisherTests;

public class PublishAsyncTests
{
    private const string TopicName = "sbt-so-prompt";

    [Fact]
    public async Task PublishAsync_ValidReport_PublishesToConfiguredTopic()
    {
        // Arrange
        var messagePublisher = new FakeMessagePublisher();
        var publisher = BuildPublisher(messagePublisher);

        // Act
        await publisher.PublishAsync(BuildReport());

        // Assert
        Assert.Equal(TopicName, messagePublisher.Topic);
    }

    [Fact]
    public async Task PublishAsync_ValidReport_PublishesFullReportObject()
    {
        // Arrange
        var messagePublisher = new FakeMessagePublisher();
        var publisher = BuildPublisher(messagePublisher);
        var report = BuildReport();

        // Act
        await publisher.PublishAsync(report);

        // Assert
        Assert.Same(report, messagePublisher.Message);
    }

    [Fact]
    public async Task PublishAsync_PublishFails_DoesNotThrow()
    {
        // Arrange
        var publisher = BuildPublisher(new FakeMessagePublisher(new InvalidOperationException()));

        // Act
        var exception = await Record.ExceptionAsync(() => publisher.PublishAsync(BuildReport()));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public async Task PublishAsync_PublishFails_LogsErrorWithTopicName()
    {
        // Arrange
        var logger = new FakeLogger<Sut>();
        var publisher = BuildPublisher(new FakeMessagePublisher(new InvalidOperationException()), logger);

        // Act
        await publisher.PublishAsync(BuildReport());

        // Assert
        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Error, entry.Level);
        Assert.Contains(TopicName, entry.Message, StringComparison.Ordinal);
    }

    private static Sut BuildPublisher(IMessagePublisher messagePublisher, ILogger<Sut>? logger = null) =>
        new(
            messagePublisher,
            Microsoft.Extensions.Options.Options.Create(new AiServiceBusOptions { TopicName = TopicName }),
            logger ?? NullLogger<Sut>.Instance);

    private static PromptReport BuildReport() =>
        new("prompt", new PromptResponse([new AgentResponse(AiModel.Claude, true, "claude reply")]), null);

    private sealed class FakeMessagePublisher(Exception? exception = null) : IMessagePublisher
    {
        public string? Topic { get; private set; }

        public object? Message { get; private set; }

        public Task PublishAsync<T>(string topic, T message, CancellationToken cancellationToken = default)
        {
            Topic = topic;
            Message = message;

            return exception is null
                ? Task.CompletedTask
                : Task.FromException(exception);
        }
    }

    private sealed class FakeLogger<T> : ILogger<T>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, formatter(state, exception)));
    }
}
