namespace CargoFlow.Api.Persistence.Entities;

public class Warehouse : ITenantEntity
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid TenantId { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string? AddressLine { get; set; }

    public string? City { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }

    public Tenant Tenant { get; set; } = null!;
}
