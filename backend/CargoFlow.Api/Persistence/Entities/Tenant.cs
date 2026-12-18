namespace CargoFlow.Api.Persistence.Entities
{
    public class Tenant
    {
        public Guid Id { get; set; } = new Guid();

        public string Name { get; set; } = null!;

        public string Slug { get; set; } = null!;

        public TenantStatus Status { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime UpdatedAtUtc { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();
    }

    public enum TenantStatus
    {
        Pending = 1,
        Active = 2,
        Suspended = 3,
        Closed = 4
    }
}
