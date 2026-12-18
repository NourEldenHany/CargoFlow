using CargoFlow.Api.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Warehouses.ListWarehouses;

public sealed class ListWarehousesHandler(ApplicationDbContext db)
{
    public async Task<IReadOnlyList<WarehouseListItem>> HandleAsync(
        CancellationToken ct) =>
        await db.Warehouses
            .AsNoTracking()
            .OrderBy(w => w.Name)
            .Select(w => new WarehouseListItem(
                w.Id, w.Name, w.Code, w.City, w.IsActive))
            .ToListAsync(ct);
}
