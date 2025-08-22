// Simple replacement for SeedSampleAccountListingsAsync method
// Just the essential parts to get 20 working accounts with FortniteItems

        var sampleAccountListings = new List<AccountListing>
        {
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Premium - 5 Skins", Description = "Fortnite account with 5 premium skins.", Price = 91.95m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = true, IsFeatured = true, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Premium - 3 Skins", Description = "Fortnite account with 3 premium skins.", Price = 66.78m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Budget - 1 Skin", Description = "Fortnite account with 1 premium skins.", Price = 34.26m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = true, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Epic Games Collection", Description = "Epic Games Store account with premium games library.", Price = 148.42m, Category = AccountCategory.EpicGames, Status = AccountStatus.Active, IsNegotiable = true, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Premium - 4 Skins", Description = "Fortnite account with 4 premium skins.", Price = 87.69m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = true, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Premium - 3 Skins", Description = "Fortnite account with 3 premium skins.", Price = 60.47m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = true, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Epic Games Store", Description = "Epic Games Store account with premium games library.", Price = 50.08m, Category = AccountCategory.EpicGames, Status = AccountStatus.Active, IsNegotiable = true, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Budget - 2 Skins", Description = "Fortnite account with 2 premium skins.", Price = 44.17m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = true, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Budget - 2 Skins", Description = "Fortnite account with 2 premium skins.", Price = 58.07m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Starter", Description = "Fresh Fortnite account ready to start.", Price = 22.44m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = true, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Budget - 2 Skins", Description = "Fortnite account with 2 premium skins.", Price = 51.67m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Budget - 2 Skins", Description = "Fortnite account with 2 premium skins.", Price = 42.55m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = true, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Starter", Description = "Fresh Fortnite account ready to start.", Price = 26.35m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Budget - 2 Skins", Description = "Fortnite account with 2 premium skins.", Price = 56.25m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Premium - 3 Skins", Description = "Fortnite account with 3 premium skins.", Price = 64.19m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Premium - 5 Skins", Description = "Fortnite account with 5 premium skins.", Price = 82.76m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Epic Games Collection", Description = "Epic Games Store account with premium games library.", Price = 76.55m, Category = AccountCategory.EpicGames, Status = AccountStatus.Active, IsNegotiable = true, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() },
            new AccountListing { Id = Guid.NewGuid(), Title = "Fortnite Budget - 2 Skins", Description = "Fortnite account with 2 premium skins.", Price = 57.93m, Category = AccountCategory.Fortnite, Status = AccountStatus.Active, IsNegotiable = false, IsFeatured = false, SellerId = seller.Id, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, Tags = new List<Tag>() }
        };

        // Create FortniteAccountData for Fortnite accounts (simplified version)
        var fortniteDataList = new List<FortniteAccountData>
        {
            new FortniteAccountData { Id = Guid.NewGuid(), AccountListingId = sampleAccountListings[0].Id, FortniteValue = 82.76m, TotalItems = 5, OutfitCount = 5, TypeCounts = new Dictionary<string, int> { {"outfit", 5} }, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new FortniteAccountData { Id = Guid.NewGuid(), AccountListingId = sampleAccountListings[1].Id, FortniteValue = 60.10m, TotalItems = 3, OutfitCount = 3, TypeCounts = new Dictionary<string, int> { {"outfit", 3} }, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new FortniteAccountData { Id = Guid.NewGuid(), AccountListingId = sampleAccountListings[2].Id, FortniteValue = 30.83m, TotalItems = 1, OutfitCount = 1, TypeCounts = new Dictionary<string, int> { {"outfit", 1} }, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new FortniteAccountData { Id = Guid.NewGuid(), AccountListingId = sampleAccountListings[4].Id, FortniteValue = 78.92m, TotalItems = 4, OutfitCount = 4, TypeCounts = new Dictionary<string, int> { {"outfit", 4} }, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new FortniteAccountData { Id = Guid.NewGuid(), AccountListingId = sampleAccountListings[5].Id, FortniteValue = 54.42m, TotalItems = 3, OutfitCount = 3, TypeCounts = new Dictionary<string, int> { {"outfit", 3} }, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        // Create sample FortniteItems for testing (using real Fortnite API data)
        var fortniteItems = new List<FortniteItem>
        {
            new FortniteItem { Id = Guid.NewGuid(), FortniteAccountDataId = fortniteDataList[0].Id, ItemId = "Character_SnakeOps", Name = "Solid Snake", Rarity = "gaminglegends", Type = "outfit", IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_snakeops/icon.png", Value = 25.00m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new FortniteItem { Id = Guid.NewGuid(), FortniteAccountDataId = fortniteDataList[0].Id, ItemId = "Character_DavyJones", Name = "Davy Jones", Rarity = "epic", Type = "outfit", IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_davyjones/icon.png", Value = 25.00m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new FortniteItem { Id = Guid.NewGuid(), FortniteAccountDataId = fortniteDataList[1].Id, ItemId = "Character_ScorpiusOp", Name = "Scorpius Operative", Rarity = "epic", Type = "outfit", IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_scorpiusop/icon.png", Value = 25.00m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new FortniteItem { Id = Guid.NewGuid(), FortniteAccountDataId = fortniteDataList[2].Id, ItemId = "Character_Mariposa", Name = "Mariposa", Rarity = "epic", Type = "outfit", IconUrl = "https://fortnite-api.com/images/cosmetics/br/character_mariposa/icon.png", Value = 25.00m, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        // Add basic EpicAccountData for Epic Games accounts  
        var epicDataList = new List<EpicAccountData>
        {
            new EpicAccountData { Id = Guid.NewGuid(), AccountListingId = sampleAccountListings[3].Id, TotalValue = 148.42m, TotalGames = 12, Games = new List<string> { "Fortnite", "Rocket League", "Control" }, EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition" }, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new EpicAccountData { Id = Guid.NewGuid(), AccountListingId = sampleAccountListings[6].Id, TotalValue = 50.08m, TotalGames = 8, Games = new List<string> { "Fortnite", "Fall Guys", "Rocket League" }, EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Fall Guys", "Rocket League" }, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new EpicAccountData { Id = Guid.NewGuid(), AccountListingId = sampleAccountListings[16].Id, TotalValue = 76.55m, TotalGames = 10, Games = new List<string> { "Control", "Metro Exodus", "Hades" }, EpicGamesTitles = new List<string> { "Control Ultimate Edition", "Metro Exodus Gold", "Hades" }, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
        };

        // Add everything to context
        await _context.AccountListings.AddRangeAsync(sampleAccountListings);
        await _context.FortniteAccountData.AddRangeAsync(fortniteDataList);
        await _context.FortniteItems.AddRangeAsync(fortniteItems);
        await _context.EpicAccountData.AddRangeAsync(epicDataList);

        // Add tags
        if (fullAccess != null)
        {
            foreach (var listing in sampleAccountListings)
            {
                listing.Tags.Add(fullAccess);
            }
        }

        _logger.LogInformation("Seeded {Count} accounts with real Fortnite API data", sampleAccountListings.Count);

