namespace SecurityGateway.Application;

public sealed record TokenProfile(string Subject, IReadOnlyCollection<string> Scopes);
public sealed record IssuedToken(string AccessToken, DateTimeOffset ExpiresAt, IReadOnlyCollection<string> Scopes);
public sealed record QuotaDecision(bool Allowed, long CurrentCount, long Limit, DateTimeOffset ResetsAt);
public sealed record AuditEntry(DateTimeOffset OccurredAt, string CorrelationId, string ClientId, string Outcome, string Path, int StatusCode);

public interface ILocalTokenIssuer
{
    IssuedToken Issue(TokenProfile profile);
}

public interface IQuotaCounter
{
    Task<QuotaDecision> IncrementAsync(string clientId, CancellationToken cancellationToken);
}

public interface IAuditLog
{
    Task RecordBlockedAttemptAsync(AuditEntry entry, CancellationToken cancellationToken);
    IReadOnlyCollection<AuditEntry> ReadRecent();
}
