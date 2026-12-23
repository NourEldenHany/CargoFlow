using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Platform.Tenants.ListTenants;

public sealed class ListTenantsHandler(ApplicationDbContext db)
{
    public async Task<IReadOnlyList<TenantListItem>> HandleAsync(CancellationToken ct) =>
        await db.Tenants
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAtUtc)
            .Select(t => new TenantListItem(
                t.Id,
                t.Name,
                t.Slug,
                t.Users
                    .Where(u => u.TenantRole == TenantRole.CompanyOwner)
                    .Select(u => u.DisplayName)
                    .FirstOrDefault(),
                t.Users.Count,
                t.Status))
            .ToListAsync(ct);
}
