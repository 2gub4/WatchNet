using System.Threading.RateLimiting;

namespace WatchNet.Shared;

public static class RateLimiterExtensions
{
    public static void AddRateLimitting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(
                httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.User.Identity?.Name ?? 
                            httpContext.Connection.RemoteIpAddress?.ToString() ?? 
                            "anonymous",
                        factory: partition => new FixedWindowRateLimiterOptions
                        {
                            AutoReplenishment = true,
                            PermitLimit = 100,
                            QueueLimit = 0,
                            Window = TimeSpan.FromMinutes(1),
                        }
                    )
            );

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });
    }
}
