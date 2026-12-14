using CargoFlow.Api.Common;
using CargoFlow.Api.Persistence.Data;
using CargoFlow.Api.Persistence.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CargoFlow.Api.Persistence.Seeding;

public static class PlatformAdminSeeder
{
    public static async Task SeedPlatformAdminAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        var db = services.GetRequiredService<ApplicationDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher<User>>();
        var config = services.GetRequiredService<IConfiguration>();
        var timeProvider = services.GetRequiredService<TimeProvider>();
        var logger = services.GetRequiredService<ILoggerFactory>()
            .CreateLogger("PlatformAdminSeeder");

        if (await db.Users.AnyAsync(u => u.AccountType == AccountType.PlatformAdmin))
            return;

        var email = config["PlatformAdmin:Email"];
        var password = config["PlatformAdmin:Password"];
        var displayName = config["PlatformAdmin:DisplayName"] ?? "Platform Admin";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "No PlatformAdmin exists and PlatformAdmin:Email/Password are not configured.");
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var admin = new User
        {
            Email = email.Trim(),
            NormalizedEmail = EmailNormalizer.Normalize(email),
            DisplayName = displayName,
            AccountType = AccountType.PlatformAdmin,
            TenantId = null,
            TenantRole = null,
            Status = UserStatus.Active,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        admin.PasswordHash = hasher.HashPassword(admin, password);

        db.Users.Add(admin);
        await db.SaveChangesAsync();

        logger.LogInformation("PlatformAdmin created: {Email}", admin.Email);
    }
}
