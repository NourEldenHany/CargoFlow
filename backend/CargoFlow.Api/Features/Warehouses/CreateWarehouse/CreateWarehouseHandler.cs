using CargoFlow.Api.Common.Results;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Features.Warehouses.CreateWarehouse;

public sealed class CreateWarehouseHandler(
    ApplicationDbContext db,
    TimeProvider timeProvider)
{
    public async Task<Result<CreateWarehouseResponse>> HandleAsync(
        CreateWarehouseRequest request,
        CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var warehouse = new Warehouse
        {
            Name = request.Name.Trim(),
            Code = request.Code.ToUpperInvariant(),
            AddressLine = Clean(request.AddressLine),
            City = Clean(request.City),
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.Warehouses.Add(warehouse);

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 2601 or 2627 } sql
                  && sql.Message.Contains("IX_Warehouses_TenantId_Code"))
        {
            return WarehouseErrors.CodeTaken;
        }

        return new CreateWarehouseResponse(warehouse.Id);
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
