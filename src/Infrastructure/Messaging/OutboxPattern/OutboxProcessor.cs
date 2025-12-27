using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastructure.Messaging.OutboxPattern;

/// <summary>
/// Background service for processing outbox messages
/// </summary>
public class OutboxProcessor : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OutboxProcessor> _logger;
    private readonly TimeSpan _pollingInterval = TimeSpan.FromSeconds(5);
    private readonly int _batchSize = 10;

    public OutboxProcessor(
        IServiceProvider serviceProvider,
        ILogger<OutboxProcessor> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOutboxMessagesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing outbox messages");
            }

            await Task.Delay(_pollingInterval, stoppingToken);
        }
    }

    private async Task ProcessOutboxMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

        var messages = await context.Set<OutboxMessage>()
            .Where(m => m.Status == OutboxMessageStatus.Pending)
            .OrderBy(m => m.CreatedAt)
            .Take(_batchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                message.Status = OutboxMessageStatus.Processing;
                await context.SaveChangesAsync(cancellationToken);

                // Deserialize and publish event
                var eventType = Type.GetType(message.EventType);
                if (eventType != null)
                {
                    var eventData = JsonSerializer.Deserialize(message.EventData, eventType);
                    if (eventData != null)
                    {
                        // Use reflection to call PublishAsync with the correct type
                        var method = typeof(IEventBus).GetMethod(nameof(IEventBus.PublishAsync))!
                            .MakeGenericMethod(eventType);
                        await (Task)method.Invoke(eventBus, new[] { eventData, cancellationToken })!;
                    }
                }

                message.Status = OutboxMessageStatus.Processed;
                message.ProcessedAt = DateTime.UtcNow;
                await context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Processed outbox message {MessageId}", message.Id);
            }
            catch (Exception ex)
            {
                message.Status = OutboxMessageStatus.Failed;
                message.Error = ex.Message;
                message.RetryCount++;
                await context.SaveChangesAsync(cancellationToken);

                _logger.LogError(ex, "Failed to process outbox message {MessageId}", message.Id);
            }
        }
    }
}

