namespace CargoFlow.Api.Persistence.Entities
{
    public class User
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid? TenantId { get; set; }

        public string Email { get; set; } = null!;

        public string NormalizedEmail { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string DisplayName { get; set; } = null!;

        public AccountType AccountType { get; set; }

        public TenantRole? TenantRole { get; set; }

        public UserStatus Status { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime UpdatedAtUtc { get; set; }

        public Tenant? Tenant { get; set; }
    }

    public enum AccountType
    {
        TenantUser = 1,
        PlatformAdmin = 2
    }

    public enum TenantRole
    {
        CompanyOwner = 1,
        OperationsManager = 2,
        WarehouseStaff = 3,
        Driver = 4
    }

    public enum UserStatus
    {
        Pending = 1,
        Active = 2,
        Suspended = 3,
        Disabled = 4
    }
}
