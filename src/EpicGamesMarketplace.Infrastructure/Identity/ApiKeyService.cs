using System.Security.Cryptography;
using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Infrastructure.Identity;

public class ApiKeyService : IApiKeyService
{
    private readonly IApiKeyRepository _apiKeyRepository;
    private readonly IUserRepository _userRepository;

    public ApiKeyService(IApiKeyRepository apiKeyRepository, IUserRepository userRepository)
    {
        _apiKeyRepository = apiKeyRepository;
        _userRepository = userRepository;
    }

    public async Task<bool> ValidateApiKeyAsync(string apiKey, string? ipAddress = null)
    {
        try
        {
            var apiKeyEntity = await _apiKeyRepository.GetByKeyAsync(apiKey);
            if (apiKeyEntity == null)
            {
                return false;
            }

            // Update last used information
            await _apiKeyRepository.UpdateLastUsedAsync(apiKeyEntity.Id, ipAddress);
            
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<ApiKey> CreateApiKeyAsync(Guid userId, string name, DateTime? expiresAt = null)
    {
        // Verify user exists
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new ArgumentException("User not found", nameof(userId));
        }

        // Generate unique API key
        string apiKey;
        do
        {
            apiKey = GenerateApiKey();
        } while (await _apiKeyRepository.KeyExistsAsync(apiKey));

        var apiKeyEntity = new ApiKey
        {
            Key = apiKey,
            Name = name,
            UserId = userId,
            IsActive = true,
            ExpiresAt = expiresAt,
            UsageCount = 0
        };

        await _apiKeyRepository.AddAsync(apiKeyEntity);
        return apiKeyEntity;
    }

    public async Task<List<ApiKey>> GetUserApiKeysAsync(Guid userId)
    {
        return await _apiKeyRepository.GetByUserIdAsync(userId);
    }

    public async Task RevokeApiKeyAsync(Guid apiKeyId)
    {
        await _apiKeyRepository.RevokeApiKeyAsync(apiKeyId);
    }

    public async Task<User?> GetUserByApiKeyAsync(string apiKey)
    {
        var apiKeyEntity = await _apiKeyRepository.GetByKeyAsync(apiKey);
        return apiKeyEntity?.User;
    }

    public string GenerateApiKey()
    {
        // Generate a secure random API key
        const string prefix = "egm_"; // Epic Games Marketplace prefix
        const int keyLength = 32;
        
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[keyLength];
        rng.GetBytes(bytes);
        
        var key = Convert.ToBase64String(bytes)
            .Replace("+", "")
            .Replace("/", "")
            .Replace("=", "")
            .Substring(0, keyLength);
            
        return $"{prefix}{key}";
    }
}