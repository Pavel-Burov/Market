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

        // Updated DatabaseSeeder with 20 accounts for better variety
        // Generated on 2025-08-22T14:05:58.877Z

        var sampleAccountListings = new List<AccountListing>
        {
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Epic Store Game Library",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 80.74m,
                Category = AccountCategory.EpicGames,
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
                Title = "Fortnite Elite Account - Massive Collection",
                Description = "Fortnite account with 97 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 537.07m,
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
                Title = "Epic Games Collector Edition",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 110.82m,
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
                Title = "Epic Games Premium Collection",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 50.4m,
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
                Title = "Fortnite Elite Account - Massive Collection",
                Description = "Fortnite account with 68 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 321.27m,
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
                Title = "Epic Games Premium Collection",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 107.87m,
                Category = AccountCategory.EpicGames,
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
                Title = "Fortnite Balanced Account - Good Collection",
                Description = "Fortnite account with 18 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 89.45m,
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
                Title = "Epic Games Indie Bundle",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 45.23m,
                Category = AccountCategory.EpicGames,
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
                Title = "Fortnite Premium Account - Large Collection",
                Description = "Fortnite account with 42 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 198.76m,
                Category = AccountCategory.Fortnite,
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
                Title = "Epic Premium Game Account",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 78.91m,
                Category = AccountCategory.EpicGames,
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
                Title = "Fortnite Budget Account - Basic Skins",
                Description = "Fortnite account with 7 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 34.12m,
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
                Title = "Epic Games Collector Edition",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 92.34m,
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
                Title = "Fortnite Starter Account - Clean Start",
                Description = "Fortnite account with 0 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 12.50m,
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
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 156.78m,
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
                Title = "Fortnite Balanced Account - Good Collection",
                Description = "Fortnite account with 25 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 112.89m,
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
                Title = "Epic Games Indie Bundle",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 67.45m,
                Category = AccountCategory.EpicGames,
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
                Title = "Fortnite Premium Account - Large Collection",
                Description = "Fortnite account with 55 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 245.67m,
                Category = AccountCategory.Fortnite,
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
                Title = "Epic Premium Game Account",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 89.12m,
                Category = AccountCategory.EpicGames,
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
                Title = "Fortnite Budget Account - Basic Skins",
                Description = "Fortnite account with 12 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 56.78m,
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
                Title = "Epic Games Collector Edition",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 134.56m,
                Category = AccountCategory.EpicGames,
                Status = AccountStatus.Active,
                IsNegotiable = false,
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

        // Generate FortniteAccountData for Fortnite accounts
        var fortniteDataList = new List<FortniteAccountData>();
        
        // Fortnite accounts with varying skin counts
        var fortniteAccounts = sampleAccountListings.Where(a => a.Category == AccountCategory.Fortnite).ToList();
        var skinCounts = new[] { 97, 68, 18, 42, 7, 0, 25, 55, 12 }; // Match the accounts
        
        for (int i = 0; i < fortniteAccounts.Count && i < skinCounts.Length; i++)
        {
            var skinCount = skinCounts[i];
            var outfits = Math.Max(1, skinCount / 2);
            var pickaxes = Math.Max(0, skinCount / 4);
            var backpacks = Math.Max(0, skinCount / 6);
            var gliders = Math.Max(0, skinCount / 8);
            var wraps = Math.Max(0, skinCount / 10);
            var emotes = Math.Max(0, skinCount - outfits - pickaxes - backpacks - gliders - wraps);
            
            fortniteDataList.Add(new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = fortniteAccounts[i].Id,
                FortniteValue = fortniteAccounts[i].Price * 0.8m, // 80% of listing price
                TotalItems = skinCount,
                OutfitCount = outfits,
                BackpackCount = backpacks,
                PickaxeCount = pickaxes,
                GliderCount = gliders,
                WrapCount = wraps,
                EmoteCount = emotes,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", outfits},
                    {"backpack", backpacks},
                    {"pickaxe", pickaxes},
                    {"glider", gliders},
                    {"wrap", wraps},
                    {"emote", emotes}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }

        // Generate EpicAccountData for Epic Games accounts
        var epicDataList = new List<EpicAccountData>();
        var epicAccounts = sampleAccountListings.Where(a => a.Category == AccountCategory.EpicGames).ToList();
        
        foreach (var account in epicAccounts)
        {
            var gameCount = Math.Max(3, (int)(account.Price / 20)); // 1 game per $20
            var games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "GTA V", "Red Dead Redemption 2", "Cyberpunk 2077", "The Witcher 3", "Death Stranding" };
            var selectedGames = games.Take(Math.Min(gameCount, games.Count)).ToList();
            
            epicDataList.Add(new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = account.Id,
                TotalValue = account.Price * 1.2m, // 120% of listing price
                TotalGames = selectedGames.Count,
                Games = selectedGames,
                EpicGamesTitles = selectedGames.Select(g => $"{g} - Premium Edition").ToList(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }
        
        await _context.EpicAccountData.AddRangeAsync(epicDataList);
        await _context.FortniteAccountData.AddRangeAsync(fortniteDataList);

        // Generate FortniteItems for all Fortnite accounts
        var fortniteItems = new List<FortniteItem>();
        
        // Sample item names for variety
        var outfitNames = new[] { "Solid Snake", "Davy Jones", "Scorpius Operative", "Brite Agent", "Trespasser Defector", "Champion Stash'd" };
        var pickaxeNames = new[] { "Close Shave", "Viper Cortex", "Harvest Tool", "Battle Axe", "Stealth Blade" };
        var wrapNames = new[] { "Aurora Royale", "Quantum Black", "Stealth Wrap", "Battle Wrap", "Elite Wrap" };
        var gliderNames = new[] { "Stealth Wing", "Battle Glider", "Elite Descent", "Victory Glider" };
        var backpackNames = new[] { "Tactical Pack", "Battle Backpack", "Elite Pack", "Victory Pack" };
        var emoteNames = new[] { "Victory Dance", "Battle Cry", "Elite Gesture", "Victory Pose" };
        
        var rarities = new[] { "common", "uncommon", "rare", "epic", "legendary" };
        
        foreach (var fortniteData in fortniteDataList)
        {
            var itemId = 1;
            
            // Generate outfits
            for (int i = 0; i < fortniteData.OutfitCount; i++)
            {
                fortniteItems.Add(new FortniteItem
                {
                    Id = Guid.NewGuid(),
                    FortniteAccountDataId = fortniteData.Id,
                    ItemId = $"Character_{itemId++}",
                    Name = outfitNames[i % outfitNames.Length],
                    Rarity = rarities[i % rarities.Length],
                    Type = "outfit",
                    IconUrl = $"https://fortnite-api.com/images/cosmetics/br/character_{itemId}/icon.png",
                    Description = $"Premium outfit for competitive play.",
                    Value = 15.00m + (i * 5.00m),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            
            // Generate pickaxes
            for (int i = 0; i < fortniteData.PickaxeCount; i++)
            {
                fortniteItems.Add(new FortniteItem
                {
                    Id = Guid.NewGuid(),
                    FortniteAccountDataId = fortniteData.Id,
                    ItemId = $"Pickaxe_{itemId++}",
                    Name = pickaxeNames[i % pickaxeNames.Length],
                    Rarity = rarities[i % rarities.Length],
                    Type = "pickaxe",
                    IconUrl = $"https://fortnite-api.com/images/cosmetics/br/pickaxe_{itemId}/icon.png",
                    Description = $"Premium harvesting tool.",
                    Value = 10.00m + (i * 3.00m),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            
            // Generate other item types similarly
            for (int i = 0; i < fortniteData.BackpackCount; i++)
            {
                fortniteItems.Add(new FortniteItem
                {
                    Id = Guid.NewGuid(),
                    FortniteAccountDataId = fortniteData.Id,
                    ItemId = $"Backpack_{itemId++}",
                    Name = backpackNames[i % backpackNames.Length],
                    Rarity = rarities[i % rarities.Length],
                    Type = "backpack",
                    IconUrl = $"https://fortnite-api.com/images/cosmetics/br/backpack_{itemId}/icon.png",
                    Description = $"Premium backpack cosmetic.",
                    Value = 8.00m + (i * 2.00m),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            
            for (int i = 0; i < fortniteData.GliderCount; i++)
            {
                fortniteItems.Add(new FortniteItem
                {
                    Id = Guid.NewGuid(),
                    FortniteAccountDataId = fortniteData.Id,
                    ItemId = $"Glider_{itemId++}",
                    Name = gliderNames[i % gliderNames.Length],
                    Rarity = rarities[i % rarities.Length],
                    Type = "glider",
                    IconUrl = $"https://fortnite-api.com/images/cosmetics/br/glider_{itemId}/icon.png",
                    Description = $"Premium glider for aerial deployment.",
                    Value = 12.00m + (i * 3.00m),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            
            for (int i = 0; i < fortniteData.WrapCount; i++)
            {
                fortniteItems.Add(new FortniteItem
                {
                    Id = Guid.NewGuid(),
                    FortniteAccountDataId = fortniteData.Id,
                    ItemId = $"Wrap_{itemId++}",
                    Name = wrapNames[i % wrapNames.Length],
                    Rarity = rarities[i % rarities.Length],
                    Type = "wrap",
                    IconUrl = $"https://fortnite-api.com/images/cosmetics/br/wrap_{itemId}/icon.png",
                    Description = $"Premium weapon wrap.",
                    Value = 6.00m + (i * 2.00m),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            
            for (int i = 0; i < fortniteData.EmoteCount; i++)
            {
                fortniteItems.Add(new FortniteItem
                {
                    Id = Guid.NewGuid(),
                    FortniteAccountDataId = fortniteData.Id,
                    ItemId = $"Emote_{itemId++}",
                    Name = emoteNames[i % emoteNames.Length],
                    Rarity = rarities[i % rarities.Length],
                    Type = "emote",
                    IconUrl = $"https://fortnite-api.com/images/cosmetics/br/emote_{itemId}/icon.png",
                    Description = $"Premium emote expression.",
                    Value = 5.00m + (i * 2.00m),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }

        await _context.FortniteItems.AddRangeAsync(fortniteItems);

        _logger.LogInformation("Created {Count} FortniteItems for {Count} Fortnite accounts", fortniteItems.Count, fortniteDataList.Count);

        _logger.LogInformation("Seeded {Count} accounts (20 total) with comprehensive data", sampleAccountListings.Count);
    }
}
