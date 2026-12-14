using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CargoFlow.Api.Common.Auth;

public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);

public sealed record GeneratedRefreshToken(
    string Value, byte[] Hash, DateTime ExpiresAtUtc);

public sealed class TokenService(IOptions<JwtOptions> options)
{
    private readonly JwtOptions _jwt = options.Value;

    public AccessToken CreateAccessToken(User user, DateTime nowUtc)
    {
        var expires = nowUtc.AddMinutes(_jwt.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("account_type", user.AccountType.ToString()),
            new("role", user.TenantRole?.ToString() ?? user.AccountType.ToString())
        };

        if (user.TenantId is { } tenantId)
            claims.Add(new Claim("tenant_id", tenantId.ToString()));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            NotBefore = nowUtc,
            Expires = expires,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey)),
                SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(
            new JsonWebTokenHandler().CreateToken(descriptor), expires);
    }

    public GeneratedRefreshToken CreateRefreshToken(DateTime nowUtc)
    {
        var value = WebEncoders.Base64UrlEncode(
            RandomNumberGenerator.GetBytes(32));

        return new GeneratedRefreshToken(
            value, HashRefreshToken(value), nowUtc.AddDays(_jwt.RefreshTokenDays));
    }

    public static byte[] HashRefreshToken(string value) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(value));
}
