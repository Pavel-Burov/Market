using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IApiKeyService
{
    Task<bool> ValidateApiKeyAsync(string apiKey, string? ipAddress = null);
    Task<ApiKey> CreateApiKeyAsync(Guid userId, string name, DateTime? expiresAt = null);
    Task<List<ApiKey>> GetUserApiKeysAsync(Guid userId);
    Task RevokeApiKeyAsync(Guid apiKeyId);
    Task<User?> GetUserByApiKeyAsync(string apiKey);
    string GenerateApiKey();
}