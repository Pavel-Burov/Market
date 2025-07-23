using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using EpicGamesMarketplace.Infrastructure.Data;
using EpicGamesMarketplace.Infrastructure.Identity;
using EpicGamesMarketplace.Infrastructure.Data.Repositories;
using EpicGamesMarketplace.Domain.Entities;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("src/EpicGamesMarketplace.API/appsettings.Development.json")
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection");

var services = new ServiceCollection();
services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

services.AddScoped<ApiKeyRepository>();
services.AddScoped<UserRepository>();
services.AddScoped<ApiKeyService>();

var serviceProvider = services.BuildServiceProvider();

using var scope = serviceProvider.CreateScope();
var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
var apiKeyService = scope.ServiceProvider.GetRequiredService<ApiKeyService>();

// Получаем первого пользователя
var user = await context.Users.FirstOrDefaultAsync();
if (user == null)
{
    Console.WriteLine("No users found in database");
    return;
}

Console.WriteLine($"Found user: {user.Email} (ID: {user.Id})");

// Создаем API ключ для этого пользователя
try
{
    var apiKey = await apiKeyService.CreateApiKeyAsync(user.Id, "Test API Key");
    Console.WriteLine($"Created API Key: {apiKey.Key}");
    Console.WriteLine($"API Key ID: {apiKey.Id}");
    Console.WriteLine($"User ID: {apiKey.UserId}");
    Console.WriteLine($"Is Active: {apiKey.IsActive}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error creating API key: {ex.Message}");
}