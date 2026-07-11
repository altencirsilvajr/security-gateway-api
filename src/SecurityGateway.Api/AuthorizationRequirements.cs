using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace SecurityGateway.Api;

public sealed record ScopeRequirement(string RequiredScope) : IAuthorizationRequirement;

public sealed class ScopeRequirementHandler : AuthorizationHandler<ScopeRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ScopeRequirement requirement)
    {
        if (context.User.Claims.Any(claim => claim.Type == "scope" && claim.Value == requirement.RequiredScope))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}

public sealed class ClientIdentityRequirement : IAuthorizationRequirement;

public sealed class ClientIdentityRequirementHandler : AuthorizationHandler<ClientIdentityRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ClientIdentityRequirement requirement)
    {
        if (context.User.Identities.Any(identity => identity.AuthenticationType == ApiKeyAuthenticationDefaults.Scheme) &&
            context.User.HasClaim("client_id", value: context.User.FindFirstValue("client_id") ?? string.Empty))
            context.Succeed(requirement);
        return Task.CompletedTask;
    }
}
