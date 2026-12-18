using CargoFlow.Api.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoFlow.Api.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        var accountTypes = string.Join(", ",
            Enum.GetValues<AccountType>().Select(x => (int)x));

        var userStatuses = string.Join(", ",
            Enum.GetValues<UserStatus>().Select(x => (int)x));

        var tenantRoles = string.Join(", ",
            Enum.GetValues<TenantRole>().Select(x => (int)x));

        builder.ToTable("Users", table =>
        {
            table.HasCheckConstraint(
                "CK_Users_AccountType",
                $"[AccountType] IN ({accountTypes})");

            table.HasCheckConstraint(
                "CK_Users_Status",
                $"[Status] IN ({userStatuses})");

            table.HasCheckConstraint(
                "CK_Users_AccountType_Tenant",
                $"""
                    (
                        [AccountType] = {(int)AccountType.TenantUser}
                        AND [TenantId] IS NOT NULL
                        AND [TenantRole] IN ({tenantRoles})
                    )
                    OR
                    (
                        [AccountType] = {(int)AccountType.PlatformAdmin}
                        AND [TenantId] IS NULL
                        AND [TenantRole] IS NULL
                    )
        """);
        });

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(254);

        builder.Property(u => u.NormalizedEmail)
            .IsRequired()
            .HasMaxLength(254);

        builder.HasIndex(u => u.NormalizedEmail)
            .IsUnique();

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(u => u.DisplayName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.AccountType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(u => u.TenantRole)
            .HasConversion<int?>();

        builder.Property(u => u.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(u => u.CreatedAtUtc)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.Property(u => u.UpdatedAtUtc)
            .IsRequired()
            .HasColumnType("datetime2");

        builder.HasOne(u => u.Tenant)
            .WithMany(t => t.Users)
            .HasForeignKey(u => u.TenantId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}


