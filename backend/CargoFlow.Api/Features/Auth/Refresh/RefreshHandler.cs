using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Auth.Refresh;

// The refresh token travels separately so the controller can put it in a cookie
public sealed record RefreshResult(
    RefreshResponse Response,
    IssuedRefreshToken RefreshToken);

public sealed class RefreshHandler(
    ApplicationDbContext db,
    TokenService tokenService,
    TimeProvider timeProvider)
{
    public async Task<Result<RefreshResult>> HandleAsync(
        string refreshToken,
        CancellationToken ct)
    {
        var hash = TokenService.HashRefreshToken(refreshToken);

        var token = await db.RefreshTokens
            .AsNoTracking()
            .Include(t => t.User)
                .ThenInclude(u => u.Tenant)
            .SingleOrDefaultAsync(t => t.TokenHash == hash, ct);

        if (token is null)
            return AuthErrors.InvalidRefreshToken;

        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (token.RevokedAtUtc is not null)
        {
            // A rotated token was presented again - possible theft
            if (token.ReplacedByTokenId is not null)
                await RevokeFamilyAsync(token.TokenFamilyId, now, ct);

            return AuthErrors.InvalidRefreshToken;
        }

        if (token.ExpiresAtUtc <= now)
            return AuthErrors.InvalidRefreshToken;

        var user = token.User;

        if (user.Status != UserStatus.Active
            || (user.Tenant is not null && user.Tenant.Status != TenantStatus.Active))
            return AuthErrors.AccountInactive;

        var newRefresh = tokenService.CreateRefreshToken(now);

        var newToken = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newRefresh.Hash,
            TokenFamilyId = token.TokenFamilyId,
            CreatedAtUtc = now,
            ExpiresAtUtc = newRefresh.ExpiresAtUtc
        };

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        db.RefreshTokens.Add(newToken);
        await db.SaveChangesAsync(ct);

        // Atomic update: succeeds only if the token is still not revoked
        var rotated = await db.RefreshTokens
            .Where(t => t.Id == token.Id && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.RevokedAtUtc, now)
                .SetProperty(t => t.ReplacedByTokenId, newToken.Id), ct);

        if (rotated == 0)
        {
            // A concurrent request already used this token
            await tx.RollbackAsync(ct);
            await RevokeFamilyAsync(token.TokenFamilyId, now, ct);
            return AuthErrors.InvalidRefreshToken;
        }

        await tx.CommitAsync(ct);

        var accessToken = tokenService.CreateAccessToken(user, now);

        return new RefreshResult(
            new RefreshResponse(accessToken.Value, accessToken.ExpiresAtUtc),
            new IssuedRefreshToken(newRefresh.Value, newRefresh.ExpiresAtUtc));
    }

    private Task<int> RevokeFamilyAsync(
        Guid familyId, DateTime now, CancellationToken ct) =>
        db.RefreshTokens
            .Where(t => t.TokenFamilyId == familyId && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAtUtc, now), ct);
}