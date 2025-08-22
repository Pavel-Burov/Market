const fs = require('fs');

function generateCompactDatabaseSeeder() {
    console.log('🔧 Generating compact DatabaseSeeder with 20 accounts...\n');
    
    // Load Fortnite data
    const fortniteData = JSON.parse(fs.readFileSync('fortnite-outfits.json', 'utf8'));
    const allOutfits = fortniteData.allOutfits;
    
    console.log(`📦 Loaded ${allOutfits.length} outfits from Fortnite API`);
    
    // Generate 20 accounts with varying numbers of skins (0-30 max to keep code manageable)
    const accounts = [];
    
    for (let i = 0; i < 20; i++) {
        const isFortniteAccount = Math.random() > 0.3; // 70% chance Fortnite, 30% Epic Games
        const skinCount = isFortniteAccount ? Math.floor(Math.random() * 31) : 0; // 0-30 for Fortnite, 0 for Epic
        
        accounts.push({
            id: i,
            category: isFortniteAccount ? 'Fortnite' : 'EpicGames',
            skinCount: skinCount,
            skins: getRandomSkins(allOutfits, skinCount),
            price: calculatePrice(skinCount, isFortniteAccount),
            title: generateTitle(skinCount, isFortniteAccount),
            description: generateDescription(skinCount, isFortniteAccount)
        });
    }
    
    console.log(`🎮 Generated ${accounts.length} accounts:`);
    accounts.forEach(acc => {
        console.log(`  ${acc.id}: ${acc.category} - ${acc.skinCount} skins - $${acc.price}`);
    });
    
    // Generate C# code for DatabaseSeeder method replacement
    const csharpCode = generateMethodReplacement(accounts);
    
    fs.writeFileSync('SeedSampleAccountListingsAsync-replacement.cs', csharpCode);
    console.log('\\n✅ Generated method replacement saved to SeedSampleAccountListingsAsync-replacement.cs');
    
    // Generate summary
    const summary = {
        totalAccounts: accounts.length,
        fortniteAccounts: accounts.filter(a => a.category === 'Fortnite').length,
        epicGamesAccounts: accounts.filter(a => a.category === 'EpicGames').length,
        totalSkins: accounts.reduce((sum, acc) => sum + acc.skinCount, 0),
        priceRange: {
            min: Math.min(...accounts.map(a => a.price)),
            max: Math.max(...accounts.map(a => a.price))
        }
    };
    
    console.log('\\n📊 Summary:');
    console.log(JSON.stringify(summary, null, 2));
}

function getRandomSkins(allOutfits, count) {
    if (count === 0) return [];
    
    const shuffled = [...allOutfits].sort(() => 0.5 - Math.random());
    return shuffled.slice(0, Math.min(count, allOutfits.length));
}

function calculatePrice(skinCount, isFortniteAccount) {
    if (!isFortniteAccount) {
        // Epic Games accounts - price based on game library value
        return Math.round((30 + Math.random() * 150) * 100) / 100;
    }
    
    // Fortnite accounts - price based on skin count and rarity
    const basePrice = skinCount * 3; // $3 per skin base
    const premiumMultiplier = 1 + (Math.random() * 1.5); // 1x to 2.5x multiplier
    return Math.round(basePrice * premiumMultiplier * 100) / 100;
}

function generateTitle(skinCount, isFortniteAccount) {
    if (!isFortniteAccount) {
        const epicTitles = [
            'Epic Games Premium Collection',
            'Epic Store Game Library', 
            'Epic Games Indie Bundle',
            'Epic Premium Game Account',
            'Epic Games Collector Edition'
        ];
        return epicTitles[Math.floor(Math.random() * epicTitles.length)];
    }
    
    if (skinCount === 0) {
        return 'Fortnite Starter Account - Clean Start';
    } else if (skinCount < 5) {
        return 'Fortnite Budget Account - Basic Skins';
    } else if (skinCount < 15) {
        return 'Fortnite Balanced Account - Good Collection';
    } else if (skinCount < 25) {
        return 'Fortnite Premium Account - Large Collection';
    } else {
        return 'Fortnite Elite Account - Massive Collection';
    }
}

