namespace Infrastructure.Caching;

/// <summary>
/// Configuration options for caching
/// </summary>
public class CacheOptions
{
    public const string SectionName = "Cache";

    /// <summary>
    /// Cache provider: "Redis" or "Memory"
    /// </summary>
    public string Provider { get; set; } = "Memory";

    /// <summary>
    /// Default TTL in seconds
    /// </summary>
    public int DefaultTtl { get; set; } = 3600;

    /// <summary>
    /// Redis connection string
    /// </summary>
    public string? RedisConnectionString { get; set; }

    /// <summary>
    /// Redis instance name for key prefixing
    /// </summary>
    public string? RedisInstanceName { get; set; }
}

