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

        var sampleAccountListings = new List<AccountListing>
        {
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Fortnite Premium Account - Large Collection",
                Description = "Fortnite account with 16 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 60.35m,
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
                Title = "Fortnite Premium Account - Large Collection",
                Description = "Fortnite account with 15 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 68.7m,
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
                Title = "Fortnite Balanced Account - Good Collection",
                Description = "Fortnite account with 8 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 41.96m,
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
                Title = "Fortnite Balanced Account - Good Collection",
                Description = "Fortnite account with 7 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 42.16m,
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
                Title = "Epic Store Game Library",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 94.52m,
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
                Title = "Fortnite Balanced Account - Good Collection",
                Description = "Fortnite account with 11 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 76.15m,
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
                Title = "Fortnite Balanced Account - Good Collection",
                Description = "Fortnite account with 6 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 31.08m,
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
                Title = "Epic Games Premium Collection",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 73.83m,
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
                Description = "Fortnite account with 16 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 87.02m,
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
                Title = "Epic Games Premium Collection",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 122.97m,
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
                Description = "Fortnite account with 5 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 27.7m,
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
                Title = "Fortnite Premium Account - Large Collection",
                Description = "Fortnite account with 21 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 135.59m,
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
                Price = 113.99m,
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
                Description = "Fortnite account with 26 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 136.42m,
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
                Title = "Fortnite Elite Account - Massive Collection",
                Description = "Fortnite account with 28 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 160.04m,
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
                Price = 132.42m,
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
                Description = "Fortnite account with 12 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 57.48m,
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
                Title = "Fortnite Elite Account - Massive Collection",
                Description = "Fortnite account with 26 premium skins and cosmetics. Includes rare and epic outfits for competitive play.",
                Price = 175.81m,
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
                Price = 83.77m,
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
                Title = "Epic Games Collector Edition",
                Description = "Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.",
                Price = 40.66m,
                Category = AccountCategory.EpicGames,
                Status = AccountStatus.Active,
                IsNegotiable = true,
                IsFeatured = false,
                SellerId = seller.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Tags = new List<Tag>()
            }
        };

        var fortniteDataList = new List<FortniteAccountData>
        {
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[0].Id,
                FortniteValue = 51.30m,
                TotalItems = 16,
                OutfitCount = 16,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 16},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[1].Id,
                FortniteValue = 58.40m,
                TotalItems = 15,
                OutfitCount = 15,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 15},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[2].Id,
                FortniteValue = 35.67m,
                TotalItems = 8,
                OutfitCount = 8,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 8},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[3].Id,
                FortniteValue = 35.84m,
                TotalItems = 7,
                OutfitCount = 7,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 7},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[5].Id,
                FortniteValue = 64.73m,
                TotalItems = 11,
                OutfitCount = 11,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 11},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[6].Id,
                FortniteValue = 26.42m,
                TotalItems = 6,
                OutfitCount = 6,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 6},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[8].Id,
                FortniteValue = 73.97m,
                TotalItems = 16,
                OutfitCount = 16,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 16},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[10].Id,
                FortniteValue = 23.54m,
                TotalItems = 5,
                OutfitCount = 5,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 5},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[11].Id,
                FortniteValue = 115.25m,
                TotalItems = 21,
                OutfitCount = 21,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 21},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[13].Id,
                FortniteValue = 115.96m,
                TotalItems = 26,
                OutfitCount = 26,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 26},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[14].Id,
                FortniteValue = 136.03m,
                TotalItems = 28,
                OutfitCount = 28,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 28},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[16].Id,
                FortniteValue = 48.86m,
                TotalItems = 12,
                OutfitCount = 12,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 12},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[17].Id,
                FortniteValue = 149.44m,
                TotalItems = 26,
                OutfitCount = 26,
                BackpackCount = 0,
                PickaxeCount = 0,
                GliderCount = 0,
                WrapCount = 0,
                EmoteCount = 0,
                TypeCounts = new Dictionary<string, int>
                {
                    {"outfit", 26},
                    {"backpack", 0},
                    {"pickaxe", 0},
                    {"glider", 0},
                    {"wrap", 0},
                    {"emote", 0}
                },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        await _context.FortniteAccountData.AddRangeAsync(fortniteDataList);

        var epicDataList = new List<EpicAccountData>
        {
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[4].Id,
                TotalValue = 94.52m,
                TotalGames = 12,
                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "Metro Exodus" },
                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys", "Metro Exodus Gold Edition" },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[7].Id,
                TotalValue = 73.83m,
                TotalGames = 19,
                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "Metro Exodus" },
                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys", "Metro Exodus Gold Edition" },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[9].Id,
                TotalValue = 122.97m,
                TotalGames = 13,
                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "Metro Exodus" },
                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys", "Metro Exodus Gold Edition" },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[12].Id,
                TotalValue = 113.99m,
                TotalGames = 15,
                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "Metro Exodus" },
                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys", "Metro Exodus Gold Edition" },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[15].Id,
                TotalValue = 132.42m,
                TotalGames = 11,
                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "Metro Exodus" },
                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys", "Metro Exodus Gold Edition" },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[18].Id,
                TotalValue = 83.77m,
                TotalGames = 16,
                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "Metro Exodus" },
                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys", "Metro Exodus Gold Edition" },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountListingId = sampleAccountListings[19].Id,
                TotalValue = 40.66m,
                TotalGames = 14,
                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "Metro Exodus" },
                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys", "Metro Exodus Gold Edition" },
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        await _context.EpicAccountData.AddRangeAsync(epicDataList);

        var fortniteItems = new List<FortniteItem>();

        // Items for account 0 (16 skins)
        var account0Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_AnglePatch_Royal_NPC",
                Name = "TBD",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_royal_npc/icon.png",
                Description = "TBD",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BlueGlaze",
                Name = "Chase",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_blueglaze/icon.png",
                Description = "Pure of heart. Nerves of steel.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BananaCake",
                Name = "Island Adventure Peely",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bananacake/icon.png",
                Description = "The finest adventurer of the bunch.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_AkimboEnvoy",
                Name = "Brite Agent",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_akimboenvoy/icon.png",
                Description = "Bold, brite, and ready for recon.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BatterBoi",
                Name = "Doughberman",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_batterboi/icon.png",
                Description = "Rise with the dawn and lift \'til night.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_AuroraDart",
                Name = "Soirée",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auroradart/icon.png",
                Description = "Up all night.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_ArcticIceTalus",
                Name = "Piccolo",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticicetalus/icon.png",
                Description = "A calm, cool, and solitary Namekian fighter.",
                Value = 40.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BrakePedal",
                Name = "Young Adult Groot",
                Rarity = "marvel",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_brakepedal/icon.png",
                Description = "He loves you guys.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_AbstractMirror_Rogue",
                Name = "Solid Snake",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
                Description = "A master of stealth, unrivaled in covert ops.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BillyGold",
                Name = "Jax Spade",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_billygold/icon.png",
                Description = "His luck\'s never gonna run out.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_Booster",
                Name = "The Engineer",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_booster/icon.png",
                Description = "Create something masterful.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BlueMystery_Dark",
                Name = "Covert Cobalt",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bluemystery_dark/icon.png",
                Description = "When you need the best, call the best.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BengalBasher_Suit",
                Name = "Oscar",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bengalbasher_suit/icon.png",
                Description = "Nothing\'s gonna change his stripes.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BikeMold",
                Name = "Iron Man Mk 45",
                Rarity = "marvel",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bikemold/icon.png",
                Description = "The Avengers\' benefactor and creator of a gamma powered Battle Bus.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_CajunTaco",
                Name = "Marceline",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_cajuntaco/icon.png",
                Description = "Your favorite red-drinking vampire queen.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[0].Id,
                ItemId = "Character_BinGrass",
                Name = "Captain Phasma",
                Rarity = "starwars",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bingrass/icon.png",
                Description = "Loyal captain of the First Order.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account0Items);

        // Items for account 1 (15 skins)
        var account1Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_AshenMagnusSlant",
                Name = "Killswitch",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_ashenmagnusslant/icon.png",
                Description = "Tracker. Hunter. Eliminator.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_AbstractMirror_Rogue",
                Name = "Solid Snake",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
                Description = "A master of stealth, unrivaled in covert ops.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BandageNinjaFNCS",
                Name = "Champion Kuno",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bandageninjafncs/icon.png",
                Description = "Master the competition.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BuffCatCruise",
                Name = "Purradise Meowscles",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buffcatcruise/icon.png",
                Description = "From the catwalk to the boardwalk.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_CajunTaco",
                Name = "Marceline",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_cajuntaco/icon.png",
                Description = "Your favorite red-drinking vampire queen.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BerryTartBrunt",
                Name = "Rap Princess Ice Spice",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_berrytartbrunt/icon.png",
                Description = "She\'s coming for the crown.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BinGrass",
                Name = "Captain Phasma",
                Rarity = "starwars",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bingrass/icon.png",
                Description = "Loyal captain of the First Order.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BirdNestNavy",
                Name = "Streetwear Yuji Itadori",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_birdnestnavy/smallicon.png",
                Description = "Focused and ready to train.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BengalBasher_NPC",
                Name = "NPC",
                Rarity = "common",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bengalbasher_npc/smallicon.png",
                Description = "TBD",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_AkimboEnvoy",
                Name = "Brite Agent",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_akimboenvoy/icon.png",
                Description = "Bold, brite, and ready for recon.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_AnglePatch_Lodge",
                Name = "Doom",
                Rarity = "marvel",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_lodge/icon.png",
                Description = "DOOM above all!",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_Ballerina_Honey",
                Name = "Honeydancer",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_ballerina_honey/icon.png",
                Description = "Summer fairy of the fragrant fields.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BriteDino",
                Name = "Brite Hunter",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_britedino/icon.png",
                Description = "Hunt on the bright side.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BariumDemon",
                Name = "Keleritas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bariumdemon/icon.png",
                Description = "Speed demon. Literally.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[1].Id,
                ItemId = "Character_BoneMarrow",
                Name = "Crossheart",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bonemarrow/icon.png",
                Description = "Never skip a beat.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account1Items);

        // Items for account 2 (8 skins)
        var account2Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[2].Id,
                ItemId = "Character_AuroraJump",
                Name = "Party Starter",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_aurorajump/icon.png",
                Description = "Remember this feeling.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[2].Id,
                ItemId = "Character_BerryTartBrunt",
                Name = "Rap Princess Ice Spice",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_berrytartbrunt/icon.png",
                Description = "She\'s coming for the crown.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[2].Id,
                ItemId = "Character_BiscuitFluff",
                Name = "Pawline",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_biscuitfluff/icon.png",
                Description = "Have a bunderful day! Or else.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[2].Id,
                ItemId = "Character_ButterPlate",
                Name = "Mechagodzilla",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_butterplate/icon.png",
                Description = "An biomechanical anti-Titan weapon made by Apex Cybernetics.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[2].Id,
                ItemId = "Character_BraveBuildSuper",
                Name = "Rap Boy",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bravebuildsuper/icon.png",
                Description = "I came to save the game.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[2].Id,
                ItemId = "Character_AccentWall",
                Name = "Davy Jones",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_accentwall/icon.png",
                Description = "Infamous captain of the Flying Dutchman.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[2].Id,
                ItemId = "Character_BerryTartRiver",
                Name = "Ice Spice",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_berrytartriver/icon.png",
                Description = "Rap\'s rising princess.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[2].Id,
                ItemId = "Character_ButtonCase",
                Name = "Cody Rhodes",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buttoncase/icon.png",
                Description = "He finished his story for him and his family.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account2Items);

        // Items for account 3 (7 skins)
        var account3Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[3].Id,
                ItemId = "Character_Boredom",
                Name = "Remi",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_boredom/icon.png",
                Description = "He\'s got a little devil in him.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[3].Id,
                ItemId = "Character_Billy",
                Name = "A Goat",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_billy/icon.png",
                Description = "The GOATest of All Time.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[3].Id,
                ItemId = "Character_BirdNestNavy",
                Name = "Streetwear Yuji Itadori",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_birdnestnavy/smallicon.png",
                Description = "Focused and ready to train.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[3].Id,
                ItemId = "Character_Bites",
                Name = "Bytes",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bites/icon.png",
                Description = "Few survive the journey into darkness.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[3].Id,
                ItemId = "Character_ButtonCase",
                Name = "Cody Rhodes",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buttoncase/icon.png",
                Description = "He finished his story for him and his family.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[3].Id,
                ItemId = "Character_ButtonChild",
                Name = "Shadow Monks",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buttonchild/icon.png",
                Description = "Fear the monkey.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[3].Id,
                ItemId = "Character_BlueJet",
                Name = "Jun-Hwan",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bluejet/icon.png",
                Description = "Burn bright. Burn fast.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account3Items);

        // Items for account 5 (11 skins)
        var account5Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_BiscuitFluff",
                Name = "Pawline",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_biscuitfluff/icon.png",
                Description = "Have a bunderful day! Or else.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_AstralLilac",
                Name = "Dex Diamond",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_astrallilac/icon.png",
                Description = "A steely home run hero.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_AgentXKoi",
                Name = "Koi Striker Envoy",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agentxkoi/icon.png",
                Description = "The Koi will accept nothing less than the best.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_BandageNinjaFNCS",
                Name = "Champion Kuno",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bandageninjafncs/icon.png",
                Description = "Master the competition.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_AgentSherbert",
                Name = "Mariposa",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agentsherbert/icon.png",
                Description = "The daring Dynamo reinvented.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_ArcticBreeze",
                Name = "Agent Blanc",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticbreeze/icon.png",
                Description = "It\'s all in shades of black and white.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_BeetTread",
                Name = "Stormtrooper Samurai",
                Rarity = "starwars",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_beettread/icon.png",
                Description = "Vader\'s loyal, lethal foot soldiers.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_BalletAssassin",
                Name = "Clara",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_balletassassin/icon.png",
                Description = "Elegant and deadly.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_AuraCop_Bullet",
                Name = "Outlaw Midas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auracop_bullet/icon.png",
                Description = "A glittering, SHADOWy gunslinger.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_Apprentice",
                Name = "Nezumi",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_apprentice/icon.png",
                Description = "Master your power, before it masters you.",
                Value = 40.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[4].Id,
                ItemId = "Character_BattleHound_Fierce",
                Name = "Battle Tiger",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_battlehound_fierce/icon.png",
                Description = "Pounce into battle.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account5Items);

        // Items for account 6 (6 skins)
        var account6Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[5].Id,
                ItemId = "Character_BerryTartBrunt",
                Name = "Rap Princess Ice Spice",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_berrytartbrunt/icon.png",
                Description = "She\'s coming for the crown.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[5].Id,
                ItemId = "Character_AutumnDelivery",
                Name = "Elowen",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_autumndelivery/icon.png",
                Description = "Bound by fate. Driven by duty.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[5].Id,
                ItemId = "Character_AzureBlade",
                Name = "Iridia Vayne",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_azureblade/icon.png",
                Description = "Shine brighter than those who would defy you.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[5].Id,
                ItemId = "Character_Billy",
                Name = "A Goat",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_billy/icon.png",
                Description = "The GOATest of All Time.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[5].Id,
                ItemId = "Character_BinGrass",
                Name = "Captain Phasma",
                Rarity = "starwars",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bingrass/icon.png",
                Description = "Loyal captain of the First Order.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[5].Id,
                ItemId = "Character_BirdNest",
                Name = "Yuji Itadori",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_birdnest/smallicon.png",
                Description = "Talent like his has not been seen in a thousand years.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account6Items);

        // Items for account 8 (16 skins)
        var account8Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BatterBoi",
                Name = "Doughberman",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_batterboi/icon.png",
                Description = "Rise with the dawn and lift \'til night.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_AkimboEnvoy",
                Name = "Brite Agent",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_akimboenvoy/icon.png",
                Description = "Bold, brite, and ready for recon.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_AvocadoSeal",
                Name = "Kong",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_avocadoseal/icon.png",
                Description = "King of the Hollow Earth and Great Apes.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BadCat",
                Name = "Bad Kit",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_badcat/icon.png",
                Description = "He\'s one bad mecha-kitty.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BikeMold",
                Name = "Iron Man Mk 45",
                Rarity = "marvel",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bikemold/icon.png",
                Description = "The Avengers\' benefactor and creator of a gamma powered Battle Bus.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_Ballerina_Honey",
                Name = "Honeydancer",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_ballerina_honey/icon.png",
                Description = "Summer fairy of the fragrant fields.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_AuraCop_NPC",
                Name = "Outlaw Midas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auracop_npc/icon.png",
                Description = "A glittering, SHADOWy gunslinger.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BestDressedFNCS",
                Name = "Champion Stash\'d",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bestdressedfncs/icon.png",
                Description = "No one said winning it all was easy.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BuffBeak",
                Name = "Captain Talon",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buffbeak/icon.png",
                Description = "The eagle has landed.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_Ballerina",
                Name = "Snowdancer",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_ballerina/icon.png",
                Description = "Winter fairy of the northern climes.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BrightIon",
                Name = "Comet",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_brightion/icon.png",
                Description = "Live life in hyperdrive.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_AnglePatch_Royal_NPC",
                Name = "TBD",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_royal_npc/icon.png",
                Description = "TBD",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BlazerVeil",
                Name = "Antonia",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_blazerveil/smallicon.png",
                Description = "Destructive by design.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BiruFang",
                Name = "Core Knight Talus",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_birufang/icon.png",
                Description = "A kinetic heart, still bound by duty.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_BriteDino",
                Name = "Brite Hunter",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_britedino/icon.png",
                Description = "Hunt on the bright side.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[6].Id,
                ItemId = "Character_AccentWall",
                Name = "Davy Jones",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_accentwall/icon.png",
                Description = "Infamous captain of the Flying Dutchman.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account8Items);

        // Items for account 10 (5 skins)
        var account10Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[7].Id,
                ItemId = "Character_ButtonCase",
                Name = "Cody Rhodes",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buttoncase/icon.png",
                Description = "He finished his story for him and his family.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[7].Id,
                ItemId = "Character_BengalBasher_NPC",
                Name = "NPC",
                Rarity = "common",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bengalbasher_npc/smallicon.png",
                Description = "TBD",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[7].Id,
                ItemId = "Character_BoneMarrow",
                Name = "Crossheart",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bonemarrow/icon.png",
                Description = "Never skip a beat.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[7].Id,
                ItemId = "Character_AuraCop_NPC",
                Name = "Outlaw Midas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auracop_npc/icon.png",
                Description = "A glittering, SHADOWy gunslinger.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[7].Id,
                ItemId = "Character_AbstractMirror_Rogue",
                Name = "Solid Snake",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
                Description = "A master of stealth, unrivaled in covert ops.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account10Items);

        // Items for account 11 (21 skins)
        var account11Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AutumnDelivery",
                Name = "Elowen",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_autumndelivery/icon.png",
                Description = "Bound by fate. Driven by duty.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AuraCop_NPC",
                Name = "Outlaw Midas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auracop_npc/icon.png",
                Description = "A glittering, SHADOWy gunslinger.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_BlueMystery_Dark",
                Name = "Covert Cobalt",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bluemystery_dark/icon.png",
                Description = "When you need the best, call the best.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_ArcticIceTalus",
                Name = "Piccolo",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticicetalus/icon.png",
                Description = "A calm, cool, and solitary Namekian fighter.",
                Value = 40.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_BasilStrong",
                Name = "Hulk",
                Rarity = "marvel",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_basilstrong/icon.png",
                Description = "Monstrous alter ego of Dr. Bruce Banner.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AnglePatch_Lodge",
                Name = "Doom",
                Rarity = "marvel",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_lodge/icon.png",
                Description = "DOOM above all!",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AgedChasm",
                Name = "Scorpius Operative",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agedchasm/icon.png",
                Description = "Flawless and venomous.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_BentBaton",
                Name = "Haylee Skye",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bentbaton/icon.png",
                Description = "Make the crowd roar.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AntiPesto",
                Name = "Agent Weaver",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antipesto/icon.png",
                Description = "Draw them into your web.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AgentSherbert",
                Name = "Mariposa",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agentsherbert/icon.png",
                Description = "The daring Dynamo reinvented.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AntiZappo",
                Name = "Agent Webb",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antizappo/icon.png",
                Description = "Weave a dangerous game.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_BalletAssassin",
                Name = "Clara",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_balletassassin/icon.png",
                Description = "Elegant and deadly.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_Ballerina_Honey",
                Name = "Honeydancer",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_ballerina_honey/icon.png",
                Description = "Summer fairy of the fragrant fields.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_Ballerina",
                Name = "Snowdancer",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_ballerina/icon.png",
                Description = "Winter fairy of the northern climes.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AuroraDart",
                Name = "Soirée",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auroradart/icon.png",
                Description = "Up all night.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AuraCop_Bullet",
                Name = "Outlaw Midas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auracop_bullet/icon.png",
                Description = "A glittering, SHADOWy gunslinger.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_BadBear",
                Name = "Grriz",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_badbear/icon.png",
                Description = "They called him \"little.\" Big mistake.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_Alien_Robot",
                Name = "Trespasser Defector",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_alien_robot/icon.png",
                Description = "Invader no more.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_AlmondSplash",
                Name = "Santa Dogg",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_almondsplash/icon.png",
                Description = "Get ready for Snoop on the Stoop.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_BananaAdventure",
                Name = "Adventure Peely",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bananaadventure/icon.png",
                Description = "Ripe for an incredible journey.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[8].Id,
                ItemId = "Character_ArcticIceBlue",
                Name = "Son Gohan",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticiceblue/icon.png",
                Description = "Half Saiyan with immense hidden power, trained by Piccolo.",
                Value = 40.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account11Items);

        // Items for account 13 (26 skins)
        var account13Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BlowWire",
                Name = "Yulejacket",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_blowwire/icon.png",
                Description = "Frosty and fearless.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_Bountress",
                Name = "Saskia",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bountress/icon.png",
                Description = "You don\'t want to be on her list.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_Bites",
                Name = "Bytes",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bites/icon.png",
                Description = "Few survive the journey into darkness.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BlueJet",
                Name = "Jun-Hwan",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bluejet/icon.png",
                Description = "Burn bright. Burn fast.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BillyGold",
                Name = "Jax Spade",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_billygold/icon.png",
                Description = "His luck\'s never gonna run out.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_AvocadoSeal",
                Name = "Kong",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_avocadoseal/icon.png",
                Description = "King of the Hollow Earth and Great Apes.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_AbstractMirror_Rogue",
                Name = "Solid Snake",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
                Description = "A master of stealth, unrivaled in covert ops.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_AnglePatch_Royal_NPC",
                Name = "TBD",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_royal_npc/icon.png",
                Description = "TBD",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_ByteGear",
                Name = "The Ron-troller",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bytegear/icon.png",
                Description = "The ultimate gamer\'s final form.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_AllKnowing",
                Name = "Sinister Glare",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_allknowing/icon.png",
                Description = "He holds your fate in his hand.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_ButterPlate",
                Name = "Mechagodzilla",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_butterplate/icon.png",
                Description = "An biomechanical anti-Titan weapon made by Apex Cybernetics.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BrightBionic",
                Name = "Luminary Hypatia",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_brightbionic/icon.png",
                Description = "A captain traversing through digital space and time.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_Boredom",
                Name = "Remi",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_boredom/icon.png",
                Description = "He\'s got a little devil in him.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_Alien_Robot",
                Name = "Trespasser Defector",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_alien_robot/icon.png",
                Description = "Invader no more.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_AccentWall",
                Name = "Davy Jones",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_accentwall/icon.png",
                Description = "Infamous captain of the Flying Dutchman.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_Booster",
                Name = "The Engineer",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_booster/icon.png",
                Description = "Create something masterful.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BraveBuildSuper",
                Name = "Rap Boy",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bravebuildsuper/icon.png",
                Description = "I came to save the game.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BunnyBR",
                Name = "Miss Bunny Penny",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bunnybr/icon.png",
                Description = "Spring into action. Save the world!",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BlingHearts_NPC",
                Name = "null",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_blinghearts_npc/smallicon.png",
                Description = "TBD",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BananaAdventure",
                Name = "Adventure Peely",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bananaadventure/icon.png",
                Description = "Ripe for an incredible journey.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BestDressedFNCS",
                Name = "Champion Stash\'d",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bestdressedfncs/icon.png",
                Description = "No one said winning it all was easy.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BlueGlaze",
                Name = "Chase",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_blueglaze/icon.png",
                Description = "Pure of heart. Nerves of steel.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BlondeJaw",
                Name = "Godzilla Evolved",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_blondejaw/icon.png",
                Description = "King of the Monsters.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_ButtonCase",
                Name = "Cody Rhodes",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buttoncase/icon.png",
                Description = "He finished his story for him and his family.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BariumDemon",
                Name = "Keleritas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bariumdemon/icon.png",
                Description = "Speed demon. Literally.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[9].Id,
                ItemId = "Character_BirdNestNavy",
                Name = "Streetwear Yuji Itadori",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_birdnestnavy/smallicon.png",
                Description = "Focused and ready to train.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account13Items);

        // Items for account 14 (28 skins)
        var account14Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BlueJet",
                Name = "Jun-Hwan",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bluejet/icon.png",
                Description = "Burn bright. Burn fast.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BionicKitty",
                Name = "Neko-RX1",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bionickitty/icon.png",
                Description = "Initiate M.E.O.W. protocol.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_ArcticIceTalus",
                Name = "Piccolo",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticicetalus/icon.png",
                Description = "A calm, cool, and solitary Namekian fighter.",
                Value = 40.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BestDressedFNCS",
                Name = "Champion Stash\'d",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bestdressedfncs/icon.png",
                Description = "No one said winning it all was easy.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BuffCatCruise",
                Name = "Purradise Meowscles",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buffcatcruise/icon.png",
                Description = "From the catwalk to the boardwalk.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_AuroraDart",
                Name = "Soirée",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auroradart/icon.png",
                Description = "Up all night.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BirdNest",
                Name = "Yuji Itadori",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_birdnest/smallicon.png",
                Description = "Talent like his has not been seen in a thousand years.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BerryTartRiver",
                Name = "Ice Spice",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_berrytartriver/icon.png",
                Description = "Rap\'s rising princess.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_Ballerina_Honey",
                Name = "Honeydancer",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_ballerina_honey/icon.png",
                Description = "Summer fairy of the fragrant fields.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BariumDemon",
                Name = "Keleritas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bariumdemon/icon.png",
                Description = "Speed demon. Literally.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BrightBionic",
                Name = "Luminary Hypatia",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_brightbionic/icon.png",
                Description = "A captain traversing through digital space and time.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_AuraCop_NPC",
                Name = "Outlaw Midas",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auracop_npc/icon.png",
                Description = "A glittering, SHADOWy gunslinger.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_AlmondSplash",
                Name = "Santa Dogg",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_almondsplash/icon.png",
                Description = "Get ready for Snoop on the Stoop.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_AkimboEnvoy",
                Name = "Brite Agent",
                Rarity = "uncommon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_akimboenvoy/icon.png",
                Description = "Bold, brite, and ready for recon.",
                Value = 10.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_AgileRug",
                Name = "Iron Man",
                Rarity = "marvel",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agilerug/icon.png",
                Description = "I am Iron Man.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BengalBasher_NPC",
                Name = "NPC",
                Rarity = "common",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bengalbasher_npc/smallicon.png",
                Description = "TBD",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_Apprentice",
                Name = "Nezumi",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_apprentice/icon.png",
                Description = "Master your power, before it masters you.",
                Value = 40.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BerryTartBrunt",
                Name = "Rap Princess Ice Spice",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_berrytartbrunt/icon.png",
                Description = "She\'s coming for the crown.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BattleHound_Fierce",
                Name = "Battle Tiger",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_battlehound_fierce/icon.png",
                Description = "Pounce into battle.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_ButterPlate",
                Name = "Mechagodzilla",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_butterplate/icon.png",
                Description = "An biomechanical anti-Titan weapon made by Apex Cybernetics.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BrainMatter",
                Name = "Bianca Belair",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_brainmatter/smallicon.png",
                Description = "The EST of WWE.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BionicSmoke",
                Name = "Carey",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bionicsmoke/icon.png",
                Description = "Build your victory on the fly.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_AgedChasm",
                Name = "Scorpius Operative",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agedchasm/icon.png",
                Description = "Flawless and venomous.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_ArcticBreeze",
                Name = "Agent Blanc",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticbreeze/icon.png",
                Description = "It\'s all in shades of black and white.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BiruFang",
                Name = "Core Knight Talus",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_birufang/icon.png",
                Description = "A kinetic heart, still bound by duty.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_CafeStove",
                Name = "Kikoru Shinomiya",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_cafestove/icon.png",
                Description = "A highly regarded warrior in Kaiju Neutralization.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_AutumnDelivery",
                Name = "Elowen",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_autumndelivery/icon.png",
                Description = "Bound by fate. Driven by duty.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[10].Id,
                ItemId = "Character_BraveBuildSuper",
                Name = "Rap Boy",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bravebuildsuper/icon.png",
                Description = "I came to save the game.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account14Items);

        // Items for account 16 (12 skins)
        var account16Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BandageNinjaFNCS",
                Name = "Champion Kuno",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bandageninjafncs/icon.png",
                Description = "Master the competition.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_AzureBlade",
                Name = "Iridia Vayne",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_azureblade/icon.png",
                Description = "Shine brighter than those who would defy you.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BattleHound_Fierce",
                Name = "Battle Tiger",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_battlehound_fierce/icon.png",
                Description = "Pounce into battle.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BentBaton",
                Name = "Haylee Skye",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bentbaton/icon.png",
                Description = "Make the crowd roar.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BadCat",
                Name = "Bad Kit",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_badcat/icon.png",
                Description = "He\'s one bad mecha-kitty.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BraveBuildSuper",
                Name = "Rap Boy",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bravebuildsuper/icon.png",
                Description = "I came to save the game.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_AbstractMirror_Rogue",
                Name = "Solid Snake",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
                Description = "A master of stealth, unrivaled in covert ops.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BerryTartBrunt",
                Name = "Rap Princess Ice Spice",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_berrytartbrunt/icon.png",
                Description = "She\'s coming for the crown.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_AntiPesto",
                Name = "Agent Weaver",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antipesto/icon.png",
                Description = "Draw them into your web.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BurntBagel",
                Name = "Pumpkin King",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_burntbagel/icon.png",
                Description = "Make way for the king of the pumpkin patch.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BasilStrong",
                Name = "Hulk",
                Rarity = "marvel",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_basilstrong/icon.png",
                Description = "Monstrous alter ego of Dr. Bruce Banner.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[11].Id,
                ItemId = "Character_BlueMystery_Dark",
                Name = "Covert Cobalt",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bluemystery_dark/icon.png",
                Description = "When you need the best, call the best.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account16Items);

        // Items for account 17 (26 skins)
        var account17Items = new List<FortniteItem>
        {
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_AnodizedMetal",
                Name = "Haruka of the Masks",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anodizedmetal/icon.png",
                Description = "Never reveal your true face.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BerryTartRiver",
                Name = "Ice Spice",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_berrytartriver/icon.png",
                Description = "Rap\'s rising princess.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BadCat",
                Name = "Bad Kit",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_badcat/icon.png",
                Description = "He\'s one bad mecha-kitty.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BiruFang",
                Name = "Core Knight Talus",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_birufang/icon.png",
                Description = "A kinetic heart, still bound by duty.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_AuroraJump",
                Name = "Party Starter",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_aurorajump/icon.png",
                Description = "Remember this feeling.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_AuroraDart",
                Name = "Soirée",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auroradart/icon.png",
                Description = "Up all night.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BraveBuild",
                Name = "Marshall Never More",
                Rarity = "icon",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bravebuild/icon.png",
                Description = "The sharper, but not gentler Eminem.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BlueJet",
                Name = "Jun-Hwan",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bluejet/icon.png",
                Description = "Burn bright. Burn fast.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BrightDisk",
                Name = "Heroic Hope",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_brightdisk/icon.png",
                Description = "See a brighter future.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BrightIon",
                Name = "Comet",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_brightion/icon.png",
                Description = "Live life in hyperdrive.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_AstralLilac",
                Name = "Dex Diamond",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_astrallilac/icon.png",
                Description = "A steely home run hero.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_AnglePatch_Royal_NPC",
                Name = "TBD",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_royal_npc/icon.png",
                Description = "TBD",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BillyGold",
                Name = "Jax Spade",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_billygold/icon.png",
                Description = "His luck\'s never gonna run out.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BadBear",
                Name = "Grriz",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_badbear/icon.png",
                Description = "They called him \"little.\" Big mistake.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_Billy",
                Name = "A Goat",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_billy/icon.png",
                Description = "The GOATest of All Time.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BoneMarrow",
                Name = "Crossheart",
                Rarity = "rare",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bonemarrow/icon.png",
                Description = "Never skip a beat.",
                Value = 15.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BrawnyBass",
                Name = "Fish Thicc",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_brawnybass/smallicon.png",
                Description = "More ripped than the tide.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_Bountress",
                Name = "Saskia",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bountress/icon.png",
                Description = "You don\'t want to be on her list.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_ApplePound",
                Name = "Toji Fushiguro",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_applepound/icon.png",
                Description = "The infamous Sorcerer Killer.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_Apprentice",
                Name = "Nezumi",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_apprentice/icon.png",
                Description = "Master your power, before it masters you.",
                Value = 40.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BoomShot_Blam",
                Name = "Dynamo TNTina",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_boomshot_blam/icon.png",
                Description = "Strike a match and light the fuse.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_ButtonChild",
                Name = "Shadow Monks",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_buttonchild/icon.png",
                Description = "Fear the monkey.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_AbstractMirror_Rogue",
                Name = "Solid Snake",
                Rarity = "gaminglegends",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
                Description = "A master of stealth, unrivaled in covert ops.",
                Value = 5.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BucketKick",
                Name = "Knightmare",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bucketkick/icon.png",
                Description = "Warrior of the midnight rift.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_ArcticIceTalus",
                Name = "Piccolo",
                Rarity = "legendary",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticicetalus/icon.png",
                Description = "A calm, cool, and solitary Namekian fighter.",
                Value = 40.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new FortniteItem
            {
                Id = Guid.NewGuid(),
                FortniteAccountDataId = fortniteDataList[12].Id,
                ItemId = "Character_BlondeJaw",
                Name = "Godzilla Evolved",
                Rarity = "epic",
                Type = "outfit",
                IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_blondejaw/icon.png",
                Description = "King of the Monsters.",
                Value = 25.00m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };
        fortniteItems.AddRange(account17Items);

        await _context.FortniteItems.AddRangeAsync(fortniteItems);

        // Add tags to listings
        if (rareSkins != null)
        {
            sampleAccountListings[0].Tags.Add(rareSkins);
        }
        if (battlePass != null)
        {
            sampleAccountListings[1].Tags.Add(battlePass);
        }
        if (fullAccess != null)
        {
            foreach (var listing in sampleAccountListings)
            {
                listing.Tags.Add(fullAccess);
            }
        }

        await _context.AccountListings.AddRangeAsync(sampleAccountListings);
        _logger.LogInformation("Seeded {Count} sample account listings with real Fortnite API data", sampleAccountListings.Count);
    }