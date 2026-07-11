using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using SecurityGateway.Application;

namespace SecurityGateway.Api;

public sealed class ProblemDetailsAuthorizationHandler(IAuditLog auditLog) : IAuthorizationMiddlewareResultHandler
{
    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Succeeded)
        {
            await next(context);
            return;
        }

        // A valid JWT without a valid API-key identity is an authentication failure (401),
        // whereas a caller carrying both identities but lacking scope is authorization (403).
        var forbidden = authorizeResult.Forbidden && context.User.HasClaim("client_id", value: context.User.FindFirst("client_id")?.Value ?? string.Empty);
        var status = forbidden ? StatusCodes.Status403Forbidden : StatusCodes.Status401Unauthorized;
        var outcome = forbidden ? "forbidden" : "unauthenticated";
        var clientId = context.User.FindFirst("client_id")?.Value ?? "unknown";
        await auditLog.RecordBlockedAttemptAsync(new AuditEntry(DateTimeOffset.UtcNow, context.TraceIdentifier, clientId, outcome, context.Request.Path, status), context.RequestAborted);
        await Results.Problem(
            statusCode: status,
            type: forbidden ? "https://security-gateway.local/problems/forbidden" : "https://security-gateway.local/problems/unauthorized",
            title: forbidden ? "Forbidden" : "Unauthorized",
            detail: forbidden ? "The authenticated caller does not satisfy the required scope." : "A valid JWT and API key are required.",
            extensions: new Dictionary<string, object?> { ["correlationId"] = context.TraceIdentifier }).ExecuteAsync(context);
    }
}
