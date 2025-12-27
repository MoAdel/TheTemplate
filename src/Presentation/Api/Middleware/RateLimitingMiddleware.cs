using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Presentation.Api.Middleware;

/// <summary>
/// Rate limiting middleware using token bucket algorithm
/// </summary>
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;
    private readonly RateLimitingOptions _options;
    private readonly IMemoryCache _cache;

    public RateLimitingMiddleware(
        RequestDelegate next,
        ILogger<RateLimitingMiddleware> logger,
        RateLimitingOptions options,
        IMemoryCache cache)
    {
        _next = next;
        _logger = logger;
        _options = options;
        _cache = cache;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Check if rate limiting is enabled
        if (!_options.Enabled)
        {
            await _next(context);
            return;
        }

        var endpoint = context.Request.Path.Value ?? string.Empty;
        var clientId = GetClientId(context);

        // Check per-endpoint limits
        var endpointLimit = _options.EndpointLimits
            .FirstOrDefault(e => endpoint.StartsWith(e.Path, StringComparison.OrdinalIgnoreCase));

        var limit = endpointLimit?.Limit ?? _options.DefaultLimit;
        var window = endpointLimit?.Window ?? _options.DefaultWindow;

        var key = $"ratelimit:{clientId}:{endpoint}";

        if (!await CheckRateLimitAsync(key, limit, window))
        {
            _logger.LogWarning(
                "Rate limit exceeded for client {ClientId} on endpoint {Endpoint}",
                clientId,
                endpoint);

            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.ContentType = "application/json";
            context.Response.Headers.Add("Retry-After", window.TotalSeconds.ToString());

            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new
            {
                error = "Rate limit exceeded",
                retryAfter = window.TotalSeconds
            }));

            return;
        }

        // Add rate limit headers
        var remaining = await GetRemainingTokensAsync(key, limit, window);
        context.Response.Headers.Add("X-RateLimit-Limit", limit.ToString());
        context.Response.Headers.Add("X-RateLimit-Remaining", remaining.ToString());
        context.Response.Headers.Add("X-RateLimit-Reset", GetResetTime(window).ToString());

        await _next(context);
    }

    private string GetClientId(HttpContext context)
    {
        // Try to get user ID if authenticated
        var userId = context.User?.Identity?.Name;
        if (!string.IsNullOrEmpty(userId))
        {
            return $"user:{userId}";
        }

        // Fall back to IP address
        return $"ip:{context.Connection.RemoteIpAddress}";
    }

    private async Task<bool> CheckRateLimitAsync(string key, int limit, TimeSpan window)
    {
        var bucket = _cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = window;
            return new TokenBucket
            {
                Tokens = limit,
                LastRefill = DateTime.UtcNow
            };
        });

        if (bucket == null)
        {
            return false;
        }

        // Refill tokens based on time passed
        var now = DateTime.UtcNow;
        var timePassed = now - bucket.LastRefill;
        var tokensToAdd = (int)(timePassed.TotalSeconds * (limit / window.TotalSeconds));

        if (tokensToAdd > 0)
        {
            bucket.Tokens = Math.Min(limit, bucket.Tokens + tokensToAdd);
            bucket.LastRefill = now;
        }

        // Check if we have tokens available
        if (bucket.Tokens > 0)
        {
            bucket.Tokens--;
            _cache.Set(key, bucket, window);
            return true;
        }

        return false;
    }

    private async Task<int> GetRemainingTokensAsync(string key, int limit, TimeSpan window)
    {
        var bucket = _cache.Get<TokenBucket>(key);
        if (bucket == null)
        {
            return limit;
        }

        // Refill tokens
        var now = DateTime.UtcNow;
        var timePassed = now - bucket.LastRefill;
        var tokensToAdd = (int)(timePassed.TotalSeconds * (limit / window.TotalSeconds));

        if (tokensToAdd > 0)
        {
            bucket.Tokens = Math.Min(limit, bucket.Tokens + tokensToAdd);
            bucket.LastRefill = now;
        }

        return Math.Max(0, bucket.Tokens);
    }

    private long GetResetTime(TimeSpan window)
    {
        return DateTimeOffset.UtcNow.Add(window).ToUnixTimeSeconds();
    }

    private class TokenBucket
    {
        public int Tokens { get; set; }
        public DateTime LastRefill { get; set; }
    }
}

/// <summary>
/// Rate limiting configuration options
/// </summary>
public class RateLimitingOptions
{
    public bool Enabled { get; set; } = true;
    public int DefaultLimit { get; set; } = 100;
    public TimeSpan DefaultWindow { get; set; } = TimeSpan.FromMinutes(1);
    public List<EndpointLimit> EndpointLimits { get; set; } = new();
}

/// <summary>
/// Per-endpoint rate limit configuration
/// </summary>
public class EndpointLimit
{
    public string Path { get; set; } = string.Empty;
    public int Limit { get; set; }
    public TimeSpan Window { get; set; }
}

