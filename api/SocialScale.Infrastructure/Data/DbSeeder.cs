using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SocialScale.Domain.Entities;

namespace SocialScale.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await db.Database.MigrateAsync();

        if (await userManager.Users.AnyAsync())
        {
            return;
        }

        logger.LogInformation("Seeding demo users...");

        var alice = await CreateUserAsync(userManager, "alice", "alice@socialscale.local", "Alice", "Password123!");
        var bob = await CreateUserAsync(userManager, "bob", "bob@socialscale.local", "Bob", "Password123!");
        var cara = await CreateUserAsync(userManager, "cara", "cara@socialscale.local", "Cara", "Password123!");

        db.Follows.AddRange(
            new Follow { FollowerId = alice.Id, FollowingId = bob.Id },
            new Follow { FollowerId = bob.Id, FollowingId = alice.Id },
            new Follow { FollowerId = alice.Id, FollowingId = cara.Id },
            new Follow { FollowerId = cara.Id, FollowingId = bob.Id });

        await db.SaveChangesAsync();
        logger.LogInformation("Seed complete. Demo password for alice/bob/cara: Password123!");
    }

    private static async Task<AppUser> CreateUserAsync(
        UserManager<AppUser> userManager,
        string username,
        string email,
        string displayName,
        string password)
    {
        var user = new AppUser
        {
            UserName = username,
            Email = email,
            DisplayName = displayName,
            Bio = $"Hi, I'm {displayName}. Welcome to Social Scale.",
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow,
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
        }

        return user;
    }
}
