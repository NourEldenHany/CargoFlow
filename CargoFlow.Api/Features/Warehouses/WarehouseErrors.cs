using CargoFlow.Api.Common.Results;

namespace CargoFlow.Api.Features.Warehouses;

public static class WarehouseErrors
{
    public static readonly Error CodeTaken = new(
        "Warehouses.CodeTaken",
        "Warehouse code is already used in this company.",
        ErrorType.Conflict);
}
