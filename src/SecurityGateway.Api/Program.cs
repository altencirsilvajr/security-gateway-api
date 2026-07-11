using System.Text;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SecurityGateway.Api;
using SecurityGateway.Application;
using SecurityGateway.Contracts;
using SecurityGateway.Domain;
using SecurityGateway.Infrastructure;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var gatewayOptions = builder.Configuration.GetSection(SecurityGatewayOptions.SectionName).Get<SecurityGatewayOptions>() ?? new SecurityGatewayOptions();
if (string.IsNullOrWhiteSpace(gatewayOptions.JwtSigningKey))
    throw new InvalidOperationException("SecurityGateway:JwtSigningKey must be supplied through User Secrets or environment variables.");
builder.Services.AddSingleton(gatewayOptions);
builder.Services.Configure<QuotaOptions>(builder.Configuration.GetSection(QuotaOptions.SectionName));
var quotaOptions = builder.Configuration.GetSection(QuotaOptions.SectionName).Get<QuotaOptions>() ?? new QuotaOptions();
builder.Services.AddSingleton(quotaOptions);
builder.Services.AddSingleton<ILocalTokenIssuer, LocalTokenIssuer>();
builder.Services.AddSingleton<IAuditLog, SafeAuditLog>();

if (quotaOptions.Provider.Equals("Memory", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddSingleton<IQuotaCounter, InMemoryQuotaCounter>();
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("Redis") ?? throw new InvalidOperationException("ConnectionStrings:Redis is required for Redis quota.");
    builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(connectionString));
    builder.Services.AddSingleton<IQuotaCounter, RedisQuotaCounter>();
    builder.Services.AddHealthChecks().AddCheck<RedisConnectionHealthCheck>("redis", tags: ["ready"]);
}
if (quotaOptions.Provider.Equals("Memory", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddHealthChecks();

builder.Services.AddProblemDetails();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true, ValidIssuer = gatewayOptions.Issuer,
            ValidateAudience = true, ValidAudience = gatewayOptions.Audience,
            ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(gatewayOptions.JwtSigningKey)),
            ValidateLifetime = true, ClockSkew = TimeSpan.Zero
        };
    })
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(ApiKeyAuthenticationDefaults.Scheme, _ => { });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("operations", policy => policy
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyAuthenticationDefaults.Scheme)
        .RequireAuthenticatedUser().AddRequirements(new ClientIdentityRequirement(), new ScopeRequirement(SecurityScopes.OperationsRead)));
    options.AddPolicy("administration", policy => policy
        .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme, ApiKeyAuthenticationDefaults.Scheme)
        .RequireAuthenticatedUser().AddRequirements(new ClientIdentityRequirement(), new ScopeRequirement(SecurityScopes.AdministrationRead)));
});
builder.Services.AddSingleton<IAuthorizationHandler, ScopeRequirementHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, ClientIdentityRequirementHandler>();
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, ProblemDetailsAuthorizationHandler>();

var app = builder.Build();
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).AllowAnonymous();
app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions { Predicate = registration => registration.Tags.Contains("ready") }).AllowAnonymous();

app.MapPost("/api/tokens", (TokenRequest request, ILocalTokenIssuer issuer) =>
{
    var profile = request.Profile.ToLowerInvariant() switch
    {
        "operator" => new TokenProfile("local-operator", [SecurityScopes.OperationsRead]),
        "administrator" => new TokenProfile("local-administrator", [SecurityScopes.OperationsRead, SecurityScopes.AdministrationRead]),
        _ => null
    };
    if (profile is null)
        return Results.Problem(statusCode: StatusCodes.Status400BadRequest, type: "https://security-gateway.local/problems/invalid-profile", title: "Unknown token profile");
    var issued = issuer.Issue(profile);
    return Results.Ok(new TokenResponse(issued.AccessToken, issued.ExpiresAt, profile.Scopes));
}).AllowAnonymous();

var operations = app.MapGroup("/api/operations").RequireAuthorization("operations").AddEndpointFilter<QuotaEndpointFilter>();
operations.MapGet("/status", (ClaimsPrincipal user) => Results.Ok(new OperationResponse("Operational access granted.", user.FindFirst("sub")?.Value ?? "unknown", user.FindFirst("client_id")?.Value ?? "unknown", DateTimeOffset.UtcNow)));

var administration = app.MapGroup("/api/administration").RequireAuthorization("administration").AddEndpointFilter<QuotaEndpointFilter>();
administration.MapGet("/audit", (IAuditLog auditLog) => Results.Ok(auditLog.ReadRecent().Select(entry => new AuditResponse(entry.OccurredAt, entry.CorrelationId, entry.ClientId, entry.Outcome, entry.Path, entry.StatusCode))));

app.Run();

public partial class Program { }
