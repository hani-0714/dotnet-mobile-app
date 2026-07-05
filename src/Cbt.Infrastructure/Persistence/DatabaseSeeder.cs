using Cbt.Application.Security;
using Cbt.Domain.Entities;
using Cbt.Domain.Enums;
using Cbt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Cbt.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var pinHasher = scope.ServiceProvider.GetRequiredService<IPinHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        await db.Database.MigrateAsync(cancellationToken);

        if (await db.Users.AnyAsync(cancellationToken))
            return;

        logger.LogInformation("Seeding database...");

        foreach (var lang in new[] { "en", "ms" })
        {
            db.LegalDocuments.Add(new LegalDocument
            {
                Id = Guid.NewGuid(),
                DocumentType = DocumentType.Privacy,
                Language = lang,
                Version = "1.0",
                Content = "Privacy Policy placeholder content for Koperasi Tentera.",
                IsActive = true
            });
            db.LegalDocuments.Add(new LegalDocument
            {
                Id = Guid.NewGuid(),
                DocumentType = DocumentType.Terms,
                Language = lang,
                Version = "1.0",
                Content = "Terms and Conditions placeholder content for Koperasi Tentera.",
                IsActive = true
            });
        }

        foreach (var lang in new[] { "en", "ms" })
        {
            db.Promotions.Add(new Promotion
            {
                Id = Guid.NewGuid(),
                Title = "Personal Finance",
                Subtitle = "Manage your finances with ease",
                Category = "Finance",
                SortOrder = 1,
                Language = lang,
                IsActive = true
            });
            db.Promotions.Add(new Promotion
            {
                Id = Guid.NewGuid(),
                Title = "Oh My Cashback!",
                Subtitle = "Earn rewards on every purchase",
                Category = "Rewards",
                SortOrder = 2,
                Language = lang,
                IsActive = true
            });
        }

        var migrationUser = new User
        {
            Id = Guid.NewGuid(),
            CustomerName = "Legacy User",
            IcNumber = "880214566831",
            MobileNumber = "+60123456631",
            NormalizedMobileNumber = "+60123456631",
            Email = "legacy@example.com",
            UserStatus = UserStatus.Legacy,
            PreferredLanguage = "en",
            OnboardingStep = OnboardingStep.MobileOtp.ToString(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        db.Users.Add(migrationUser);

        var loginUser = new User
        {
            Id = Guid.NewGuid(),
            CustomerName = "Mariam",
            IcNumber = "880214566832",
            MobileNumber = "+60123456632",
            NormalizedMobileNumber = "+60123456632",
            Email = "mariam@example.com",
            UserStatus = UserStatus.Active,
            PreferredLanguage = "en",
            OnboardingStep = OnboardingStep.Complete.ToString(),
            IsMobileVerified = true,
            IsEmailVerified = true,
            PinHash = pinHasher.Hash(new User { Id = Guid.NewGuid() }, "123456"),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        loginUser.PinHash = pinHasher.Hash(loginUser, "123456");
        db.Users.Add(loginUser);

        await db.SaveChangesAsync(cancellationToken);
    }
}
