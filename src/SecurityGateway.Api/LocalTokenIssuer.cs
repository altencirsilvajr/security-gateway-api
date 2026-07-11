using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using SecurityGateway.Application;

namespace SecurityGateway.Api;

public sealed class LocalTokenIssuer(SecurityGatewayOptions options) : ILocalTokenIssuer
{
    public IssuedToken Issue(TokenProfile profile)
    {
        if (string.IsNullOrWhiteSpace(options.JwtSigningKey))
            throw new InvalidOperationException("SecurityGateway:JwtSigningKey must be supplied through User Secrets or environment variables.");
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(options.TokenLifetimeMinutes);
        var claims = new List<Claim> { new(JwtRegisteredClaimNames.Sub, profile.Subject) };
        claims.AddRange(profile.Scopes.Select(scope => new Claim("scope", scope)));
        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.JwtSigningKey)), SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(options.Issuer, options.Audience, claims, now.UtcDateTime, expiresAt.UtcDateTime, credentials);
        return new IssuedToken(new JwtSecurityTokenHandler().WriteToken(jwt), expiresAt, profile.Scopes);
    }
}
