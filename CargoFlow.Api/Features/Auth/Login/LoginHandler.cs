using CargoFlow.Api.Common;
using CargoFlow.Api.Common.Auth;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Auth.Login;

public enum LoginOutcome
{
    Success,
    InvalidCredentials,
    AccountInactive
}

public sealed record LoginResult(
    LoginOutcome Outcome,
    LoginResponse? Response = null);

public sealed class LoginHandler(
    ApplicationDbContext db,
    IPasswordHasher<User> passwordHasher,
    TokenService tokenService,
    TimeProvider timeProvider)
{
    public async Task<LoginResult> HandleAsync(
        LoginRequest request,
        CancellationToken ct)
    {
        var normalizedEmail = EmailNormalizer.Normalize(request.Email);

        var user = await db.Users
            .Include(u => u.Tenant)
            .SingleOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, ct);

        if (user is null)
        {
            // Keep the unknown-email path close to the password verification cost.
            passwordHasher.HashPassword(new User(), request.Password);
            return new(LoginOutcome.InvalidCredentials);
        }

        var verification = passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, request.Password);

        if (verification == PasswordVerificationResult.Failed)
            return new(LoginOutcome.InvalidCredentials);

        if (user.Status != UserStatus.Active
            || (user.Tenant is not null && user.Tenant.Status != TenantStatus.Active))
            return new(LoginOutcome.AccountInactive);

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

        return new(LoginOutcome.Success, new LoginResponse(
            accessToken.Value,
            accessToken.ExpiresAtUtc,
            refreshToken.Value,
            refreshToken.ExpiresAtUtc));
    }
}
