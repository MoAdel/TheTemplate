using Domain.Events;
using Infrastructure.Messaging.OutboxPattern;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastructure.Messaging;

/// <summary>
/// Event bus implementation using Outbox pattern for reliable event publishing
/// </summary>
public class OutboxEventBus : IEventBus
{
    private readonly ApplicationDbContext _context;
    private readonly IEventBus _innerEventBus;
    private readonly ILogger<OutboxEventBus> _logger;

    public OutboxEventBus(
        ApplicationDbContext context,
        IEventBus innerEventBus,
        ILogger<OutboxEventBus> logger)
    {
        _context = context;
        _innerEventBus = innerEventBus;
        _logger = logger;
    }

    public async Task PublishAsync<T>(T eventData, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            // Save to outbox table
            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                EventType = typeof(T).AssemblyQualifiedName ?? typeof(T).Name,
                EventData = JsonSerializer.Serialize(eventData),
                CreatedAt = DateTime.UtcNow,
                Status = OutboxMessageStatus.Pending
            };

            await _context.Set<OutboxMessage>().AddAsync(outboxMessage, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Saved event {EventType} to outbox", typeof(T).Name);

            // Optionally publish immediately as well (for better performance)
            // The OutboxProcessor will handle retries if this fails
            try
            {
                await _innerEventBus.PublishAsync(eventData, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to publish event immediately, will be processed by OutboxProcessor");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving event to outbox");
            throw;
        }
    }

    public Task SubscribeAsync<T>(Func<T, CancellationToken, Task> handler, CancellationToken cancellationToken = default) where T : class
    {
        return _innerEventBus.SubscribeAsync(handler, cancellationToken);
    }
}

