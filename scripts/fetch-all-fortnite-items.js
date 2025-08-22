const https = require('https');
const fs = require('fs');

async function fetchAllFortniteItems() {
    console.log('🎮 Fetching all Fortnite cosmetics types from API...\n');

    try {
        const response = await makeRequest('https://fortnite-api.com/v2/cosmetics/br');
        
        if (response.status === 200 && response.data) {
            const cosmetics = response.data;
            console.log(`📦 Total cosmetics found: ${cosmetics.length}\n`);
            
            // Group by type and get limited samples for each
            const itemTypes = {
                outfit: [],
                backpack: [],
                pickaxe: [],
                glider: [],
                wrap: [],
                emote: []
            };
            
            // Filter and group items
            cosmetics.forEach(item => {
                if (item.type && item.type.value in itemTypes) {
                    const type = item.type.value;
                    if (itemTypes[type].length < 20) { // Limit each type to 20 items
                        itemTypes[type].push({
                            id: item.id,
                            name: item.name,
                            rarity: item.rarity?.value || 'common',
                            type: type,
                            iconUrl: item.images?.icon || item.images?.smallIcon || '',
                            description: item.description || `${item.name} ${type}`,
                            setValue: getRarityValue(item.rarity?.value)
                        });
                    }
                }
            });
            
            // Show statistics
            console.log('📊 Items by type:');
            Object.keys(itemTypes).forEach(type => {
                console.log(`  ${type}: ${itemTypes[type].length}`);
            });
            
            // Calculate total
            const totalItems = Object.values(itemTypes).reduce((sum, items) => sum + items.length, 0);
            console.log(`📋 Total filtered items: ${totalItems}`);
            
            // Save to JSON file
            const output = {
                totalItems: totalItems,
                itemsByType: itemTypes,
                allItems: Object.values(itemTypes).flat()
            };
            
            fs.writeFileSync('fortnite-all-items.json', JSON.stringify(output, null, 2));
            console.log('\n✅ Data saved to fortnite-all-items.json');
            
            // Show sample from each type
            console.log('\n🎯 Sample items by type:');
            Object.keys(itemTypes).forEach(type => {
                if (itemTypes[type].length > 0) {
                    const sample = itemTypes[type][0];
                    console.log(`  ${type}: ${sample.name} (${sample.rarity}) - $${sample.setValue}`);
                }
            });
            
            return output;
            
        } else {
            throw new Error(`API returned status: ${response.status}`);
        }
        
    } catch (error) {
        console.error('❌ Error fetching Fortnite cosmetics:', error.message);
        process.exit(1);
    }
}

function getRarityValue(rarity) {
    const values = {
        'common': 5,
        'uncommon': 8, 
        'rare': 12,
        'epic': 20,
        'legendary': 35,
        'mythic': 50,
        'transcendent': 60,
        'gaminglegends': 25,
        'icon': 15,
        'marvel': 25,
        'dc': 25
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
fetchAllFortniteItems();

