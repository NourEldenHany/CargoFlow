using CargoFlow.Api.Common.Tenancy;
using CargoFlow.Api.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Users.ListUsers;

public sealed class ListUsersHandler(
    ApplicationDbContext db,
    ITenantContext tenantContext)
{
    public async Task<IReadOnlyList<UserListItem>> HandleAsync(
        CancellationToken ct)
    {
        // Users have no global filter, so the tenant check is explicit here.
        // Guard against a null tenant matching platform admins.
        if (tenantContext.TenantId is not { } tenantId)
            return [];

        return await db.Users
            .AsNoTracking()
            .Where(u => u.TenantId == tenantId)
            .OrderBy(u => u.DisplayName)
            .Select(u => new UserListItem(
                u.Id, u.DisplayName, u.Email, u.TenantRole, u.Status))
            .ToListAsync(ct);
    }
}
