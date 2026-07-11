namespace SecurityGateway.Contracts;

public sealed record TokenRequest(string Profile);
public sealed record TokenResponse(string AccessToken, DateTimeOffset ExpiresAt, IReadOnlyCollection<string> Scopes);
public sealed record OperationResponse(string Message, string Subject, string ClientId, DateTimeOffset At);
public sealed record AuditResponse(DateTimeOffset OccurredAt, string CorrelationId, string ClientId, string Outcome, string Path, int StatusCode);
