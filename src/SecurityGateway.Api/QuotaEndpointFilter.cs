using SecurityGateway.Application;

namespace SecurityGateway.Api;

public sealed class QuotaEndpointFilter(IQuotaCounter counter, IAuditLog auditLog) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var clientId = http.User.FindFirst("client_id")?.Value ?? "unknown";
        var quota = await counter.IncrementAsync(clientId, http.RequestAborted);
        http.Response.Headers["X-Quota-Limit"] = quota.Limit.ToString();
        http.Response.Headers["X-Quota-Remaining"] = Math.Max(0, quota.Limit - quota.CurrentCount).ToString();
        http.Response.Headers["X-Quota-Reset"] = quota.ResetsAt.ToString("O");
        if (quota.Allowed) return await next(context);

        await auditLog.RecordBlockedAttemptAsync(new AuditEntry(DateTimeOffset.UtcNow, http.TraceIdentifier, clientId, "quota-exceeded", http.Request.Path, StatusCodes.Status429TooManyRequests), http.RequestAborted);
        return Results.Problem(
            statusCode: StatusCodes.Status429TooManyRequests,
            type: "https://security-gateway.local/problems/quota-exceeded",
            title: "Quota exceeded",
            detail: $"Client '{clientId}' exceeded {quota.Limit} calls in the current window.",
            extensions: new Dictionary<string, object?> { ["correlationId"] = http.TraceIdentifier, ["resetsAt"] = quota.ResetsAt });
    }
}
