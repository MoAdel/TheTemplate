using Application.Extensions;
using Application.Interfaces;
using Domain.Interfaces;
using Infrastructure.BackgroundJobs;
using Infrastructure.BackgroundJobs.Jobs;
using Infrastructure.Caching;
using Infrastructure.Identity;
using Infrastructure.Messaging;
using Infrastructure.Messaging.OutboxPattern;
using Infrastructure.Monitoring;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace Infrastructure.Extensions;

/// <summary>
/// Extension methods for registering infrastructure services
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Add Entity Framework Core
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Add Identity
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(IdentityDbContext).Assembly.FullName)));

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            // Password settings
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequiredLength = 8;

            // Lockout settings
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;

            // User settings
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddEntityFrameworkStores<IdentityDbContext>()
        .AddDefaultTokenProviders();

        // Add JWT Authentication
        var jwtSettings = configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is not configured");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                ClockSkew = TimeSpan.Zero
            };
        });

        // Register repositories
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<Domain.Interfaces.IUserRepository, UserRepository>();
        services.AddScoped<Infrastructure.Persistence.Repositories.IUserRepository, UserRepository>();

        // Register Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register infrastructure services
        services.AddScoped<IEmailService, EmailService>();

        // Register caching
        var useCaching = configuration.GetValue<bool>("Features:UseCaching", true);
        if (useCaching)
        {
            var cacheOptions = configuration.GetSection(CacheOptions.SectionName).Get<CacheOptions>() ?? new CacheOptions();
            services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.SectionName));

            if (cacheOptions.Provider.Equals("Redis", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(cacheOptions.RedisConnectionString))
            {
                // Register Redis
                services.AddSingleton<IConnectionMultiplexer>(sp =>
                {
                    return ConnectionMultiplexer.Connect(cacheOptions.RedisConnectionString);
                });
                services.AddSingleton<ICacheService, RedisCacheService>();
            }
            else
            {
                // Register in-memory cache
                services.AddMemoryCache();
                services.AddSingleton<ICacheService, MemoryCacheService>();
            }
        }

        // Register messaging/event bus
        var useMessaging = configuration.GetValue<bool>("Features:UseMessaging", false);
        if (useMessaging)
        {
            var messagingProvider = configuration.GetValue<string>("Messaging:Provider", "RabbitMQ");
            var exchangeName = configuration.GetValue<string>("Messaging:ExchangeName", "thetemplate.events");

            if (messagingProvider.Equals("RabbitMQ", StringComparison.OrdinalIgnoreCase))
            {
                var rabbitMqConnectionString = configuration.GetValue<string>("Messaging:RabbitMQ:ConnectionString");
                if (!string.IsNullOrEmpty(rabbitMqConnectionString))
                {
                    // Register RabbitMQ event bus as singleton (inner bus)
                    services.AddSingleton<RabbitMqEventBus>(sp =>
                    {
                        var logger = sp.GetRequiredService<ILogger<RabbitMqEventBus>>();
                        return new RabbitMqEventBus(rabbitMqConnectionString, exchangeName, logger);
                    });

                    // Register outbox pattern wrapper as the main IEventBus
                    services.AddScoped<IEventBus>(sp =>
                    {
                        var context = sp.GetRequiredService<ApplicationDbContext>();
                        var innerEventBus = sp.GetRequiredService<RabbitMqEventBus>();
                        var logger = sp.GetRequiredService<ILogger<OutboxEventBus>>();
                        return new OutboxEventBus(context, innerEventBus, logger);
                    });

                    // Register outbox processor background service
                    services.AddHostedService<OutboxProcessor>();
                }
            }
        }
        else
        {
            // Register a no-op event bus when messaging is disabled
            services.AddSingleton<IEventBus, NoOpEventBus>();
        }

        // Register background jobs (Hangfire)
        var useBackgroundJobs = configuration.GetValue<bool>("Features:UseBackgroundJobs", false);
        if (useBackgroundJobs)
        {
            services.AddHangfire(configuration);
            services.AddScoped<ProcessOutboxJob>();
            services.AddScoped<ScheduledTasks>();
        }

        // Register OpenTelemetry monitoring
        var useMonitoring = configuration.GetValue<bool>("Features:UseMonitoring", false);
        if (useMonitoring)
        {
            services.AddOpenTelemetry(configuration);
        }

        return services;
    }

    public static IApplicationBuilder UseInfrastructure(this IApplicationBuilder app, IConfiguration configuration)
    {
        // Configure Hangfire dashboard
        var useBackgroundJobs = configuration.GetValue<bool>("Features:UseBackgroundJobs", false);
        if (useBackgroundJobs)
        {
            app.UseHangfireDashboard(configuration);

            // Schedule recurring jobs
            RecurringJob.AddOrUpdate<ProcessOutboxJob>(
                "process-outbox",
                job => job.ExecuteAsync(default),
                Cron.MinuteInterval(5)); // Run every 5 minutes

            RecurringJob.AddOrUpdate<ScheduledTasks>(
                "daily-cleanup",
                job => job.DailyCleanupAsync(default),
                Cron.Daily()); // Run daily at midnight

            RecurringJob.AddOrUpdate<ScheduledTasks>(
                "hourly-task",
                job => job.HourlyTaskAsync(default),
                Cron.Hourly()); // Run every hour
        }

        return app;
    }
}

