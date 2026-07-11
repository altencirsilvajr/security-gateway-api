using SecurityGateway.Application;
using StackExchange.Redis;

namespace SecurityGateway.Infrastructure;

public sealed class RedisQuotaCounter(IConnectionMultiplexer redis, QuotaOptions options) : IQuotaCounter
{
    public async Task<QuotaDecision> IncrementAsync(string clientId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        var window = TimeSpan.FromSeconds(options.WindowSeconds);
        var bucket = now.ToUnixTimeSeconds() / options.WindowSeconds;
        var key = $"security-gateway:quota:{clientId}:{bucket}";
        var database = redis.GetDatabase();
        var count = await database.StringIncrementAsync(key);
        if (count == 1)
            await database.KeyExpireAsync(key, window);

        var resetsAt = DateTimeOffset.FromUnixTimeSeconds((bucket + 1) * options.WindowSeconds);
        return new QuotaDecision(count <= options.Limit, count, options.Limit, resetsAt);
    }
}

public sealed class InMemoryQuotaCounter(QuotaOptions options) : IQuotaCounter
{
    private readonly Dictionary<string, (long Count, DateTimeOffset Reset)> _counts = new();
    private readonly Lock _lock = new();

    public Task<QuotaDecision> IncrementAsync(string clientId, CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            var now = DateTimeOffset.UtcNow;
            var current = _counts.GetValueOrDefault(clientId);
            if (current.Reset <= now) current = (0, now.AddSeconds(options.WindowSeconds));
            current.Count++;
            _counts[clientId] = current;
            return Task.FromResult(new QuotaDecision(current.Count <= options.Limit, current.Count, options.Limit, current.Reset));
        }
    }
}

public sealed class QuotaOptions
{
    public const string SectionName = "Quota";
    public string Provider { get; init; } = "Redis";
    public int Limit { get; init; } = 3;
    public int WindowSeconds { get; init; } = 60;
}
