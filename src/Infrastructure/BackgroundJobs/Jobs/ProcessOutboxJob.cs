using Hangfire;
using Infrastructure.Messaging;
using Infrastructure.Messaging.OutboxPattern;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastructure.BackgroundJobs.Jobs;

/// <summary>
/// Hangfire job for processing outbox messages
/// This is an alternative to the OutboxProcessor background service
/// </summary>
public class ProcessOutboxJob
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ProcessOutboxJob> _logger;
    private const int BatchSize = 10;

    public ProcessOutboxJob(
        IServiceProvider serviceProvider,
        ILogger<ProcessOutboxJob> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    [AutomaticRetry(Attempts = 3)]
    public async Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

        var messages = await context.Set<OutboxMessage>()
            .Where(m => m.Status == OutboxMessageStatus.Pending)
            .OrderBy(m => m.CreatedAt)
            .Take(BatchSize)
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
                throw; // Re-throw to trigger Hangfire retry
            }
        }
    }
}

