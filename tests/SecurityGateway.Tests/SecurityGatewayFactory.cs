using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace SecurityGateway.Tests;

public sealed class SecurityGatewayFactory : WebApplicationFactory<Program>
{
    public SecurityGatewayFactory()
    {
        // Program binds options before WebApplicationFactory's host customization is applied.
        Environment.SetEnvironmentVariable("SecurityGateway__JwtSigningKey", "integration-test-signing-key-with-at-least-32-characters");
        Environment.SetEnvironmentVariable("SecurityGateway__Issuer", "security-gateway-lab");
        Environment.SetEnvironmentVariable("SecurityGateway__Audience", "security-gateway-lab-clients");
        Environment.SetEnvironmentVariable("SecurityGateway__ApiKeys__0__ClientId", "integration-client");
        Environment.SetEnvironmentVariable("SecurityGateway__ApiKeys__0__Key", "integration-api-key");
        Environment.SetEnvironmentVariable("Quota__Provider", "Memory");
        Environment.SetEnvironmentVariable("Quota__Limit", "3");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}
