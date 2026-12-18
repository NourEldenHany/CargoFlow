using System.ComponentModel.DataAnnotations;

namespace CargoFlow.Api.Features.Warehouses.CreateWarehouse;

public sealed record CreateWarehouseRequest(
    [Required, StringLength(150, MinimumLength = 2)]
    string Name,

    [Required, RegularExpression("^[A-Za-z0-9-]{2,30}$")]
    string Code,

    [StringLength(300)]
    string? AddressLine,

    [StringLength(100)]
    string? City);
