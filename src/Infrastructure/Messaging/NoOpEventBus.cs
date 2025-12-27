using Microsoft.Extensions.Logging;

namespace Infrastructure.Messaging;

/// <summary>
/// No-op event bus implementation for when messaging is disabled
/// </summary>
public class NoOpEventBus : IEventBus
{
    private readonly ILogger<NoOpEventBus> _logger;

    public NoOpEventBus(ILogger<NoOpEventBus> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync<T>(T eventData, CancellationToken cancellationToken = default) where T : class
    {
        _logger.LogDebug("Messaging is disabled, event {EventType} was not published", typeof(T).Name);
        return Task.CompletedTask;
    }

    public Task SubscribeAsync<T>(Func<T, CancellationToken, Task> handler, CancellationToken cancellationToken = default) where T : class
    {
        _logger.LogDebug("Messaging is disabled, subscription to {EventType} was not registered", typeof(T).Name);
        return Task.CompletedTask;
    }
}

