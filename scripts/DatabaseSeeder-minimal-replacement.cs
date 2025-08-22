        var sampleAccountListings = new List<AccountListing>
        {
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Fortnite Premium Account",
                Description = "Fortnite account with 5 premium skins.",
                Price = 91.95m,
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
                Title = "Fortnite Premium Account",
                Description = "Fortnite account with 3 premium skins.",
                Price = 66.78m,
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
                Title = "Fortnite Budget Account",
                Description = "Fortnite account with 1 premium skins.",
                Price = 34.26m,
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
                Title = "Fortnite Premium Account",
                Description = "Fortnite account with 3 premium skins.",
                Price = 54.36m,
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
                Title = "Fortnite Budget Account",
                Description = "Fortnite account with 1 premium skins.",
                Price = 41.03m,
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
                Title = "Fortnite Premium Account",
                Description = "Fortnite account with 4 premium skins.",
                Price = 87.69m,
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
                Title = "Fortnite Premium Account",
                Description = "Fortnite account with 3 premium skins.",
                Price = 60.47m,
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
                Title = "Epic Games Premium Collection",
                Description = "Epic Games Store account with premium games library.",
                Price = 148.42m,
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
                Title = "Fortnite Budget Account",
                Description = "Fortnite account with 2 premium skins.",
                Price = 44.17m,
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
                Title = "Fortnite Budget Account",
                Description = "Fortnite account with 2 premium skins.",
                Price = 58.07m,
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
                Title = "Fortnite Starter Account",
                Description = "Fresh Fortnite account ready to start.",
                Price = 22.44m,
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
                Title = "Fortnite Budget Account",
                Description = "Fortnite account with 2 premium skins.",
                Price = 51.67m,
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
                Title = "Fortnite Budget Account",
                Description = "Fortnite account with 2 premium skins.",
                Price = 42.55m,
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
                Title = "Fortnite Starter Account",
                Description = "Fresh Fortnite account ready to start.",
                Price = 26.35m,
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
                Title = "Fortnite Budget Account",
                Description = "Fortnite account with 2 premium skins.",
                Price = 56.25m,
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
                Title = "Fortnite Premium Account",
                Description = "Fortnite account with 3 premium skins.",
                Price = 64.19m,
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
                Title = "Fortnite Premium Account",
                Description = "Fortnite account with 5 premium skins.",
                Price = 82.76m,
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
                Price = 50.08m,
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
                Price = 76.55m,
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
                Title = "Fortnite Budget Account",
                Description = "Fortnite account with 2 premium skins.",
                Price = 57.93m,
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
            FortniteValue = 82.76m,
            TotalItems = 5,
            OutfitCount = 5,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 5} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[1].Id,
            FortniteValue = 60.10m,
            TotalItems = 3,
            OutfitCount = 3,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 3} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[2].Id,
            FortniteValue = 30.83m,
            TotalItems = 1,
            OutfitCount = 1,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 1} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[3].Id,
            FortniteValue = 48.92m,
            TotalItems = 3,
            OutfitCount = 3,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 3} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[4].Id,
            FortniteValue = 36.93m,
            TotalItems = 1,
            OutfitCount = 1,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 1} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[5].Id,
            FortniteValue = 78.92m,
            TotalItems = 4,
            OutfitCount = 4,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 4} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[6].Id,
            FortniteValue = 54.42m,
            TotalItems = 3,
            OutfitCount = 3,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 3} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[8].Id,
            FortniteValue = 39.75m,
            TotalItems = 2,
            OutfitCount = 2,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 2} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[9].Id,
            FortniteValue = 52.26m,
            TotalItems = 2,
            OutfitCount = 2,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 2} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[10].Id,
            FortniteValue = 20.20m,
            TotalItems = 0,
            OutfitCount = 0,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 0} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[11].Id,
            FortniteValue = 46.50m,
            TotalItems = 2,
            OutfitCount = 2,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 2} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[12].Id,
            FortniteValue = 38.30m,
            TotalItems = 2,
            OutfitCount = 2,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 2} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[13].Id,
            FortniteValue = 23.72m,
            TotalItems = 0,
            OutfitCount = 0,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 0} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[14].Id,
            FortniteValue = 50.63m,
            TotalItems = 2,
            OutfitCount = 2,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 2} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[15].Id,
            FortniteValue = 57.77m,
            TotalItems = 3,
            OutfitCount = 3,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 3} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[16].Id,
            FortniteValue = 74.48m,
            TotalItems = 5,
            OutfitCount = 5,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 5} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteDataList.Add(new FortniteAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[19].Id,
            FortniteValue = 52.14m,
            TotalItems = 2,
            OutfitCount = 2,
            BackpackCount = 0,
            PickaxeCount = 0,
            GliderCount = 0,
            WrapCount = 0,
            EmoteCount = 0,
            TypeCounts = new Dictionary<string, int> { {"outfit", 2} },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        // Generate EpicAccountData for Epic Games accounts
        var epicDataList = new List<EpicAccountData>();
        epicDataList.Add(new EpicAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[7].Id,
            TotalValue = 148.42m,
            TotalGames = 6,
            Games = new List<string> { "Fortnite", "Rocket League", "Control" },
            EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        epicDataList.Add(new EpicAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[17].Id,
            TotalValue = 50.08m,
            TotalGames = 8,
            Games = new List<string> { "Fortnite", "Rocket League", "Control" },
            EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        epicDataList.Add(new EpicAccountData
        {
            Id = Guid.NewGuid(),
            AccountListingId = sampleAccountListings[18].Id,
            TotalValue = 76.55m,
            TotalGames = 11,
            Games = new List<string> { "Fortnite", "Rocket League", "Control" },
            EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await _context.EpicAccountData.AddRangeAsync(epicDataList);

        // Generate FortniteItems for accounts with skins
        var fortniteItems = new List<FortniteItem>();
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_ArcticBreeze",
            Name = "Agent Blanc",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticbreeze/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_AuraCop_Bullet",
            Name = "Outlaw Midas",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auracop_bullet/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_BananaAdventure",
            Name = "Adventure Peely",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bananaadventure/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_AirKringle",
            Name = "Flakey the Snowbird",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_airkringle/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Character_Ballerina",
            Name = "Snowdancer",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_ballerina/icon.png",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Character_AzureBlade",
            Name = "Iridia Vayne",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_azureblade/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Character_AuraCop_NPC",
            Name = "Outlaw Midas",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auracop_npc/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Character_AgedChasm",
            Name = "Scorpius Operative",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agedchasm/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[2].Id,
            ItemId = "Character_BasilStrong",
            Name = "Hulk",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_basilstrong/icon.png",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Character_AzureBlade",
            Name = "Iridia Vayne",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_azureblade/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Character_AlmondSplash",
            Name = "Santa Dogg",
            Rarity = "icon",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_almondsplash/icon.png",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[3].Id,
            ItemId = "Character_AstralLilac",
            Name = "Dex Diamond",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_astrallilac/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[4].Id,
            ItemId = "Character_AzureBlade",
            Name = "Iridia Vayne",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_azureblade/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Character_BananaAdventure",
            Name = "Adventure Peely",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bananaadventure/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Character_AuroraJump",
            Name = "Party Starter",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_aurorajump/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Character_AvocadoSeal",
            Name = "Kong",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_avocadoseal/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[5].Id,
            ItemId = "Character_BakerStep",
            Name = "Bebop",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_bakerstep/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "Character_AgileRug",
            Name = "Iron Man",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agilerug/icon.png",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "Character_AbstractMirror_Rogue",
            Name = "Solid Snake",
            Rarity = "gaminglegends",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[6].Id,
            ItemId = "Character_AzureBlade",
            Name = "Iridia Vayne",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_azureblade/icon.png",
            Value = 25.00m,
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
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[7].Id,
            ItemId = "Character_AvocadoSeal",
            Name = "Kong",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_avocadoseal/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "Character_AllKnowing",
            Name = "Sinister Glare",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_allknowing/icon.png",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[8].Id,
            ItemId = "Character_AgileRug",
            Name = "Iron Man",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agilerug/icon.png",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Character_BalletAssassin",
            Name = "Clara",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_balletassassin/icon.png",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[10].Id,
            ItemId = "Character_Apprentice",
            Name = "Nezumi",
            Rarity = "legendary",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_apprentice/icon.png",
            Value = 40.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Character_AuroraDart",
            Name = "Soirée",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_auroradart/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[11].Id,
            ItemId = "Character_ArcticIceBlue",
            Name = "Son Gohan",
            Rarity = "legendary",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_arcticiceblue/icon.png",
            Value = 40.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[13].Id,
            ItemId = "Character_BatterBoi",
            Name = "Doughberman",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_batterboi/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[13].Id,
            ItemId = "Character_AllKnowing",
            Name = "Sinister Glare",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_allknowing/icon.png",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[14].Id,
            ItemId = "Character_AgentSherbert",
            Name = "Mariposa",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_agentsherbert/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[14].Id,
            ItemId = "Character_AllKnowing",
            Name = "Sinister Glare",
            Rarity = "rare",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_allknowing/icon.png",
            Value = 15.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[14].Id,
            ItemId = "Character_AnodizedMetal",
            Name = "Haruka of the Masks",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anodizedmetal/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[15].Id,
            ItemId = "Character_AbstractMirror_Rogue",
            Name = "Solid Snake",
            Rarity = "gaminglegends",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_abstractmirror_rogue/icon.png",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[15].Id,
            ItemId = "Character_AutumnDelivery",
            Name = "Elowen",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_autumndelivery/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[15].Id,
            ItemId = "Character_ApplePound",
            Name = "Toji Fushiguro",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_applepound/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[15].Id,
            ItemId = "Character_BadCat",
            Name = "Bad Kit",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_badcat/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[15].Id,
            ItemId = "Character_AccentWall",
            Name = "Davy Jones",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_accentwall/icon.png",
            Value = 25.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[16].Id,
            ItemId = "Character_BasilStrong",
            Name = "Hulk",
            Rarity = "marvel",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_basilstrong/icon.png",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[16].Id,
            ItemId = "Character_AnglePatch_Royal_NPC",
            Name = "TBD",
            Rarity = "epic",
            Type = "outfit",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_anglepatch_royal_npc/icon.png",
            Value = 25.00m,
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
        _logger.LogInformation("Seeded {Count} accounts with real Fortnite API data", sampleAccountListings.Count);