namespace CargoFlow.Api.Common.Tenancy;

public interface ITenantContext
{
    Guid? TenantId { get; }
}
