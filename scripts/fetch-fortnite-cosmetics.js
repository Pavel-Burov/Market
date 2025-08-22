const https = require('https');

async function fetchFortniteCosmetics() {
    console.log('🎮 Fetching Fortnite cosmetics data from API...\n');

    try {
        const response = await makeRequest('https://fortnite-api.com/v2/cosmetics/br');
        
        if (response.status === 200 && response.data) {
            const cosmetics = response.data;
            console.log(`📦 Total cosmetics found: ${cosmetics.length}\n`);
            
            // Filter outfits only
            const outfits = cosmetics.filter(item => item.type && item.type.value === 'outfit')
                .slice(0, 100) // Take first 100 for variety
                .map(item => ({
                    id: item.id,
                    name: item.name,
                    rarity: item.rarity?.value || 'common',
                    type: 'outfit',
                    iconUrl: item.images?.icon || item.images?.smallIcon || '',
                    description: item.description || `${item.name} outfit`,
                    setValue: getRarityValue(item.rarity?.value)
                }));
            
            console.log(`👕 Outfits filtered: ${outfits.length}`);
            
            // Group by rarity for variety
            const byRarity = groupByRarity(outfits);
            console.log('📊 Outfits by rarity:');
            Object.keys(byRarity).forEach(rarity => {
                console.log(`  ${rarity}: ${byRarity[rarity].length}`);
            });
            
            // Save to JSON file
            const fs = require('fs');
            const output = {
                totalOutfits: outfits.length,
                outfitsByRarity: byRarity,
                allOutfits: outfits
            };
            
            fs.writeFileSync('fortnite-outfits.json', JSON.stringify(output, null, 2));
            console.log('\n✅ Data saved to fortnite-outfits.json');
            
            // Show sample data
            console.log('\n🎯 Sample outfits:');
            outfits.slice(0, 5).forEach(outfit => {
                console.log(`  ${outfit.name} (${outfit.rarity}) - $${outfit.setValue}`);
            });
            
        } else {
            throw new Error(`API returned status: ${response.status}`);
        }
        
    } catch (error) {
        console.error('❌ Error fetching Fortnite cosmetics:', error.message);
        process.exit(1);
    }
}

function groupByRarity(outfits) {
    const rarities = ['common', 'uncommon', 'rare', 'epic', 'legendary', 'mythic'];
    const grouped = {};
    
    rarities.forEach(rarity => {
        grouped[rarity] = outfits.filter(o => o.rarity === rarity);
    });
    
    return grouped;
}

function getRarityValue(rarity) {
    const values = {
        'common': 5,
        'uncommon': 10, 
        'rare': 15,
        'epic': 25,
        'legendary': 40,
        'mythic': 60
    };
    return values[rarity] || 5;
}

function makeRequest(url) {
    return new Promise((resolve, reject) => {
        const request = https.get(url, {
            headers: {
                'User-Agent': 'Epic Games Marketplace Bot'
            }
        }, (response) => {
            let data = '';
            
            response.on('data', (chunk) => {
                data += chunk;
            });
            
            response.on('end', () => {
                try {
                    if (response.statusCode !== 200) {
                        console.log(`❌ HTTP ${response.statusCode}: ${response.statusMessage}`);
                        reject(new Error(`HTTP ${response.statusCode}: ${response.statusMessage}`));
                        return;
                    }
                    
                    resolve(JSON.parse(data));
                } catch (e) {
                    console.log('Raw response (first 500 chars):', data.substring(0, 500));
                    reject(new Error(`Invalid JSON response: ${e.message}`));
                }
            });
        });
        
        request.on('error', (error) => {
            reject(new Error(`Network error: ${error.message} (${error.code || 'Unknown'})`));
        });
        
        request.setTimeout(30000, () => {
            reject(new Error('Request timeout'));
        });
        
        request.end();
    });
}

// Run the script
fetchFortniteCosmetics();

