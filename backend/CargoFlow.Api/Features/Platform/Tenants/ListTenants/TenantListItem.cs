using CargoFlow.Api.Persistence.Entities;

namespace CargoFlow.Api.Features.Platform.Tenants.ListTenants;

public sealed record TenantListItem(
    Guid Id, string Name, string Slug, string? OwnerName,
    int UsersCount, TenantStatus Status);
