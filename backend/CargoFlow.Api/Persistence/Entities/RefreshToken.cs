namespace CargoFlow.Api.Persistence.Entities
{
    public class RefreshToken
    {
        public Guid Id { get; private set; } = Guid.NewGuid();

        public Guid UserId { get; set; }

        public byte[] TokenHash { get; set; } = null!;

        public Guid TokenFamilyId { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime? RevokedAtUtc { get; set; }

        public Guid? ReplacedByTokenId { get; set; }

        public User User { get; set; } = null!;

        public RefreshToken? ReplacedByToken { get; set; }
    }
}
