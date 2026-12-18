using CargoFlow.Api.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoFlow.Api.Persistence.Configurations;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.TenantId)
            .IsRequired();

        builder.Property(w => w.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(w => w.Code)
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode(false);

        builder.Property(w => w.AddressLine)
            .HasMaxLength(300);

        builder.Property(w => w.City)
            .HasMaxLength(100);

        builder.Property(w => w.IsActive)
            .IsRequired();

        builder.Property(w => w.CreatedAtUtc)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(w => w.UpdatedAtUtc)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.HasIndex(w => new { w.TenantId, w.Code })
            .IsUnique();

        builder.HasOne(w => w.Tenant)
            .WithMany()
            .HasForeignKey(w => w.TenantId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
