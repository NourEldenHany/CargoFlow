using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Auth.Logout;

public sealed class LogoutHandler(
    ApplicationDbContext db,
    TimeProvider timeProvider)
{
    public async Task HandleAsync(
        string refreshToken,
        CancellationToken ct)
    {
        var hash = TokenService.HashRefreshToken(refreshToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        // Idempotent: unknown or already revoked tokens are silently ignored
        await db.RefreshTokens
            .Where(t => t.TokenHash == hash && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.RevokedAtUtc, now), ct);
    }
}