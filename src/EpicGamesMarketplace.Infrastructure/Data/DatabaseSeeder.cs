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

            // Seed sample account listings if none exist
            if (!await _context.AccountListings.AnyAsync())
            {
                await SeedSampleAccountListingsAsync();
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

    private async Task SeedSampleAccountListingsAsync()
    {
        // Get the default seller and tags for relationships
        var seller = await _context.Users.FirstOrDefaultAsync(u => u.Email == "seller@epicmarketplace.com");
        var rareSkins = await _context.Tags.FirstOrDefaultAsync(t => t.Name == "Rare Skins");
        var ogAccount = await _context.Tags.FirstOrDefaultAsync(t => t.Name == "OG Account");
        var battlePass = await _context.Tags.FirstOrDefaultAsync(t => t.Name == "Battle Pass");
        var fullAccess = await _context.Tags.FirstOrDefaultAsync(t => t.Name == "Full Access");

        if (seller == null)
        {
            _logger.LogWarning("No seller found for seeding account listings");
            return;
        }

        var sampleAccountListings = new List<AccountListing>
        {
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Epic Fortnite Account - Skull Trooper & Black Knight",
                Description = "Premium Fortnite account featuring the legendary Skull Trooper and Black Knight outfits. Over 2500 V-Bucks, completed battle passes, and impressive stats. Perfect for collectors!",
                Price = 299.99m,
                Category = AccountCategory.Fortnite,
                Status = AccountStatus.Active,
                IsNegotiable = true,
                IsFeatured = true,
                SellerId = seller.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Tags = new List<Tag>()
            },
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Rare Epic Games Collection - 15+ Games",
                Description = "Comprehensive Epic Games account with 15+ premium games including Fortnite, Rocket League, Control, Metro Exodus, and more. Great value for gaming enthusiasts.",
                Price = 189.99m,
                Category = AccountCategory.EpicGames,
                Status = AccountStatus.Active,
                IsNegotiable = false,
                IsFeatured = true,
                SellerId = seller.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Tags = new List<Tag>()
            },
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "High-Level Fortnite Account - Season 1 Player",
                Description = "Original Season 1 Fortnite account with exclusive items, rare emotes, and high-tier battle pass completions. Authentic OG account for serious players.",
                Price = 449.99m,
                Category = AccountCategory.Fortnite,
                Status = AccountStatus.Active,
                IsNegotiable = true,
                IsFeatured = false,
                SellerId = seller.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Tags = new List<Tag>()
            },
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Fortnite Starter Pack - Good Stats",
                Description = "Well-maintained Fortnite account with decent cosmetics collection, completed recent battle passes, and solid win rate. Great for intermediate players.",
                Price = 89.99m,
                Category = AccountCategory.Fortnite,
                Status = AccountStatus.Active,
                IsNegotiable = false,
                IsFeatured = false,
                SellerId = seller.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Tags = new List<Tag>()
            },
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Epic Games Bundle - AAA Titles Collection",
                Description = "Premium Epic Games account featuring AAA titles: Grand Theft Auto V, Assassin's Creed Valhalla, Borderlands 3, Tony Hawk's Pro Skater, and more exclusive content.",
                Price = 249.99m,
                Category = AccountCategory.EpicGames,
                Status = AccountStatus.Active,
                IsNegotiable = true,
                IsFeatured = true,
                SellerId = seller.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Tags = new List<Tag>()
            }
        };

        // Add tags to listings
        if (rareSkins != null)
        {
            sampleAccountListings[0].Tags.Add(rareSkins);
            sampleAccountListings[2].Tags.Add(rareSkins);
        }
        if (ogAccount != null)
        {
            sampleAccountListings[2].Tags.Add(ogAccount);
        }
        if (battlePass != null)
        {
            sampleAccountListings[0].Tags.Add(battlePass);
            sampleAccountListings[2].Tags.Add(battlePass);
            sampleAccountListings[3].Tags.Add(battlePass);
        }
        if (fullAccess != null)
        {
            foreach (var listing in sampleAccountListings)
            {
                listing.Tags.Add(fullAccess);
            }
        }

        await _context.AccountListings.AddRangeAsync(sampleAccountListings);

        // Create detailed Fortnite data for Fortnite accounts
        var fortniteListings = sampleAccountListings.Where(a => a.Category == AccountCategory.Fortnite).ToList();
        var fortniteDataList = new List<FortniteAccountData>();

        // Detailed data for Skull Trooper account
        var skullTrooperData = new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = fortniteListings[0].Id,
            FortniteValue = 250.00m,
            TotalItems = 87,
            OutfitCount = 23,
            BackpackCount = 15,
            PickaxeCount = 12,
            GliderCount = 8,
            WrapCount = 6,
            EmoteCount = 23,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 23},
                {"backpack", 15},
                {"pickaxe", 12},
                {"glider", 8},
                {"wrap", 6},
                {"emote", 23}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Detailed data for OG Season 1 account  
        var ogAccountData = new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = fortniteListings[1].Id,
            FortniteValue = 420.00m,
            TotalItems = 156,
            OutfitCount = 45,
            BackpackCount = 28,
            PickaxeCount = 22,
            GliderCount = 18,
            WrapCount = 12,
            EmoteCount = 31,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 45},
                {"backpack", 28},
                {"pickaxe", 22},
                {"glider", 18},
                {"wrap", 12},
                {"emote", 31}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Detailed data for starter account
        var starterData = new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = fortniteListings[2].Id,
            FortniteValue = 75.00m,
            TotalItems = 34,
            OutfitCount = 8,
            BackpackCount = 6,
            PickaxeCount = 5,
            GliderCount = 4,
            WrapCount = 3,
            EmoteCount = 8,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 8},
                {"backpack", 6},
                {"pickaxe", 5},
                {"glider", 4},
                {"wrap", 3},
                {"emote", 8}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        fortniteDataList.AddRange(new[] { skullTrooperData, ogAccountData, starterData });
        await _context.FortniteAccountData.AddRangeAsync(fortniteDataList);

        // Create Fortnite items for the accounts
        var fortniteItems = new List<FortniteItem>
        {
            // Items for Skull Trooper account
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = skullTrooperData.Id,
                ItemId = "cid_028_athena_commando_f",
                Name = "Skull Trooper",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/cid_028_athena_commando_f/icon.png",
                Description = "The ultimate Halloween outfit",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = skullTrooperData.Id,
                ItemId = "cid_017_athena_commando_m",
                Name = "Black Knight",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/cid_017_athena_commando_m/icon.png",
                Description = "Season 2 Battle Pass exclusive",
                Value = 20.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            // Items for OG account
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = ogAccountData.Id,
                ItemId = "cid_004_athena_commando_f",
                Name = "Renegade Raider",
                Rarity = "legendary", 
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/cid_004_athena_commando_f/icon.png",
                Description = "Season 1 exclusive outfit",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = ogAccountData.Id,
                ItemId = "eid_floss",
                Name = "Floss",
                Rarity = "rare",
                Type = "emote",
                Description = "Classic dance emote",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        await _context.FortniteItems.AddRangeAsync(fortniteItems);

        // Create Epic Games account data for Epic Games listings
        var epicListings = sampleAccountListings.Where(a => a.Category == AccountCategory.EpicGames).ToList();
        var epicDataList = new List<EpicAccountData>
        {
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = epicListings[0].Id,
                AccountId = "epic_games_collection_001",
                Email = "account1@example.com",
                Password = "SecurePassword123!",
                EmailPassword = "EmailPass456!",
                TotalValue = 180.00m,
                TotalGames = 15,
                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Metro Exodus", "Tony Hawk's Pro Skater", "Assassin's Creed Valhalla" },
                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Metro Exodus", "Tony Hawk's Pro Skater 1 + 2", "Assassin's Creed Valhalla" },
                TotalCostRub = 18000.00m,
                TotalCostUsd = 180.00m,
                FormattedTotalRub = "18,000 RUB",
                FormattedTotalUsd = "$180.00",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = epicListings[1].Id,
                AccountId = "epic_games_aaa_002",
                Email = "account2@example.com",
                Password = "AnotherPassword789!",
                EmailPassword = "AnotherEmail123!",
                TotalValue = 240.00m,
                TotalGames = 12,
                Games = new List<string> { "Grand Theft Auto V", "Borderlands 3", "Assassin's Creed Valhalla", "Tony Hawk's Pro Skater", "Control", "Metro Exodus" },
                EpicGamesTitles = new List<string> { "Grand Theft Auto V: Premium Edition", "Borderlands 3", "Assassin's Creed Valhalla Gold Edition", "Tony Hawk's Pro Skater 1 + 2", "Control Ultimate Edition", "Metro Exodus Gold Edition" },
                TotalCostRub = 24000.00m,
                TotalCostUsd = 240.00m,
                FormattedTotalRub = "24,000 RUB",
                FormattedTotalUsd = "$240.00",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        await _context.EpicAccountData.AddRangeAsync(epicDataList);

        _logger.LogInformation("Seeded {Count} sample account listings with associated data", sampleAccountListings.Count);
    }
}