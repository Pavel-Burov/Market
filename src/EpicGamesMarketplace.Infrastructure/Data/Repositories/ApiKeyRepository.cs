using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.Repositories;

public class ApiKeyRepository : BaseRepository<ApiKey>, IApiKeyRepository
{
    public ApiKeyRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<ApiKey?> GetByKeyAsync(string key)
    {
        return await _context.ApiKeys
            .Include(ak => ak.User)
            .FirstOrDefaultAsync(ak => ak.Key == key && ak.IsActive && 
                                      (ak.ExpiresAt == null || ak.ExpiresAt > DateTime.UtcNow));
    }

    public async Task<List<ApiKey>> GetByUserIdAsync(Guid userId)
    {
        return await _context.ApiKeys
            .Where(ak => ak.UserId == userId)
            .OrderByDescending(ak => ak.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> KeyExistsAsync(string key)
    {
        return await _context.ApiKeys
            .AnyAsync(ak => ak.Key == key);
    }

    public async Task RevokeApiKeyAsync(Guid apiKeyId)
    {
        var apiKey = await _context.ApiKeys.FindAsync(apiKeyId);
        if (apiKey != null)
        {
            apiKey.IsActive = false;
            apiKey.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateLastUsedAsync(Guid apiKeyId, string? ipAddress = null)
    {
        var apiKey = await _context.ApiKeys.FindAsync(apiKeyId);
        if (apiKey != null)
        {
            apiKey.LastUsedAt = DateTime.UtcNow;
            apiKey.UsageCount++;
            if (!string.IsNullOrEmpty(ipAddress))
            {
                apiKey.LastUsedIpAddress = ipAddress;
            }
            await _context.SaveChangesAsync();
        }
    }

    public async Task CleanupExpiredKeysAsync()
    {
        var expiredKeys = await _context.ApiKeys
            .Where(ak => ak.ExpiresAt != null && ak.ExpiresAt < DateTime.UtcNow)
            .ToListAsync();

        foreach (var key in expiredKeys)
        {
            key.IsActive = false;
        }

        await _context.SaveChangesAsync();
    }
}