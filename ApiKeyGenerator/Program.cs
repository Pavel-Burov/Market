using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using EpicGamesMarketplace.Infrastructure.Data;
using EpicGamesMarketplace.Infrastructure.Identity;
using EpicGamesMarketplace.Infrastructure.Data.Repositories;

var connectionString = "Host=localhost;Port=5432;Database=EpicGamesMarketplace;Username=marketplace_user;Password=hjhbnmkliop";

var services = new ServiceCollection();
services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

services.AddScoped<EpicGamesMarketplace.Domain.Common.IApiKeyRepository, ApiKeyRepository>();
services.AddScoped<EpicGamesMarketplace.Domain.Common.IUserRepository, UserRepository>();
services.AddScoped<EpicGamesMarketplace.Application.Common.Interfaces.IApiKeyService, ApiKeyService>();

var serviceProvider = services.BuildServiceProvider();

using var scope = serviceProvider.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
var apiKeyService = scope.ServiceProvider.GetRequiredService<EpicGamesMarketplace.Application.Common.Interfaces.IApiKeyService>();

Console.WriteLine("=== API Key Generator ===");

// Получаем всех пользователей
var users = await context.Users.Take(5).ToListAsync();
if (!users.Any())
{
    Console.WriteLine("No users found in database");
    return;
}

Console.WriteLine("Available users:");
for (int i = 0; i < users.Count; i++)
{
    Console.WriteLine($"{i + 1}. {users[i].Email} (Role: {users[i].Role})");
}

Console.Write("Select user (1-{0}): ", users.Count);
var input = Console.ReadLine();

if (!int.TryParse(input, out int userIndex) || userIndex < 1 || userIndex > users.Count)
{
    Console.WriteLine("Invalid selection");
    return;
}

var selectedUser = users[userIndex - 1];
Console.WriteLine($"Selected user: {selectedUser.Email}");

// Создаем API ключ для выбранного пользователя
try
{
    var apiKey = await apiKeyService.CreateApiKeyAsync(selectedUser.Id, "Generated API Key");
    
    Console.WriteLine("\n=== API Key Created Successfully ===");
    Console.WriteLine($"API Key: {apiKey.Key}");
    Console.WriteLine($"User: {selectedUser.Email}");
    Console.WriteLine($"Role: {selectedUser.Role}");
    Console.WriteLine($"Created: {apiKey.CreatedAt}");
    Console.WriteLine($"Active: {apiKey.IsActive}");
    
    Console.WriteLine("\n=== Usage Example ===");
    Console.WriteLine("Use this API key in your requests:");
    Console.WriteLine($"X-API-Key: {apiKey.Key}");
    
    Console.WriteLine("\n=== Test Command ===");
    Console.WriteLine($"curl -X POST http://localhost:5000/api/accounts \\");
    Console.WriteLine($"  -H \"X-API-Key: {apiKey.Key}\" \\");
    Console.WriteLine($"  -H \"Content-Type: application/json\" \\");
    Console.WriteLine($"  -d '@add_account_to_marketplace_request.json'");
}
catch (Exception ex)
{
    Console.WriteLine($"Error creating API key: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
}
