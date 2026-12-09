namespace Messaging.ServiceBus.Abstractions
{
    /// <summary>
    /// Defines a contract for consuming messages from a topic subscription asynchronously. Implementations run until cancellation is requested.
    /// </summary>
    public interface IMessageConsumer
    {
        /// <summary>
        /// Consumes messages from the specified topic subscription until cancellation is requested.
        /// </summary>
        /// <param name="topic">The topic name.</param>
        /// <param name="subscription">The subscription name.</param>
        /// <param name="cancellationToken">A token used to cancel the operation.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task RunAsync(string topic, string subscription, CancellationToken cancellationToken);
    }
}
