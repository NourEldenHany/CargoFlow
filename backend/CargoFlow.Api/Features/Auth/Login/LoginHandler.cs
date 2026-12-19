using CargoFlow.Api.Common;
using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Auth.Login;

// The refresh token travels separately so the controller can put it in a cookie
public sealed record LoginResult(
    LoginResponse Response,
    IssuedRefreshToken RefreshToken);

public sealed class LoginHandler(
    ApplicationDbContext db,
    IPasswordHasher<User> passwordHasher,
    TokenService tokenService,
    TimeProvider timeProvider)
{
    public async Task<Result<LoginResult>> HandleAsync(
        LoginRequest request,
        CancellationToken ct)
    {
        var normalizedEmail = EmailNormalizer.Normalize(request.Email);

        var user = await db.Users
            .Include(u => u.Tenant)
            .SingleOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct);

        if (user is null)
        {
            // Same hashing cost so response time does not reveal whether the email exists
            passwordHasher.HashPassword(new User(), request.Password);
            return AuthErrors.InvalidCredentials;
        }

        var verification = passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, request.Password);

        if (verification == PasswordVerificationResult.Failed)
            return AuthErrors.InvalidCredentials;

        if (user.Status != UserStatus.Active
            || (user.Tenant is not null && user.Tenant.Status != TenantStatus.Active))
            return AuthErrors.AccountInactive;

        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
            user.UpdatedAtUtc = now;
        }

        var accessToken = tokenService.CreateAccessToken(user, now);
        var refreshToken = tokenService.CreateRefreshToken(now);

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshToken.Hash,
            TokenFamilyId = Guid.NewGuid(),
            CreatedAtUtc = now,
            ExpiresAtUtc = refreshToken.ExpiresAtUtc
        });

        await db.SaveChangesAsync(ct);

        return new LoginResult(
            new LoginResponse(accessToken.Value, accessToken.ExpiresAtUtc),
            new IssuedRefreshToken(refreshToken.Value, refreshToken.ExpiresAtUtc));
    }
}