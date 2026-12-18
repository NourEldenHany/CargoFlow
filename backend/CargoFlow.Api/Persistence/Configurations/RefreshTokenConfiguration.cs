using CargoFlow.Api.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoFlow.Api.Persistence.Configurations
{
    public class RefreshTokenConfiguration
    : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens", table =>
            {
                table.HasCheckConstraint(
                    "CK_RefreshTokens_Expiry",
                    "[ExpiresAtUtc] > [CreatedAtUtc]");

                table.HasCheckConstraint(
                    "CK_RefreshTokens_NotSelfReplaced",
                    "[ReplacedByTokenId] IS NULL OR [ReplacedByTokenId] <> [Id]");
            });

            builder.HasKey(t => t.Id);

            builder.Property(t => t.TokenHash)
                .IsRequired()
                .HasColumnType("binary(32)");

            builder.Property(t => t.TokenFamilyId)
                .IsRequired();

            builder.Property(t => t.CreatedAtUtc)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(t => t.ExpiresAtUtc)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(t => t.RevokedAtUtc)
                .HasColumnType("datetime2");

            builder.HasIndex(t => t.TokenHash)
                .IsUnique();

            builder.HasIndex(t => t.UserId);

            builder.HasIndex(t => t.TokenFamilyId);

            builder.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(t => t.ReplacedByToken)
                .WithMany()
                .HasForeignKey(t => t.ReplacedByTokenId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}