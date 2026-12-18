namespace CargoFlow.Api.Features.Warehouses.ListWarehouses;

public sealed record WarehouseListItem(
    Guid Id,
    string Name,
    string Code,
    string? City,
    bool IsActive);
