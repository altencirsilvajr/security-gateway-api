using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace SecurityGateway.Infrastructure;

public sealed class RedisConnectionHealthCheck(IConnectionMultiplexer redis) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            await redis.GetDatabase().PingAsync();
            return HealthCheckResult.Healthy("Redis quota store is reachable.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("Redis quota store is unavailable.", exception);
        }
    }
}
