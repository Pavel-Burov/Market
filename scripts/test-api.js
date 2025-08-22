const https = require('https');
const http = require('http');

async function testAPI() {
    console.log('🧪 Testing Epic Games Marketplace API...\n');

    try {
        // Test catalog endpoint
        const response = await makeRequest('https://localhost:7001/api/accounts/catalog?page=1&pageSize=1');
        
        if (response.items && response.items.length > 0) {
            const account = response.items[0];
            console.log(`📊 Total accounts: ${response.total_count}`);
            console.log(`🎮 Account: ${account.title}`);
            console.log(`💰 Price: $${account.price}`);
            console.log(`📦 Total items: ${account.total_items}`);
            console.log(`🎯 FortniteItems count: ${account.items ? account.items.length : 0}`);
            
            if (account.items && account.items.length > 0) {
                console.log('\n✅ SUCCESS! FortniteItems are now loaded!');
                console.log('\n🎮 Sample items:');
                account.items.slice(0, 3).forEach((item, index) => {
                    console.log(`  ${index + 1}. ${item.name} (${item.rarity}) - ${item.type}`);
                });
            } else {
                console.log('\n❌ Items array is still empty.');
            }
        } else {
            console.log('❌ No accounts found in response');
        }
        
    } catch (error) {
        console.error('❌ Error:', error.message);
        console.error('Stack:', error.stack);
        
        if (error.code === 'ECONNREFUSED') {
            console.log('💡 API server is not running on http://localhost:5001');
            console.log('   Please make sure the application is started');
        }
    }
}

function makeRequest(url) {
    return new Promise((resolve, reject) => {
        // Ignore SSL certificate errors for localhost
        process.env["NODE_TLS_REJECT_UNAUTHORIZED"] = 0;
        
        const isHttps = url.startsWith('https');
        const client = isHttps ? https : http;
        
        const request = client.get(url, (response) => {
            let data = '';
            
            response.on('data', (chunk) => {
                data += chunk;
            });
            
            response.on('end', () => {
                try {
                    if (response.statusCode !== 200) {
                        console.log(`❌ HTTP ${response.statusCode}: ${response.statusMessage}`);
                        console.log('Response:', data.substring(0, 500));
                        reject(new Error(`HTTP ${response.statusCode}: ${response.statusMessage}`));
                        return;
                    }
                    
                    resolve(JSON.parse(data));
                } catch (e) {
                    console.log('Raw response (first 500 chars):', data.substring(0, 500));
                    reject(new Error('Invalid JSON response'));
                }
            });
        });
        
        request.on('error', (error) => {
            reject(new Error(`Network error: ${error.message} (${error.code || 'Unknown'})`));
        });
        
        request.setTimeout(5000, () => {
            request.destroy();
            reject(new Error('Request timeout'));
        });
    });
}

testAPI();
