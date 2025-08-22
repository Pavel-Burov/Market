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
                Title = "Fortnite Balanced Account",
                Description = "Fortnite account with 6 premium cosmetics including 1 outfits, 1 pickaxes, 4 emotes.",
                Price = 111.25m,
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
                Description = "Fortnite account with 10 premium cosmetics including 7 outfits, 1 gliders, 2 emotes.",
                Price = 137.31m,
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
                Title = "Fortnite Balanced Account",
                Description = "Fortnite account with 7 premium cosmetics including 2 outfits, 1 backpacks, 2 pickaxes, 1 wraps, 1 emotes.",
                Price = 88.7m,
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
                Description = "Fortnite account with 9 premium cosmetics including 1 outfits, 3 backpacks, 1 wraps, 4 emotes.",
                Price = 125.35m,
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
                Description = "Fortnite account with 6 premium cosmetics including 5 outfits, 1 emotes.",
                Price = 94.27m,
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
                Title = "Fortnite Balanced Account",
                Description = "Fortnite account with 10 premium cosmetics including 7 outfits, 1 backpacks, 1 pickaxes, 1 gliders.",
                Price = 134.54m,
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
                Description = "Fortnite account with 9 premium cosmetics including 2 outfits, 2 backpacks, 1 pickaxes, 1 gliders, 3 emotes.",
                Price = 140.87m,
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
                Title = "Fortnite Balanced Account",
                Description = "Fortnite account with 11 premium cosmetics including 5 outfits, 1 backpacks, 2 pickaxes, 2 gliders, 1 emotes.",
                Price = 166.84m,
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
                Description = "Epic Games Store account with premium games library.",
                Price = 123.81m,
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
                Title = "Epic Games Premium Collection",
                Description = "Epic Games Store account with premium games library.",
                Price = 122.52m,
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
                Title = "Epic Games Premium Collection",
                Description = "Epic Games Store account with premium games library.",
                Price = 67.91m,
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
                Title = "Fortnite Balanced Account",
                Description = "Fortnite account with 12 premium cosmetics including 5 outfits, 1 backpacks, 2 pickaxes, 1 gliders, 3 emotes.",
                Price = 204.25m,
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
                Description = "Fortnite account with 9 premium cosmetics including 4 outfits, 2 backpacks, 2 pickaxes, 1 gliders.",
                Price = 168.89m,
                Category = AccountCategory.Fortnite,
                Status = AccountStatus.Active,
                IsNegotiable = false,
                IsFeatured = false,
                SellerId = seller.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Tags = new List<Tag>()
            }
        };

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
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[2].Id,
            FortniteValue = 94.56m,
            TotalItems = 6,
            OutfitCount = 1,
            BackpackCount = 0,
            PickaxeCount = 1,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 4,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 1},
                {"backpack", 0},
                {"pickaxe", 1},
                {"glider", 0},
                {"wrap", 0},
                {"emote", 4}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[3].Id,
            FortniteValue = 116.71m,
            TotalItems = 10,
            OutfitCount = 7,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 1,
            WrapCount = 0,
            EmoteCount = 2,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 7},
                {"backpack", 0},
                {"pickaxe", 0},
                {"glider", 1},
                {"wrap", 0},
                {"emote", 2}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[4].Id,
            FortniteValue = 75.39m,
            TotalItems = 7,
            OutfitCount = 2,
            BackpackCount = 1,
            PickaxeCount = 2,
            GliderCount = 0,
            WrapCount = 1,
            EmoteCount = 1,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 2},
                {"backpack", 1},
                {"pickaxe", 2},
                {"glider", 0},
                {"wrap", 1},
                {"emote", 1}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[5].Id,
            FortniteValue = 106.55m,
            TotalItems = 9,
            OutfitCount = 1,
            BackpackCount = 3,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 1,
            EmoteCount = 4,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 1},
                {"backpack", 3},
                {"pickaxe", 0},
                {"glider", 0},
                {"wrap", 1},
                {"emote", 4}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[6].Id,
            FortniteValue = 80.13m,
            TotalItems = 6,
            OutfitCount = 5,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 1,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 5},
                {"backpack", 0},
                {"pickaxe", 0},
                {"glider", 0},
                {"wrap", 0},
                {"emote", 1}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[7].Id,
            FortniteValue = 114.36m,
            TotalItems = 10,
            OutfitCount = 7,
            BackpackCount = 1,
            PickaxeCount = 1,
            GliderCount = 1,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 7},
                {"backpack", 1},
                {"pickaxe", 1},
                {"glider", 1},
                {"wrap", 0},
                {"emote", 0}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[8].Id,
            FortniteValue = 119.74m,
            TotalItems = 9,
            OutfitCount = 2,
            BackpackCount = 2,
            PickaxeCount = 1,
            GliderCount = 1,
            WrapCount = 0,
            EmoteCount = 3,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 2},
                {"backpack", 2},
                {"pickaxe", 1},
                {"glider", 1},
                {"wrap", 0},
                {"emote", 3}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[9].Id,
            FortniteValue = 141.81m,
            TotalItems = 11,
            OutfitCount = 5,
            BackpackCount = 1,
            PickaxeCount = 2,
            GliderCount = 2,
            WrapCount = 0,
            EmoteCount = 1,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 5},
                {"backpack", 1},
                {"pickaxe", 2},
                {"glider", 2},
                {"wrap", 0},
                {"emote", 1}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[13].Id,
            FortniteValue = 173.61m,
            TotalItems = 12,
            OutfitCount = 5,
            BackpackCount = 1,
            PickaxeCount = 2,
            GliderCount = 1,
            WrapCount = 0,
            EmoteCount = 3,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 5},
                {"backpack", 1},
                {"pickaxe", 2},
                {"glider", 1},
                {"wrap", 0},
                {"emote", 3}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[14].Id,
            FortniteValue = 143.56m,
            TotalItems = 9,
            OutfitCount = 4,
            BackpackCount = 2,
            PickaxeCount = 2,
            GliderCount = 1,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int>
            {
                {"outfit", 4},
                {"backpack", 2},
                {"pickaxe", 2},
                {"glider", 1},
                {"wrap", 0},
                {"emote", 0}
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Generate EpicAccountData for Epic Games accounts
        var epicDataList = new List<EpicAccountData>();
        epicDataList.Add(new EpicAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[10].Id,
            TotalValue = 123.81m,
            TotalGames = 7,
            Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys" },
            EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        epicDataList.Add(new EpicAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[11].Id,
            TotalValue = 122.52m,
            TotalGames = 14,
            Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys" },
            EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        epicDataList.Add(new EpicAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[12].Id,
            TotalValue = 67.91m,
            TotalGames = 16,
            Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys" },
            EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await _context.EpicAccountData.AddRangeAsync(epicDataList);

        // Generate FortniteItems with all types
        var fortniteItems = new List<FortniteItem>();
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_Alien_Robot",
            Name = "Trespasser Defector",
            Rarity = "uncommon",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_alien_robot/icon.png",
            Description = "Invader no more.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_AntiPesto",
            Name = "Agent Weaver",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antipesto/icon.png",
            Description = "Draw them into your web.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_Amour",
            Name = "Folly",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_amour/icon.png",
            Description = "Fool for love.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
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
            ItemId = "Character_ApplePound",
            Name = "Toji Fushiguro",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_applepound/icon.png",
            Description = "The infamous Sorcerer Killer.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_AnglePatch_Lodge",
            Name = "Doom",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_lodge/icon.png",
            Description = "DOOM above all!",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_AntiZappo",
            Name = "Agent Webb",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antizappo/icon.png",
            Description = "Weave a dangerous game.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Pickaxe_AgentRoguePoison",
            Name = "Reckoner's Blades",
            Rarity = "uncommon",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_agentroguepoison/icon.png",
            Description = "Eye am always watching.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Pickaxe_AbstractMirror",
            Name = "Stun Knife",
            Rarity = "gaminglegends",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_abstractmirror/icon.png",
            Description = "An absolutely stunning knife.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Wrap_005_CarbonFiber",
            Name = "Carbon & Gold",
            Rarity = "rare",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_005_carbonfiber/icon.png",
            Description = "Show your style.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Character_AirKringle",
            Name = "Flakey the Snowbird",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_airkringle/icon.png",
            Description = "He's flying home for the holidays.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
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
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Character_AntiZappo",
            Name = "Agent Webb",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antizappo/icon.png",
            Description = "Weave a dangerous game.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Backpack_Alchemy_Guitar",
            Name = "Astral Eye",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_alchemy_guitar/icon.png",
            Description = "A shimmering transcendent harbinger of tone.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Backpack_AgileRug",
            Name = "Arc Counter",
            Rarity = "marvel",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_agilerug/icon.png",
            Description = "Proof that Tony Stark has a backbling.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Glider_AuraCop",
            Name = "Bullet Rider",
            Rarity = "epic",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_auracop/icon.png",
            Description = "Drop in bullet time.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "EID_Alfredo",
            Name = "Lil' Diplodoculus",
            Rarity = "icon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_alfredo/icon.png",
            Description = "3, 2, 1, drop it...",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[2].Id,
            ItemId = "Character_AntiPesto",
            Name = "Agent Weaver",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antipesto/icon.png",
            Description = "Draw them into your web.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[2].Id,
            ItemId = "Pickaxe_AgileRug",
            Name = "Iron Sledge",
            Rarity = "marvel",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_agilerug/icon.png",
            Description = "Expand the Iron Man arsenal.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[2].Id,
            ItemId = "EID_AirGuitar",
            Name = "Air Shredder",
            Rarity = "rare",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_airguitar/icon.png",
            Description = "The guitar is in your mind.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[2].Id,
            ItemId = "EID_AbstractMirror",
            Name = "!",
            Rarity = "gaminglegends",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_abstractmirror/icon.png",
            Description = "Found you!",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[2].Id,
            ItemId = "EID_Aerobics",
            Name = "Work It Out",
            Rarity = "rare",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_aerobics/icon.png",
            Description = "Break a sweat.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[2].Id,
            ItemId = "EID_Afterparty",
            Name = "Disco (Surf Curse)",
            Rarity = "icon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_afterparty/icon.png",
            Description = "Let the disco move through you.",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Character_Amour",
            Name = "Folly",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_amour/icon.png",
            Description = "Fool for love.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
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
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Character_AirKringle",
            Name = "Flakey the Snowbird",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_airkringle/icon.png",
            Description = "He's flying home for the holidays.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Character_Apprentice",
            Name = "Nezumi",
            Rarity = "legendary",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_apprentice/icon.png",
            Description = "Master your power, before it masters you.",
            Value = 35.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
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
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Character_AllKnowing",
            Name = "Sinister Glare",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_allknowing/icon.png",
            Description = "He holds your fate in his hand.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Character_AntiZappo",
            Name = "Agent Webb",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antizappo/icon.png",
            Description = "Weave a dangerous game.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Duo_Umbrella",
            Name = "Duo Umbrella",
            Rarity = "common",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/duo_umbrella/icon.png",
            Description = "Duo Victory Umbrella.",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "EID_AgentSherbert",
            Name = "Count It!",
            Rarity = "rare",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_agentsherbert/icon.png",
            Description = "Looks like they're down for the count.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "EID_Accolades",
            Name = "Accolades",
            Rarity = "rare",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_accolades/icon.png",
            Description = "Soak it all in.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[4].Id,
            ItemId = "Character_AlmondSplash",
            Name = "Santa Dogg",
            Rarity = "icon",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_almondsplash/icon.png",
            Description = "Get ready for Snoop on the Stoop.",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[4].Id,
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
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[4].Id,
            ItemId = "Backpack_AgedChasm",
            Name = "Scorpius Ops Pack",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_agedchasm/icon.png",
            Description = "Ready for the perfect sting operation.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[4].Id,
            ItemId = "Pickaxe_Alchemy_Keytar",
            Name = "Jade Dragon Blade",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_alchemy_keytar/icon.png",
            Description = "Hit a lucky streak.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[4].Id,
            ItemId = "Pickaxe_AkimboEnvoy",
            Name = "Starbrite Slasher",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_akimboenvoy/icon.png",
            Description = "Shine brite as a falling star.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[4].Id,
            ItemId = "Wrap_017_DragonNinja",
            Name = "Dragon Scales",
            Rarity = "rare",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_017_dragonninja/icon.png",
            Description = "Show your style.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[4].Id,
            ItemId = "EID_AgentSherbert",
            Name = "Count It!",
            Rarity = "rare",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_agentsherbert/icon.png",
            Description = "Looks like they're down for the count.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Character_AnglePatch_Lodge",
            Name = "Doom",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_lodge/icon.png",
            Description = "DOOM above all!",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Backpack_2ChaosClothEmpty",
            Name = "PanelCloth_EmptyChaosCloth",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_2chaosclothempty/smallicon.png",
            Description = "null",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Backpack_AbstractMirror",
            Name = "Metal Gear Mk. II",
            Rarity = "gaminglegends",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_abstractmirror/icon.png",
            Description = "Backs you up on the battlefield.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Backpack_AirKringle",
            Name = "Flakey's Snowbag",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_airkringle/icon.png",
            Description = "It's full of snow! And... nope, just snow.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Wrap_017_DragonNinja",
            Name = "Dragon Scales",
            Rarity = "rare",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_017_dragonninja/icon.png",
            Description = "Show your style.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "EID_Afterparty_Sync_Follower",
            Name = "null",
            Rarity = "uncommon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_afterparty_sync_follower/icon.png",
            Description = "null",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "EID_AbstractMirror",
            Name = "!",
            Rarity = "gaminglegends",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_abstractmirror/icon.png",
            Description = "Found you!",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "EID_Afterparty_Sync",
            Name = "null",
            Rarity = "uncommon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_afterparty_sync/icon.png",
            Description = "null",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "EID_AirGuitar",
            Name = "Air Shredder",
            Rarity = "rare",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_airguitar/icon.png",
            Description = "The guitar is in your mind.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "Character_AkimboEnvoy",
            Name = "Brite Agent",
            Rarity = "uncommon",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_akimboenvoy/icon.png",
            Description = "Bold, brite, and ready for recon.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "Character_AllKnowing",
            Name = "Sinister Glare",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_allknowing/icon.png",
            Description = "He holds your fate in his hand.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "Character_AirKringle",
            Name = "Flakey the Snowbird",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_airkringle/icon.png",
            Description = "He's flying home for the holidays.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "Character_AnglePatch_Lodge",
            Name = "Doom",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_lodge/icon.png",
            Description = "DOOM above all!",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "Character_AntiPesto",
            Name = "Agent Weaver",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antipesto/icon.png",
            Description = "Draw them into your web.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "EID_Adoration",
            Name = "Cupid's Arrow",
            Rarity = "icon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_adoration/icon.png",
            Description = "Feel the love.",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Character_AkimboEnvoy",
            Name = "Brite Agent",
            Rarity = "uncommon",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_akimboenvoy/icon.png",
            Description = "Bold, brite, and ready for recon.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Character_AllKnowing",
            Name = "Sinister Glare",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_allknowing/icon.png",
            Description = "He holds your fate in his hand.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Character_AquaPeony",
            Name = "Tide Strider",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_aquapeony/icon.png",
            Description = "Ride the tides to victory.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Character_AgileRug",
            Name = "Iron Man",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agilerug/icon.png",
            Description = "I am Iron Man.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Character_Amour",
            Name = "Folly",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_amour/icon.png",
            Description = "Fool for love.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Character_ApplePound",
            Name = "Toji Fushiguro",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_applepound/icon.png",
            Description = "The infamous Sorcerer Killer.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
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
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Backpack_AccentWall",
            Name = "Lil Kraken",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_accentwall/icon.png",
            Description = "Awww, he just woke up!",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Pickaxe_Alchemy_Bass",
            Name = "Serpent's Eye",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_alchemy_bass/icon.png",
            Description = "Serpentine style with a venomous bite.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Glider_ArcticIceTalus",
            Name = "Red Ribbon Army Aircraft",
            Rarity = "rare",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_arcticicetalus/icon.png",
            Description = "Property of Red Ribbon Army.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "Character_AkimboEnvoy",
            Name = "Brite Agent",
            Rarity = "uncommon",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_akimboenvoy/icon.png",
            Description = "Bold, brite, and ready for recon.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "Character_ApplePound",
            Name = "Toji Fushiguro",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_applepound/icon.png",
            Description = "The infamous Sorcerer Killer.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "Backpack_AlmondSplash_Bass",
            Name = "Snoop's Holladizzle Bass",
            Rarity = "icon",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_almondsplash_bass/icon.png",
            Description = "Play the rhythm of the season.",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "Backpack_Alchemy_Drum",
            Name = "Potion Master",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_alchemy_drum/icon.png",
            Description = "Concoct a potent potion of mystical groves.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "DefaultPickaxe",
            Name = "Default Pickaxe",
            Rarity = "common",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/defaultpickaxe/icon.png",
            Description = "Perfectly unremarkable.",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "Glider_AquaPeony",
            Name = "Rescue Board",
            Rarity = "epic",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_aquapeony/icon.png",
            Description = "For daring shoreline rescues.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "EID_AcrobaticSuperhero",
            Name = "Ground Pound",
            Rarity = "uncommon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_acrobaticsuperhero/icon.png",
            Description = "Take it for a spin.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "EID_Alchemy_BZWS8",
            Name = "Heart-rizon",
            Rarity = "gaminglegends",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_alchemy_bzws8/icon.png",
            Description = "With love from the world of Horizon.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "EID_Adapter",
            Name = "you should see me in a crown",
            Rarity = "icon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_adapter/icon.png",
            Description = "see me.",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Character_AllKnowing",
            Name = "Sinister Glare",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_allknowing/icon.png",
            Description = "He holds your fate in his hand.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Character_AntiZappo",
            Name = "Agent Webb",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antizappo/icon.png",
            Description = "Weave a dangerous game.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Character_AnglePatch_Royal_NPC",
            Name = "TBD",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_royal_npc/icon.png",
            Description = "TBD",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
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
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Character_ApplePound",
            Name = "Toji Fushiguro",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_applepound/icon.png",
            Description = "The infamous Sorcerer Killer.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Backpack_AgedChasm",
            Name = "Scorpius Ops Pack",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_agedchasm/icon.png",
            Description = "Ready for the perfect sting operation.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Pickaxe_Alchemy_Drum",
            Name = "Potion Master",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_alchemy_drum/icon.png",
            Description = "Concoct a potent potion of mystical groves.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Pickaxe_AirKringle",
            Name = "Winter's Wand",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_airkringle/icon.png",
            Description = "Cast a spell of comfy winter.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Glider_ArcticIceTalus",
            Name = "Red Ribbon Army Aircraft",
            Rarity = "rare",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_arcticicetalus/icon.png",
            Description = "Property of Red Ribbon Army.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "Glider_ArcticIceBlue",
            Name = "Capsule No. 576",
            Rarity = "rare",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_arcticiceblue/icon.png",
            Description = "Property of Capsule Corporation.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[9].Id,
            ItemId = "EID_AirHorn",
            Name = "Air Horn",
            Rarity = "uncommon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_airhorn/icon.png",
            Description = "Subtle.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Character_Amour",
            Name = "Folly",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_amour/icon.png",
            Description = "Fool for love.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Character_AlmondSplash",
            Name = "Santa Dogg",
            Rarity = "icon",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_almondsplash/icon.png",
            Description = "Get ready for Snoop on the Stoop.",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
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
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Character_AnglePatch_Lodge",
            Name = "Doom",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_lodge/icon.png",
            Description = "DOOM above all!",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Character_AgileRug",
            Name = "Iron Man",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agilerug/icon.png",
            Description = "I am Iron Man.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Backpack_AllKnowing",
            Name = "Dark Grasp",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_allknowing/icon.png",
            Description = "Clutching at a grave power.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Pickaxe_Alchemy_Bass",
            Name = "Serpent's Eye",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_alchemy_bass/icon.png",
            Description = "Serpentine style with a venomous bite.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Pickaxe_AgentSherbert",
            Name = "Lucha Slashers",
            Rarity = "epic",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_agentsherbert/icon.png",
            Description = "Claw through the competition.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Glider_BengalBasher",
            Name = "Victory Vaunter",
            Rarity = "rare",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_bengalbasher/icon.png",
            Description = "Show them what a champion looks like.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "EID_Alfredo",
            Name = "Lil' Diplodoculus",
            Rarity = "icon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_alfredo/icon.png",
            Description = "3, 2, 1, drop it...",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "EID_Alchemy_BZWS8",
            Name = "Heart-rizon",
            Rarity = "gaminglegends",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_alchemy_bzws8/icon.png",
            Description = "With love from the world of Horizon.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "EID_AccentWall",
            Name = "Davy's Pipe Organ",
            Rarity = "uncommon",
            Type = "emote",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/eid_accentwall/icon.png",
            Description = "Play it loud enough for Calypso to hear.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Character_AnglePatch_Royal_NPC",
            Name = "TBD",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_royal_npc/icon.png",
            Description = "TBD",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Character_AntiZappo",
            Name = "Agent Webb",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_antizappo/icon.png",
            Description = "Weave a dangerous game.",
            Value = 20.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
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
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Character_Apprentice",
            Name = "Nezumi",
            Rarity = "legendary",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_apprentice/icon.png",
            Description = "Master your power, before it masters you.",
            Value = 35.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Backpack_AbstractMirror",
            Name = "Metal Gear Mk. II",
            Rarity = "gaminglegends",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_abstractmirror/icon.png",
            Description = "Backs you up on the battlefield.",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Backpack_AllKnowing",
            Name = "Dark Grasp",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_allknowing/icon.png",
            Description = "Clutching at a grave power.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Pickaxe_AgentRoguePoison",
            Name = "Reckoner's Blades",
            Rarity = "uncommon",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/pickaxe_agentroguepoison/icon.png",
            Description = "Eye am always watching.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "BoltonPickaxe",
            Name = "Close Shave",
            Rarity = "rare",
            Type = "pickaxe",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/boltonpickaxe/icon.png",
            Description = "A stylish pickaxe with bolt on tips.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Glider_BariumReboot32",
            Name = "Scarlet Longboard",
            Rarity = "rare",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/glider_bariumreboot32/icon.png",
            Description = "Cruise all the way to the top.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await _context.FortniteItems.AddRangeAsync(fortniteItems);

        await _context.FortniteAccountData.AddRangeAsync(fortniteDataList);

        // Add tags to listings  
        if (fullAccess != null)
        {
            foreach (var listing in sampleAccountListings)
            {
                listing.Tags.Add(fullAccess);
            }
        }

        await _context.AccountListings.AddRangeAsync(sampleAccountListings);
        _logger.LogInformation("Seeded {Count} accounts with all Fortnite item types", sampleAccountListings.Count);