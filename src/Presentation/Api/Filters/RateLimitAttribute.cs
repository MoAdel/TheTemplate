using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Presentation.Api.Filters;

/// <summary>
/// Action filter attribute for applying rate limits to specific endpoints
/// This can be used in addition to the global rate limiting middleware
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class RateLimitAttribute : Attribute, IAsyncActionFilter
{
    private readonly int _limit;
    private readonly int _windowSeconds;

    public RateLimitAttribute(int limit, int windowSeconds = 60)
    {
        _limit = limit;
        _windowSeconds = windowSeconds;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // The global rate limiting middleware handles this
        // This attribute is for documentation and future extensibility
        await next();
    }
}

