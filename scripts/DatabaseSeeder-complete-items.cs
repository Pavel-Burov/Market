
        // Update FortniteAccountData counts to match actual items created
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
        // Generate FortniteItems with all types from real Fortnite API (COMPLETE VERSION)
        var fortniteItems = new List<FortniteItem>();
        
        // Account 0 items (3 outfits, 2 pickaxes, 2 wraps, 2 gliders, 1 backpack, 1 emote)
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
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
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
            FortniteAccountDataId = fortniteDataList[0].Id,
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
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "ChillyFabric",
            Name = "Aurora Royale",
            Rarity = "uncommon",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/chillyfabric/icon.png",
            Description = "Show your style.",
            Value = 8.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Wrap_001_ArcticCamo",
            Name = "Arctic Camo",
            Rarity = "rare",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_001_arcticcamo/icon.png",
            Description = "Show your style.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "DefaultGlider",
            Name = "Glider",
            Rarity = "common",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/defaultglider/icon.png",
            Description = "Standard Battle Glider.",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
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
            FortniteAccountDataId = fortniteDataList[0].Id,
            ItemId = "Backpack_1ChaosClothBaseSKM",
            Name = "PanelCloth_NoChaosCloth",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_1chaosclothbaseskm/smallicon.png",
            Description = "null",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[0].Id,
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

        // Account 1 items (2 outfits, 2 backpacks, 1 glider, 2 wraps, 1 emote)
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
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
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
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Backpack_3ChaosClothTest",
            Name = "Chaos Cloth Test Cape",
            Rarity = "rare",
            Type = "backpack",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/backpack_3chaosclothtest/icon.png",
            Description = "Based on Hela's Cape",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "FounderGlider",
            Name = "Founder's Glider",
            Rarity = "common",
            Type = "glider",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/founderglider/icon.png",
            Description = "Founder's exclusive!",
            Value = 5.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Wrap_002_HolidayGreen",
            Name = "Festive Paper",
            Rarity = "rare",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_002_holidaygreen/icon.png",
            Description = "Show your style.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
            ItemId = "Wrap_003_AnodizedRed",
            Name = "Ultra Red",
            Rarity = "rare",
            Type = "wrap",
            IconUrl = "https://fortnite-api.com/images/cosmetics/br/wrap_003_anodizedred/icon.png",
            Description = "Show your style.",
            Value = 12.00m,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        fortniteItems.Add(new FortniteItem
        {
            Id = Guid.NewGuid(),
            FortniteAccountDataId = fortniteDataList[1].Id,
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

        await _context.FortniteItems.AddRangeAsync(fortniteItems);
        
        _logger.LogInformation("Created {Count} FortniteItems with all 6 types", fortniteItems.Count);