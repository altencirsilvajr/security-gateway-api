namespace SecurityGateway.Api;

public sealed class SecurityGatewayOptions
{
    public const string SectionName = "SecurityGateway";
    public string JwtSigningKey { get; init; } = string.Empty;
    public string Issuer { get; init; } = "security-gateway-lab";
    public string Audience { get; init; } = "security-gateway-lab-clients";
    public int TokenLifetimeMinutes { get; init; } = 10;
    public List<ApiKeyRegistration> ApiKeys { get; init; } = [];
}

public sealed class ApiKeyRegistration
{
    public string ClientId { get; init; } = string.Empty;
    public string Key { get; init; } = string.Empty;
}
