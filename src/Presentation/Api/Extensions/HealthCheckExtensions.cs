using Infrastructure.Caching;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace Presentation.Api.Extensions;

/// <summary>
/// Extension methods for health check configuration
/// </summary>
public static class HealthCheckExtensions
{
    public static IServiceCollection AddHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var healthChecks = services.AddHealthChecks();

        // Database health check
        healthChecks.AddDbContextCheck<ApplicationDbContext>(
            name: "database",
            failureStatus: HealthStatus.Unhealthy,
            tags: new[] { "db", "sql", "ready" });

        // Cache health check
        var useCaching = configuration.GetValue<bool>("Features:UseCaching", true);
        if (useCaching)
        {
            var cacheProvider = configuration.GetValue<string>("Cache:Provider", "Memory");
            if (cacheProvider.Equals("Redis", StringComparison.OrdinalIgnoreCase))
            {
                var redisConnectionString = configuration.GetValue<string>("Cache:Redis:ConnectionString");
                if (!string.IsNullOrEmpty(redisConnectionString))
                {
                    healthChecks.AddRedis(
                        redisConnectionString,
                        name: "redis",
                        failureStatus: HealthStatus.Degraded,
                        tags: new[] { "cache", "redis", "ready" });
                }
            }
            else
            {
                // Memory cache is always available
                healthChecks.AddCheck(
                    "memory-cache",
                    () => HealthCheckResult.Healthy("Memory cache is available"),
                    tags: new[] { "cache", "memory" });
            }
        }

        // Identity database health check
        healthChecks.AddDbContextCheck<Infrastructure.Identity.IdentityDbContext>(
            name: "identity-database",
            failureStatus: HealthStatus.Unhealthy,
            tags: new[] { "db", "sql", "identity", "ready" });

        return services;
    }

    public static IApplicationBuilder UseHealthChecks(this IApplicationBuilder app)
    {
        app.UseHealthChecks("/health", new HealthCheckOptions
        {
            ResponseWriter = async (context, report) =>
            {
                context.Response.ContentType = "application/json";
                var result = System.Text.Json.JsonSerializer.Serialize(new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Select(e => new
                    {
                        name = e.Key,
                        status = e.Value.Status.ToString(),
                        description = e.Value.Description,
                        exception = e.Value.Exception?.Message,
                        duration = e.Value.Duration.ToString()
                    }),
                    totalDuration = report.TotalDuration.ToString()
                });
                await context.Response.WriteAsync(result);
            }
        });

        app.UseHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready")
        });

        app.UseHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false // No checks for liveness, just returns 200
        });

        return app;
    }
}

