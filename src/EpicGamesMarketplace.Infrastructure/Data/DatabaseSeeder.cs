using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EpicGamesMarketplace.Infrastructure.Data;

public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(ApplicationDbContext context, ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            // Ensure database is created
            await _context.Database.EnsureCreatedAsync();

            // Seed default users if none exist
            if (!await _context.Users.AnyAsync())
            {
                await SeedDefaultUsersAsync();
            }

            // Seed default tags if none exist
            if (!await _context.Tags.AnyAsync())
            {
                await SeedDefaultTagsAsync();
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private async Task SeedDefaultUsersAsync()
    {
        var defaultUsers = new List<User>
        {
            new User
            {
                Id = Guid.NewGuid(),
                Email = "admin@epicmarketplace.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = UserRole.Admin,
                Balance = 0m,
                IsInfluencer = false,
                CommissionRate = 0m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                Email = "seller@epicmarketplace.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Seller123!"),
                Role = UserRole.Seller,
                Balance = 0m,
                IsInfluencer = false,
                CommissionRate = 0m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                Email = "buyer@epicmarketplace.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Buyer123!"),
                Role = UserRole.Buyer,
                Balance = 100m,
                IsInfluencer = false,
                CommissionRate = 0m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = Guid.NewGuid(),
                Email = "influencer@epicmarketplace.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Influencer123!"),
                Role = UserRole.Seller,
                Balance = 0m,
                IsInfluencer = true,
                CommissionRate = 0.05m, // 5% commission
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        await _context.Users.AddRangeAsync(defaultUsers);
        _logger.LogInformation("Seeded {Count} default users", defaultUsers.Count);
    }

    private async Task SeedDefaultTagsAsync()
    {
        var defaultTags = new List<Tag>
        {
            new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Rare Skins",
                Description = "Accounts with rare and exclusive skins",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Tag
            {
                Id = Guid.NewGuid(),
                Name = "High Value",
                Description = "High value accounts with premium content",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Battle Pass",
                Description = "Accounts with completed battle passes",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Tag
            {
                Id = Guid.NewGuid(),
                Name = "OG Account",
                Description = "Original accounts from early seasons",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Tag
            {
                Id = Guid.NewGuid(),
                Name = "Full Access",
                Description = "Full access accounts with email",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        await _context.Tags.AddRangeAsync(defaultTags);
        _logger.LogInformation("Seeded {Count} default tags", defaultTags.Count);
    }
}