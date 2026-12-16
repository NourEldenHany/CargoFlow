using CargoFlow.Api.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Auth.LogoutAll;

public sealed class LogoutAllHandler(
    ApplicationDbContext db,
    TimeProvider timeProvider)
{
    public async Task HandleAsync(Guid userId, CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        await db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAtUtc == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.RevokedAtUtc, now), ct);
    }
}
