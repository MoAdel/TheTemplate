namespace Infrastructure.Messaging;

/// <summary>
/// Event bus interface for publishing domain events
/// </summary>
public interface IEventBus
{
    /// <summary>
    /// Publish an event asynchronously
    /// </summary>
    Task PublishAsync<T>(T eventData, CancellationToken cancellationToken = default) where T : class;

    /// <summary>
    /// Subscribe to an event type
    /// </summary>
    Task SubscribeAsync<T>(Func<T, CancellationToken, Task> handler, CancellationToken cancellationToken = default) where T : class;
}

