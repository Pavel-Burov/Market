using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using EpicGamesMarketplace.Infrastructure.Data;
using EpicGamesMarketplace.Infrastructure;

// Simple test program to verify database migration and seeding
var services = new ServiceCollection();

// Add logging
services.AddLogging(builder => builder.AddConsole());

// Add configuration (mock)
var configuration = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string>
    {
        {"ConnectionStrings:DefaultConnection", "Host=localhost;Database=EpicGamesMarketplace;Username=postgres;Password=postgres"}
    })
    .Build();

// Add infrastructure services
services.AddInfrastructure(configuration);

var serviceProvider = services.BuildServiceProvider();

try
{
    using var scope = serviceProvider.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();

    logger.LogInformation("Testing database connection...");
    
    // Test database connection
    var canConnect = await context.Database.CanConnectAsync();
    logger.LogInformation($"Database connection: {(canConnect ? "SUCCESS" : "FAILED")}");
    
    if (canConnect)
    {
        logger.LogInformation("Applying migrations...");
        await context.Database.MigrateAsync();
        logger.LogInformation("Migrations applied successfully");
        
        logger.LogInformation("Running database seeder...");
        await seeder.SeedAsync();
        logger.LogInformation("Database seeding completed");
        
        // Verify data
        var userCount = await context.Users.CountAsync();
        var tagCount = await context.Tags.CountAsync();
        
        logger.LogInformation($"Database verification: {userCount} users, {tagCount} tags");
        
        if (userCount > 0 && tagCount > 0)
        {
            logger.LogInformation("✅ Database migration and seeding completed successfully!");
        }
        else
        {
            logger.LogWarning("⚠️ Database seeding may not have worked correctly");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
}