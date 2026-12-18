using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Auth.ChangePassword;

public sealed class ChangePasswordHandler(
    ApplicationDbContext db,
    IPasswordHasher<User> passwordHasher,
    TimeProvider timeProvider)
{
    public async Task<Result> HandleAsync(
        Guid userId,
        ChangePasswordRequest request,
        CancellationToken ct)
    {
        var user = await db.Users
            .SingleOrDefaultAsync(u => u.Id == userId, ct);

        if (user is null || user.Status != UserStatus.Active)
            return AuthErrors.AccountInactive;

        var verification = passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, request.CurrentPassword);

        if (verification == PasswordVerificationResult.Failed)
            return AuthErrors.InvalidCurrentPassword;

        if (request.NewPassword == request.CurrentPassword)
            return AuthErrors.PasswordUnchanged;

        var now = timeProvider.GetUtcNow().UtcDateTime;

        user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
        user.UpdatedAtUtc = now;

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        await db.SaveChangesAsync(ct);

        // Revoke every session, including the current one.
        await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.RevokedAtUtc, now), ct);

        await tx.CommitAsync(ct);

        return Result.Success();
    }
}
