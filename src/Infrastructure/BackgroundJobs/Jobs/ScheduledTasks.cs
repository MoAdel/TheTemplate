using Hangfire;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundJobs.Jobs;

/// <summary>
/// Scheduled background jobs
/// </summary>
public class ScheduledTasks
{
    private readonly ILogger<ScheduledTasks> _logger;

    public ScheduledTasks(ILogger<ScheduledTasks> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Example scheduled job that runs daily
    /// </summary>
    [AutomaticRetry(Attempts = 3)]
    public async Task DailyCleanupAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Running daily cleanup job");
        
        // Add your cleanup logic here
        await Task.CompletedTask;
        
        _logger.LogInformation("Daily cleanup job completed");
    }

    /// <summary>
    /// Example scheduled job that runs hourly
    /// </summary>
    [AutomaticRetry(Attempts = 3)]
    public async Task HourlyTaskAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Running hourly task");
        
        // Add your hourly logic here
        await Task.CompletedTask;
        
        _logger.LogInformation("Hourly task completed");
    }
}

