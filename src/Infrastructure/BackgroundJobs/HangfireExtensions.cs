using Hangfire;
using Hangfire.SqlServer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.BackgroundJobs;

/// <summary>
/// Extension methods for registering Hangfire
/// </summary>
public static class HangfireExtensions
{
    public static IServiceCollection AddHangfire(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddHangfire(config =>
        {
            config
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
                {
                    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true
                });
        });

        services.AddHangfireServer(options =>
        {
            options.WorkerCount = configuration.GetValue<int>("Hangfire:WorkerCount", Environment.ProcessorCount * 5);
        });

        return services;
    }

    public static IApplicationBuilder UseHangfireDashboard(this IApplicationBuilder app, IConfiguration configuration)
    {
        var dashboardPath = configuration.GetValue<string>("Hangfire:DashboardPath", "/hangfire");
        var allowedRoles = configuration.GetSection("Hangfire:AllowedRoles").Get<string[]>() ?? Array.Empty<string>();

        var options = new DashboardOptions
        {
            Authorization = allowedRoles.Length > 0
                ? new[] { new HangfireAuthorizationFilter(allowedRoles) }
                : Array.Empty<IDashboardAuthorizationFilter>()
        };

        app.UseHangfireDashboard(dashboardPath, options);

        return app;
    }
}

/// <summary>
/// Simple authorization filter for Hangfire dashboard
/// </summary>
public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    private readonly string[] _allowedRoles;

    public HangfireAuthorizationFilter(string[] allowedRoles)
    {
        _allowedRoles = allowedRoles;
    }

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        if (httpContext?.User?.Identity?.IsAuthenticated != true)
        {
            return false;
        }

        return _allowedRoles.Length == 0 || _allowedRoles.Any(role => httpContext.User.IsInRole(role));
    }
}

