namespace CargoFlow.Api.Features.Platform.Tenants.CreateTenant
{
    public sealed record CreateTenantResponse(Guid TenantId, Guid OwnerUserId);
}
