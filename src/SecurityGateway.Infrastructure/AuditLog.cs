using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using SecurityGateway.Application;

namespace SecurityGateway.Infrastructure;

public sealed class SafeAuditLog(ILogger<SafeAuditLog> logger) : IAuditLog
{
    private readonly ConcurrentQueue<AuditEntry> _entries = new();

    public Task RecordBlockedAttemptAsync(AuditEntry entry, CancellationToken cancellationToken)
    {
        _entries.Enqueue(entry);
        while (_entries.Count > 100 && _entries.TryDequeue(out _)) { }
        logger.LogWarning("Blocked security request {Outcome} for client {ClientId} at {Path}; correlation {CorrelationId}; status {StatusCode}",
            entry.Outcome, entry.ClientId, entry.Path, entry.CorrelationId, entry.StatusCode);
        return Task.CompletedTask;
    }

    public IReadOnlyCollection<AuditEntry> ReadRecent() => _entries.Reverse().ToArray();
}