function generateDescription(skinCount, isFortniteAccount) {
    if (!isFortniteAccount) {
        return 'Quality Epic Games Store account with premium game library. Full access to all purchased titles and DLCs.';
    }
    
    if (skinCount === 0) {
        return 'Fresh Fortnite account ready to start your collection. Perfect for new players who want a clean slate.';
    } else {
        return `Fortnite account with ${skinCount} premium skins and cosmetics. Includes rare and epic outfits for competitive play.`;
    }
}

function generateMethodReplacement(accounts) {
    let code = `    private async Task SeedSampleAccountListingsAsync()
    {
        // Auto-generated method with 20 accounts using real Fortnite API data
        // Generated on ${new Date().toISOString()}
        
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

`;
    
    // Generate AccountListings
    code += '        var sampleAccountListings = new List<AccountListing>\n        {\n';
    
    accounts.forEach((account, index) => {
        code += `            new AccountListing\n            {\n`;
        code += `                Id = Guid.NewGuid(),\n`;
        code += `                Title = "${account.title}",\n`;
        code += `                Description = "${account.description}",\n`;
        code += `                Price = ${account.price}m,\n`;
        code += `                Category = AccountCategory.${account.category},\n`;
        code += `                Status = AccountStatus.Active,\n`;
        code += `                IsNegotiable = ${Math.random() > 0.5 ? 'true' : 'false'},\n`;
        code += `                IsFeatured = ${Math.random() > 0.8 ? 'true' : 'false'},\n`;
        code += `                SellerId = seller.Id,\n`;
        code += `                CreatedAt = DateTime.UtcNow,\n`;
        code += `                UpdatedAt = DateTime.UtcNow,\n`;
        code += `                Tags = new List<Tag>()\n`;
        code += `            }${index < accounts.length - 1 ? ',' : ''}\n`;
    });
    
    code += '        };\n\n';
    
    // Generate FortniteAccountData  
    const fortniteAccounts = accounts.filter(a => a.category === 'Fortnite');
    if (fortniteAccounts.length > 0) {
        code += '        var fortniteDataList = new List<FortniteAccountData>\n        {\n';
        
        fortniteAccounts.forEach((account, index) => {
            const accountIndex = accounts.indexOf(account);
            code += `            new FortniteAccountData\n            {\n`;
            code += `                Id = Guid.NewGuid(),\n`;
            code += `                AccountListingId = sampleAccountListings[${accountIndex}].Id,\n`;
            code += `                FortniteValue = ${(account.price * 0.85).toFixed(2)}m,\n`;
            code += `                TotalItems = ${account.skinCount},\n`;
            code += `                OutfitCount = ${account.skinCount},\n`;
            code += `                BackpackCount = 0,\n`;
            code += `                PickaxeCount = 0,\n`;
            code += `                GliderCount = 0,\n`;
            code += `                WrapCount = 0,\n`;
            code += `                EmoteCount = 0,\n`;
            code += `                TypeCounts = new Dictionary<string, int>\n`;
            code += `                {\n`;
            code += `                    {"outfit", ${account.skinCount}},\n`;
            code += `                    {"backpack", 0},\n`;
            code += `                    {"pickaxe", 0},\n`;
            code += `                    {"glider", 0},\n`;
            code += `                    {"wrap", 0},\n`;
            code += `                    {"emote", 0}\n`;
            code += `                },\n`;
            code += `                CreatedAt = DateTime.UtcNow,\n`;
            code += `                UpdatedAt = DateTime.UtcNow\n`;
            code += `            }${index < fortniteAccounts.length - 1 ? ',' : ''}\n`;
        });
        
        code += '        };\n\n';
        code += '        await _context.FortniteAccountData.AddRangeAsync(fortniteDataList);\n\n';
    }
    
    // Generate EpicAccountData
    const epicAccounts = accounts.filter(a => a.category === 'EpicGames');
    if (epicAccounts.length > 0) {
        code += '        var epicDataList = new List<EpicAccountData>\n        {\n';
        
        epicAccounts.forEach((account, index) => {
            const accountIndex = accounts.indexOf(account);
            const gameCount = Math.floor(Math.random() * 15) + 5; // 5-19 games
            
            code += `            new EpicAccountData\n            {\n`;
            code += `                Id = Guid.NewGuid(),\n`;
            code += `                AccountListingId = sampleAccountListings[${accountIndex}].Id,\n`;
            code += `                TotalValue = ${account.price.toFixed(2)}m,\n`;
            code += `                TotalGames = ${gameCount},\n`;
            code += `                Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys", "Metro Exodus" },\n`;
            code += `                EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys", "Metro Exodus Gold Edition" },\n`;
            code += `                CreatedAt = DateTime.UtcNow,\n`;
            code += `                UpdatedAt = DateTime.UtcNow\n`;
            code += `            }${index < epicAccounts.length - 1 ? ',' : ''}\n`;
        });
        
        code += '        };\n\n';
        code += '        await _context.EpicAccountData.AddRangeAsync(epicDataList);\n\n';
    }
    
    // Generate FortniteItems (only for accounts with skins)
    const accountsWithSkins = fortniteAccounts.filter(acc => acc.skins.length > 0);
    if (accountsWithSkins.length > 0) {
        code += '        var fortniteItems = new List<FortniteItem>();\n\n';
        
        accountsWithSkins.forEach((account, accountIndex) => {
            const fortniteDataIndex = fortniteAccounts.indexOf(account);
            code += `        // Items for account ${accounts.indexOf(account)} (${account.skins.length} skins)\n`;
            code += `        var account${accounts.indexOf(account)}Items = new List<FortniteItem>\n        {\n`;
            
            account.skins.forEach((skin, skinIndex) => {
                const safeName = skin.name.replace(/"/g, '\\"').replace(/'/g, "\\'");
                const safeDescription = (skin.description || skin.name + ' outfit').replace(/"/g, '\\"').replace(/'/g, "\\'");
                
                code += `            new FortniteItem\n            {\n`;
                code += `                Id = Guid.NewGuid(),\n`;
                code += `                FortniteAccountDataId = fortniteDataList[${fortniteDataIndex}].Id,\n`;
                code += `                ItemId = "${skin.id}",\n`;
                code += `                Name = "${safeName}",\n`;
                code += `                Rarity = "${skin.rarity}",\n`;
                code += `                Type = "${skin.type}",\n`;
                code += `                IconUrl = "${skin.iconUrl}",\n`;
                code += `                Description = "${safeDescription}",\n`;
                code += `                Value = ${skin.setValue}.00m,\n`;
                code += `                CreatedAt = DateTime.UtcNow,\n`;
                code += `                UpdatedAt = DateTime.UtcNow\n`;
                code += `            }${skinIndex < account.skins.length - 1 ? ',' : ''}\n`;
            });
            
            code += '        };\n';
            code += `        fortniteItems.AddRange(account${accounts.indexOf(account)}Items);\n\n`;
        });
        
        code += '        await _context.FortniteItems.AddRangeAsync(fortniteItems);\n\n';
    }
    
    // Add tags and finish method
    code += `        // Add tags to listings\n`;
    code += `        if (rareSkins != null)\n`;
    code += `        {\n`;
    code += `            sampleAccountListings[0].Tags.Add(rareSkins);\n`;
    code += `        }\n`;
    code += `        if (battlePass != null)\n`;
    code += `        {\n`;
    code += `            sampleAccountListings[1].Tags.Add(battlePass);\n`;
    code += `        }\n`;
    code += `        if (fullAccess != null)\n`;
    code += `        {\n`;
    code += `            foreach (var listing in sampleAccountListings)\n`;
    code += `            {\n`;
    code += `                listing.Tags.Add(fullAccess);\n`;
    code += `            }\n`;
    code += `        }\n\n`;
    
    code += `        await _context.AccountListings.AddRangeAsync(sampleAccountListings);\n`;
    code += `        _logger.LogInformation("Seeded {Count} sample account listings with real Fortnite API data", sampleAccountListings.Count);\n`;
    code += `    }`;
    
    return code;
}

// Run the generator
generateCompactDatabaseSeeder();

