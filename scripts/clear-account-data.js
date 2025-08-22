const { Client } = require('pg');

async function clearAccountData() {
    const client = new Client({
        host: 'localhost',
        port: 5432,
        database: 'EpicGamesMarketplace',
        user: 'postgres',
        password: 'hjhbnmkliop'
    });

    try {
        await client.connect();
        console.log('🔗 Connected to PostgreSQL');

        const commands = [
            'DELETE FROM "FortniteItems";',
            'DELETE FROM "AccountListingTags";', 
            'DELETE FROM "FortniteAccountData";',
            'DELETE FROM "EpicAccountData";',
            'DELETE FROM "Screenshots";',
            'DELETE FROM "AccountListings";'
        ];

        for (const cmd of commands) {
            const result = await client.query(cmd);
            console.log(`✅ ${cmd} -> ${result.rowCount} rows affected`);
        }

        console.log('🎉 Database cleared successfully!');
    } catch (err) {
        console.error('❌ Error:', err);
    } finally {
        await client.end();
    }
}

clearAccountData();

