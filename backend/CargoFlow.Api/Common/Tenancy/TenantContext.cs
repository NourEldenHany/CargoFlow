namespace CargoFlow.Api.Common.Tenancy;

public sealed class TenantContext(IHttpContextAccessor accessor) : ITenantContext
{
    public Guid? TenantId =>
        Guid.TryParse(
            accessor.HttpContext?.User.FindFirst("tenant_id")?.Value,
            out var id)
            ? id
            : null;
}
