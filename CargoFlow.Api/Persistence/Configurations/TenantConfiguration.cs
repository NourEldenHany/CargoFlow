using CargoFlow.Api.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoFlow.Api.Persistence.Configurations
{
    public class TenantConfiguration : IEntityTypeConfiguration<Tenant>
    {
        public void Configure(EntityTypeBuilder<Tenant> builder)
        {
            var allowedStatuses = string.Join(", ",
                Enum.GetValues<TenantStatus>()
                    .Select(status => (int)status));

            builder.ToTable("Tenants", table =>
            {
                table.HasCheckConstraint(
                    "CK_Tenants_Status",
                    $"[Status] IN ({allowedStatuses})");
            });

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(t => t.Slug)
                .IsRequired()
                .HasMaxLength(80)
                .IsUnicode(false);

            builder.HasIndex(t => t.Slug)
                .IsUnique();

            builder.Property(t => t.Status)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(t => t.CreatedAtUtc)
                .IsRequired()
                .HasColumnType("datetime2");

            builder.Property(t => t.UpdatedAtUtc)
                .IsRequired()
                .HasColumnType("datetime2");
        }
    }
}
