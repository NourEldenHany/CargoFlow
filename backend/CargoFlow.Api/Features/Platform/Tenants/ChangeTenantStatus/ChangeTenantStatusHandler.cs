using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Platform.Tenants.ChangeTenantStatus;

public sealed class ChangeTenantStatusHandler(ApplicationDbContext db, TimeProvider timeProvider)
{
    public Task<Result> SuspendAsync(Guid id, CancellationToken ct) =>
        ChangeAsync(id, TenantStatus.Active, TenantStatus.Suspended, ct);

    public Task<Result> ReactivateAsync(Guid id, CancellationToken ct) =>
        ChangeAsync(id, TenantStatus.Suspended, TenantStatus.Active, ct);

    private async Task<Result> ChangeAsync(
        Guid id, TenantStatus from, TenantStatus to, CancellationToken ct)
    {
        var tenant = await db.Tenants.SingleOrDefaultAsync(t => t.Id == id, ct);

        if (tenant is null)
            return TenantErrors.NotFound;

        if (tenant.Status != from)
            return TenantErrors.InvalidStatusChange;

        tenant.Status = to;
        tenant.UpdatedAtUtc = timeProvider.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(ct);

        return Result.Success();
    }
}
