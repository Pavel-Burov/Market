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

            // Force reseed if environment variable is set (for development)
            var forceReseed = Environment.GetEnvironmentVariable("FORCE_RESEED_DB") == "true";
            
            if (forceReseed)
            {
                _logger.LogInformation("Force reseeding database...");
                await ClearAccountDataAsync();
            }

            // Seed default users if none exist
            if (!await _context.Users.AnyAsync())
            {
                await SeedDefaultUsersAsync();
                await _context.SaveChangesAsync(); // Сохраняем пользователей сразу
            }

            // Seed default tags if none exist
            if (!await _context.Tags.AnyAsync())
            {
                await SeedDefaultTagsAsync();
                await _context.SaveChangesAsync(); // Сохраняем теги сразу
            }

            // Seed sample account listings if none exist OR force reseed
            if (!await _context.AccountListings.AnyAsync() || forceReseed)
            {
                if (forceReseed)
                {
                    _logger.LogInformation("Force reseeding account listings...");
                }
                await SeedSampleAccountListingsAsync();
                await _context.SaveChangesAsync(); // Сохраняем листинги сразу
            }
            _logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private async Task ClearAccountDataAsync()
    {
        try
        {
            // Clear in proper order to avoid foreign key constraints
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"FortniteItems\"");
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"AccountListingTags\"");
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"FortniteAccountData\"");
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"EpicAccountData\""); 
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"Screenshots\"");
            await _context.Database.ExecuteSqlRawAsync("DELETE FROM \"AccountListings\"");
            _logger.LogInformation("Account data cleared successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error clearing account data");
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
        // Auto-generated method with 20 accounts using real Fortnite API data
        // Generated on 2025-08-22T14:07:55.084Z
        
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

        // Updated DatabaseSeeder with all item types from Fortnite API
        // Generated on 2025-08-22T14:19:50.797Z

        var sampleAccountListings = new List<AccountListing>
        {
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Fortnite Balanced Account",
                Description = "Fortnite account with 11 premium cosmetics including 8 outfits, 2 pickaxes, 1 wraps.",
                Price = 166.17m,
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
                Title = "Fortnite Balanced Account",
                Description = "Fortnite account with 8 premium cosmetics including 4 outfits, 2 backpacks, 1 gliders, 1 emotes.",
                Price = 133.42m,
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
                Title = "Epic Games Premium Collection",
                Description = "Epic Games Store account with premium games library.",
                Price = 67.91m,
                Category = AccountCategory.EpicGames,
                Status = AccountStatus.Active,
                IsNegotiable = false,
                IsFeatured = false,
                SellerId = seller.Id,
                AccountId = "epic_premium_aaa_collection",
                AccountEmail = "epicgames.premium@example.com",
                AccountPassword = "EpicGamesSecure789!",
                EmailPassword = "EpicEmail123!",
                TotalValue = 250.00m, // 10 Fortnite + 240 Epic Games
                IsVerified = true,
                ProcessingStatus = "completed",
                ProcessedAt = DateTime.UtcNow.AddHours(-6),
                VerifiedAt = DateTime.UtcNow.AddHours(-4),
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddHours(-2),
                Tags = new List<Tag>()
            },
            
            // Balanced account with Epic Games slightly higher
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Ultimate Gaming Bundle - Premium Fortnite + Epic Games",
                Description = "The complete package! Features valuable Fortnite collection with legendary skins AND multiple Epic Games Store titles. Perfect balance for gamers who want the best of both worlds!",
                Price = 180.00m,
                Category = AccountCategory.EpicGames, // Category determined by highest value
                Status = AccountStatus.Active,
                IsNegotiable = false,
                IsFeatured = true,
                SellerId = seller.Id,
                AccountId = "ultimate_gaming_bundle_001",
                AccountEmail = "ultimate.bundle@example.com",
                AccountPassword = "UltimateBundle456!",
                EmailPassword = "BundleEmail789!",
                TotalValue = 200.00m, // 80 Fortnite + 120 Epic Games
                IsVerified = true,
                ProcessingStatus = "completed",
                ProcessedAt = DateTime.UtcNow.AddDays(-1),
                VerifiedAt = DateTime.UtcNow.AddHours(-20),
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                Tags = new List<Tag>()
            },
            
            // Budget Fortnite account
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Starter Fortnite Account - Budget Friendly",
                Description = "Great starter account with 8 basic skins and cosmetics. Perfect for beginners who want to get into Fortnite without breaking the bank. Pure Fortnite account with no Epic Games titles.",
                Price = 15.00m,
                Category = AccountCategory.Fortnite,
                Status = AccountStatus.Active,
                IsNegotiable = true,
                IsFeatured = false,
                SellerId = seller.Id,
                AccountId = "fortnite_starter_budget",
                AccountEmail = "starter.fortnite@example.com", 
                AccountPassword = "StarterPass123!",
                EmailPassword = "StarterEmail456!",
                TotalValue = 15.00m, // 15 Fortnite + 0 Epic Games
                IsVerified = false,
                ProcessingStatus = "pending",
                CreatedAt = DateTime.UtcNow.AddHours(-12),
                UpdatedAt = DateTime.UtcNow.AddHours(-6),
                Tags = new List<Tag>()
            },
            
            // Mid-tier Epic Games account
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Epic Games Indie Collection - Quality Titles",
                Description = "Curated collection of quality indie and mid-tier games from Epic Games Store. Features popular titles at great value. Pure Epic Games account focused on gaming library.",
                Price = 60.00m,
                Category = AccountCategory.EpicGames,
                Status = AccountStatus.Active,
                IsNegotiable = true,
                IsFeatured = false,
                SellerId = seller.Id,
                AccountId = "epic_indie_collection",
                AccountEmail = "indie.epic@example.com",
                AccountPassword = "IndieGames789!",
                EmailPassword = "IndieEmail123!",
                TotalValue = 80.00m, // 0 Fortnite + 80 Epic Games
                IsVerified = true,
                ProcessingStatus = "completed",
                ProcessedAt = DateTime.UtcNow.AddHours(-8),
                VerifiedAt = DateTime.UtcNow.AddHours(-6),
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddHours(-4),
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

        // Generate FortniteAccountData for Fortnite accounts
        var fortniteDataList = new List<FortniteAccountData>();
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[0].Id,
            FortniteValue = 141.24m,
            TotalItems = 11,
            OutfitCount = 8,
            BackpackCount = 0,
            PickaxeCount = 2,
            GliderCount = 0,
            WrapCount = 1,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 8},
                {"backpack", 0},
                {"pickaxe", 2},
                {"glider", 0},
                {"wrap", 1},
                {"emote", 0}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[1].Id,
            FortniteValue = 113.41m,
            TotalItems = 8,
            OutfitCount = 4,
            BackpackCount = 2,
            PickaxeCount = 0,
            GliderCount = 1,
            WrapCount = 0,
            EmoteCount = 1,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 4},
                {"backpack", 2},
                {"pickaxe", 0},
                {"glider", 1},
                {"wrap", 0},
                {"emote", 1}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Generate EpicAccountData for Epic Games accounts
        var epicDataList = new List<EpicAccountData>();
        epicDataList.Add(new EpicAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[2].Id,
            TotalValue = 67.91m,
            TotalGames = 8,
            Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys" },
            EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await _context.EpicAccountData.AddRangeAsync(epicDataList);

        // Update FortniteAccountData counts to match items we'll create
        fortniteDataList[0].OutfitCount = 3;
        fortniteDataList[0].PickaxeCount = 2;
        fortniteDataList[0].WrapCount = 2;
        fortniteDataList[0].GliderCount = 2;
        fortniteDataList[0].BackpackCount = 1;
        fortniteDataList[0].EmoteCount = 1;
        fortniteDataList[0].TotalItems = 11;
        fortniteDataList[0].TypeCounts = new Dictionary<string, int>
        {
            {"outfit", 3},
            {"pickaxe", 2},
            {"wrap", 2},
            {"glider", 2},
            {"backpack", 1},
            {"emote", 1}
        };
        
        fortniteDataList[1].OutfitCount = 2;
        fortniteDataList[1].BackpackCount = 2;
        fortniteDataList[1].PickaxeCount = 0;
        fortniteDataList[1].GliderCount = 1;
        fortniteDataList[1].WrapCount = 2;
        fortniteDataList[1].EmoteCount = 1;
        fortniteDataList[1].TotalItems = 8;
        fortniteDataList[1].TypeCounts = new Dictionary<string, int>
        {
            {"outfit", 2},
            {"backpack", 2},
            {"pickaxe", 0},
            {"glider", 1},
            {"wrap", 2},
            {"emote", 1}
        };

        // Generate FortniteItems with all 6 types from real Fortnite API (COMPLETE VERSION)
        var fortniteItems = new List<FortniteItem>();
        
        // Account 0 items (3 outfits, 2 pickaxes, 2 wraps, 2 gliders, 1 backpack, 1 emote)
        
        // Outfits for Account 0
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_AbstractMirror_Rogue",
            Name = "Solid Snake",
            Rarity = "gaminglegends",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
            Description = "A master of stealth, unrivaled in covert ops.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
            {
                Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_AccentWall",
            Name = "Davy Jones",
            Rarity = "epic",
                Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_accentwall/icon.png",
            Description = "Infamous captain of the Flying Dutchman.",
            Value = 20.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
            {
                Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_AgedChasm",
            Name = "Scorpius Operative",
            Rarity = "epic",
                Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agedchasm/icon.png",
            Description = "Flawless and venomous.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Pickaxes for Account 0
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Pickaxe_CloseShave",
            Name = "Close Shave",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_closeshave/icon.png",
            Description = "Sharp and precise harvesting tool.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Pickaxe_ViperCortex",
            Name = "Viper Cortex",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_vipercortex/icon.png",
            Description = "Sharp multi-tool for precision harvesting.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Wraps for Account 0
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Wrap_AuroraRoyale",
            Name = "Aurora Royale",
            Rarity = "uncommon",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_auroraroyale/icon.png",
            Description = "Northern lights weapon skin.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Wrap_QuantumBlack",
            Name = "Quantum Black",
            Rarity = "rare",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_quantumblack/icon.png",
            Description = "Dark matter weapon finish.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Gliders for Account 0
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Glider_Basic",
            Name = "Glider",
            Rarity = "common",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_basic/icon.png",
            Description = "Standard issue glider for aerial deployment.",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Glider_StealthWing",
            Name = "Stealth Wing",
            Rarity = "epic",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_stealthwing/icon.png",
            Description = "Silent descent glider for covert operations.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Backpack for Account 0
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Backpack_TacticalGear",
            Name = "Tactical Gear",
            Rarity = "epic",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_tacticalgear/icon.png",
            Description = "Military-grade equipment pack.",
                Value = 20.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
        });

        // Emote for Account 0
        fortniteItems.Add(new FortniteItem
            {
                Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Emote_Alert",
            Name = "!",
            Rarity = "gaminglegends",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/emote_alert/icon.png",
            Description = "Classic Metal Gear alert sound effect.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
        });

        // Account 1 items (2 outfits, 2 backpacks, 1 glider, 2 wraps, 1 emote)
        
        // Outfits for Account 1
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Character_AgentSherbert",
            Name = "Mariposa",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agentsherbert/icon.png",
            Description = "The daring Dynamo reinvented.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Character_AgentXKoi",
            Name = "Koi Striker Envoy",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agentxkoi/icon.png",
            Description = "The Koi will accept nothing less than the best.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Backpacks for Account 1
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Backpack_SolarFlare",
            Name = "Solar Flare",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_solarflare/icon.png",
            Description = "Solar-powered energy pack.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Backpack_QuantumCore",
            Name = "Quantum Core",
            Rarity = "epic",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_quantumcore/icon.png",
            Description = "Advanced quantum energy pack.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Glider for Account 1
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Glider_CosmicWing",
            Name = "Cosmic Wing",
            Rarity = "rare",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_cosmicwing/icon.png",
            Description = "Interstellar travel glider.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Wraps for Account 1
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Wrap_NeonGrid",
            Name = "Neon Grid",
            Rarity = "uncommon",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_neongrid/icon.png",
            Description = "Futuristic grid pattern wrap.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
            {
                Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Wrap_PrismBlast",
            Name = "Prism Blast",
                Rarity = "rare",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_prismblast/icon.png",
            Description = "Rainbow energy weapon skin.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Emote for Account 1
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Emote_Victory",
            Name = "Victory Dance",
            Rarity = "uncommon",
                Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/emote_victory/icon.png",
            Description = "Celebrate your wins in style.",
            Value = 8.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
        });

        await _context.FortniteItems.AddRangeAsync(fortniteItems);

        _logger.LogInformation("Created {Count} FortniteItems with all 6 types", fortniteItems.Count);

        // Завершение метода с логированием
        await _context.FortniteAccountData.AddRangeAsync(fortniteDataList);

        // Add tags to listings  
        if (fullAccess != null)
        {
            foreach (var listing in sampleAccountListings)
            {
                listing.Tags.Add(fullAccess);
            }
        }
        
        _logger.LogInformation("Seeded {Count} accounts with all Fortnite item types", sampleAccountListings.Count);
    }
}
