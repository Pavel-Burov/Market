const fs = require('fs');

function generateDatabaseSeeder() {
    console.log('🔧 Generating DatabaseSeeder with 20 accounts...\n');
    
    // Load Fortnite data
    const fortniteData = JSON.parse(fs.readFileSync('fortnite-outfits.json', 'utf8'));
    const allOutfits = fortniteData.allOutfits;
    
    console.log(`📦 Loaded ${allOutfits.length} outfits from Fortnite API`);
    
    // Generate 20 accounts with varying numbers of skins (0-100)
    const accounts = [];
    
    for (let i = 0; i < 20; i++) {
        const isFortniteAccount = Math.random() > 0.3; // 70% chance Fortnite, 30% Epic Games
        const skinCount = isFortniteAccount ? Math.floor(Math.random() * 101) : Math.floor(Math.random() * 10); // 0-100 for Fortnite, 0-9 for Epic
        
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
    
    // Generate C# code for DatabaseSeeder
    const csharpCode = generateCSharpSeederCode(accounts);
    
    fs.writeFileSync('DatabaseSeeder-generated.cs', csharpCode);
    console.log('\\n✅ Generated DatabaseSeeder code saved to DatabaseSeeder-generated.cs');
    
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
        return Math.round((20 + Math.random() * 200) * 100) / 100;
    }
    
    // Fortnite accounts - price based on skin count and rarity
    const basePrice = skinCount * 2; // $2 per skin base
    const premiumMultiplier = 1 + (Math.random() * 2); // 1x to 3x multiplier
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
    } else if (skinCount < 10) {
        return 'Fortnite Budget Account - Basic Skins';
    } else if (skinCount < 30) {
        return 'Fortnite Balanced Account - Good Collection';
    } else if (skinCount < 60) {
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

function generateCSharpSeederCode(accounts) {
    let code = `// Auto-generated DatabaseSeeder code with 20 accounts
// Generated on ${new Date().toISOString()}

`;
    
    // Generate AccountListings
    code += 'var sampleAccountListings = new List<AccountListing>\n{\n';
    
    accounts.forEach((account, index) => {
        code += `    new AccountListing\n    {\n`;
        code += `        Id = Guid.NewGuid(),\n`;
        code += `        Title = "${account.title}",\n`;
        code += `        Description = "${account.description}",\n`;
        code += `        Price = ${account.price}m,\n`;
        code += `        Category = AccountCategory.${account.category},\n`;
        code += `        Status = AccountStatus.Active,\n`;
        code += `        IsNegotiable = ${Math.random() > 0.5 ? 'true' : 'false'},\n`;
        code += `        IsFeatured = ${Math.random() > 0.8 ? 'true' : 'false'},\n`;
        code += `        SellerId = seller.Id,\n`;
        code += `        CreatedAt = DateTime.UtcNow,\n`;
        code += `        UpdatedAt = DateTime.UtcNow,\n`;
        code += `        Tags = new List<Tag>()\n`;
        code += `    }${index < accounts.length - 1 ? ',' : ''}\n`;
    });
    
    code += '};\n\n';
    
    // Generate FortniteAccountData  
    const fortniteAccounts = accounts.filter(a => a.category === 'Fortnite');
    if (fortniteAccounts.length > 0) {
        code += 'var fortniteDataList = new List<FortniteAccountData>\n{\n';
        
        fortniteAccounts.forEach((account, index) => {
            const accountIndex = accounts.indexOf(account);
            code += `    new FortniteAccountData\n    {\n`;
            code += `        Id = Guid.NewGuid(),\n`;
            code += `        AccountListingId = sampleAccountListings[${accountIndex}].Id,\n`;
            code += `        FortniteValue = ${(account.price * 0.8).toFixed(2)}m,\n`;
            code += `        TotalItems = ${account.skinCount},\n`;
            code += `        OutfitCount = ${account.skinCount},\n`;
            code += `        BackpackCount = 0,\n`;
            code += `        PickaxeCount = 0,\n`;
            code += `        GliderCount = 0,\n`;
            code += `        WrapCount = 0,\n`;
            code += `        EmoteCount = 0,\n`;
            code += `        TypeCounts = new Dictionary<string, int>\n`;
            code += `        {\n`;
            code += `            {"outfit", ${account.skinCount}},\n`;
            code += `            {"backpack", 0},\n`;
            code += `            {"pickaxe", 0},\n`;
            code += `            {"glider", 0},\n`;
            code += `            {"wrap", 0},\n`;
            code += `            {"emote", 0}\n`;
            code += `        },\n`;
            code += `        CreatedAt = DateTime.UtcNow,\n`;
            code += `        UpdatedAt = DateTime.UtcNow\n`;
            code += `    }${index < fortniteAccounts.length - 1 ? ',' : ''}\n`;
        });
        
        code += '};\n\n';
    }
    
    // Generate EpicAccountData
    const epicAccounts = accounts.filter(a => a.category === 'EpicGames');
    if (epicAccounts.length > 0) {
        code += 'var epicDataList = new List<EpicAccountData>\n{\n';
        
        epicAccounts.forEach((account, index) => {
            const accountIndex = accounts.indexOf(account);
            const gameCount = Math.floor(Math.random() * 20) + 3; // 3-22 games
            
            code += `    new EpicAccountData\n    {\n`;
            code += `        Id = Guid.NewGuid(),\n`;
            code += `        AccountListingId = sampleAccountListings[${accountIndex}].Id,\n`;
            code += `        TotalValue = ${account.price.toFixed(2)}m,\n`;
            code += `        TotalGames = ${gameCount},\n`;
            code += `        Games = new List<string> { "Fortnite", "Rocket League", "Control", "Hades", "Fall Guys" },\n`;
            code += `        EpicGamesTitles = new List<string> { "Fortnite Battle Royale", "Rocket League", "Control Ultimate Edition", "Hades", "Fall Guys" },\n`;
            code += `        CreatedAt = DateTime.UtcNow,\n`;
            code += `        UpdatedAt = DateTime.UtcNow\n`;
            code += `    }${index < epicAccounts.length - 1 ? ',' : ''}\n`;
        });
        
        code += '};\n\n';
    }
    
    // Generate FortniteItems
    code += 'var fortniteItems = new List<FortniteItem>();\n\n';
    
    fortniteAccounts.forEach((account, accountIndex) => {
        if (account.skins.length > 0) {
            const fortniteDataIndex = accountIndex;
            code += `// Items for Fortnite account ${accountIndex} (${account.skins.length} items)\n`;
            code += `var account${accountIndex}Items = new List<FortniteItem>\n{\n`;
            
            account.skins.forEach((skin, skinIndex) => {
                const safeName = skin.name.replace(/"/g, '\\"').replace(/'/g, "\\'");
                const safeDescription = (skin.description || skin.name + ' outfit').replace(/"/g, '\\"').replace(/'/g, "\\'");
                
                code += `    new FortniteItem\n    {\n`;
                code += `        Id = Guid.NewGuid(),\n`;
                code += `        FortniteAccountDataId = fortniteDataList[${fortniteDataIndex}].Id,\n`;
                code += `        ItemId = "${skin.id}",\n`;
                code += `        Name = "${safeName}",\n`;
                code += `        Rarity = "${skin.rarity}",\n`;
                code += `        Type = "${skin.type}",\n`;
                code += `        IconUrl = "${skin.iconUrl}",\n`;
                code += `        Description = "${safeDescription}",\n`;
                code += `        Value = ${skin.setValue}.00m,\n`;
                code += `        CreatedAt = DateTime.UtcNow,\n`;
                code += `        UpdatedAt = DateTime.UtcNow\n`;
                code += `    }${skinIndex < account.skins.length - 1 ? ',' : ''}\n`;
            });
            
            code += '};\n';
            code += `fortniteItems.AddRange(account${accountIndex}Items);\n\n`;
        }
    });
    
    return code;
}

// Run the generator
generateDatabaseSeeder();