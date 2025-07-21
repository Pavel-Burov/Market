using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Domain.Common;

public interface IApiKeyRepository : IRepository<ApiKey>
{
    Task<ApiKey?> GetByKeyAsync(string key);
    Task<List<ApiKey>> GetByUserIdAsync(Guid userId);
    Task<bool> KeyExistsAsync(string key);
    Task RevokeApiKeyAsync(Guid apiKeyId);
    Task UpdateLastUsedAsync(Guid apiKeyId, string? ipAddress = null);
    Task CleanupExpiredKeysAsync();
}