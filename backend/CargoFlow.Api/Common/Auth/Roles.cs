using CargoFlow.Api.Persistence.Entities;

namespace CargoFlow.Api.Common.Auth;

public static class Roles
{
    public const string Owner = nameof(TenantRole.CompanyOwner);

    public const string Managers =
        nameof(TenantRole.CompanyOwner) + "," + nameof(TenantRole.OperationsManager);

    public const string WarehouseAccess =
        Managers + "," + nameof(TenantRole.WarehouseStaff);
}
