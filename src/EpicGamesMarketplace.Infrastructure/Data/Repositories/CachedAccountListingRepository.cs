using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Infrastructure.Data.Repositories;

public class CachedAccountListingRepository : IAccountListingRepository
{
    private readonly IAccountListingRepository _repository;
    private readonly IDistributedCache _cache;
    private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(15);
    private readonly TimeSpan _searchCacheDuration = TimeSpan.FromMinutes(5);
    
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public CachedAccountListingRepository(
        IAccountListingRepository repository, 
        IDistributedCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task<IEnumerable<AccountListing>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetAvailableAsync();
        }

        var cacheKey = $"search:{query.ToLower().Trim()}";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            var cached = JsonSerializer.Deserialize<List<AccountListing>>(cachedResult, JsonOptions);
            return cached ?? new List<AccountListing>();
        }

        var result = await _repository.SearchAsync(query);
        var serializedResult = JsonSerializer.Serialize(result, JsonOptions);
        
        await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _searchCacheDuration
        });

        return result;
    }

    public async Task<IEnumerable<AccountListing>> SearchWithRankingAsync(string query, int limit = 50)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetAvailableAsync();
        }

        var cacheKey = $"search_ranked:{query.ToLower().Trim()}:{limit}";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            var cached = JsonSerializer.Deserialize<List<AccountListing>>(cachedResult, JsonOptions);
            return cached ?? new List<AccountListing>();
        }

        var result = await _repository.SearchWithRankingAsync(query, limit);
        var serializedResult = JsonSerializer.Serialize(result, JsonOptions);
        
        await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _searchCacheDuration
        });

        return result;
    }

    public async Task<IEnumerable<AccountListing>> SearchByCategoryAsync(string query, AccountCategory category)
    {
        var cacheKey = $"search_category:{query?.ToLower().Trim() ?? ""}:{category}";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            var cached = JsonSerializer.Deserialize<List<AccountListing>>(cachedResult, JsonOptions);
            return cached ?? new List<AccountListing>();
        }

        var result = await _repository.SearchByCategoryAsync(query ?? string.Empty, category);
        var serializedResult = JsonSerializer.Serialize(result, JsonOptions);
        
        await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _searchCacheDuration
        });

        return result;
    }

    public async Task<IEnumerable<AccountListing>> SearchByPriceRangeAsync(string query, decimal? minPrice, decimal? maxPrice)
    {
        var cacheKey = $"search_price:{query?.ToLower().Trim() ?? ""}:{minPrice}:{maxPrice}";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            var cached = JsonSerializer.Deserialize<List<AccountListing>>(cachedResult, JsonOptions);
            return cached ?? new List<AccountListing>();
        }

        var result = await _repository.SearchByPriceRangeAsync(query ?? string.Empty, minPrice, maxPrice);
        var serializedResult = JsonSerializer.Serialize(result, JsonOptions);
        
        await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _searchCacheDuration
        });

        return result;
    }

    public async Task<IEnumerable<AccountListing>> GetByCategoryAsync(AccountCategory category)
    {
        var cacheKey = $"category:{category}";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            var cached = JsonSerializer.Deserialize<List<AccountListing>>(cachedResult, JsonOptions);
            return cached ?? new List<AccountListing>();
        }

        var result = await _repository.GetByCategoryAsync(category);
        var serializedResult = JsonSerializer.Serialize(result, JsonOptions);
        
        await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        });

        return result;
    }

    public async Task<IEnumerable<AccountListing>> GetAvailableAsync()
    {
        var cacheKey = "available_listings";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            var cached = JsonSerializer.Deserialize<List<AccountListing>>(cachedResult, JsonOptions);
            return cached ?? new List<AccountListing>();
        }

        var result = await _repository.GetAvailableAsync();
        var serializedResult = JsonSerializer.Serialize(result, JsonOptions);
        
        await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        });

        return result;
    }

    public async Task<IEnumerable<AccountListing>> GetFeaturedAsync()
    {
        var cacheKey = "featured_listings";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult))
        {
            var cached = JsonSerializer.Deserialize<List<AccountListing>>(cachedResult, JsonOptions);
            return cached ?? new List<AccountListing>();
        }

        var result = await _repository.GetFeaturedAsync();
        var serializedResult = JsonSerializer.Serialize(result, JsonOptions);
        
        await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        });

        return result;
    }

    // Cache invalidation method
    public async Task InvalidateCacheAsync()
    {
        var cacheKeys = new[]
        {
            "available_listings",
            "featured_listings"
        };

        var tasks = cacheKeys.Select(key => _cache.RemoveAsync(key));
        await Task.WhenAll(tasks);

        // Also invalidate category caches
        foreach (var category in Enum.GetValues<AccountCategory>())
        {
            await _cache.RemoveAsync($"category:{category}");
        }
    }

    // Delegate all other methods to the underlying repository
    public Task<AccountListing?> GetByIdAsync(Guid id) => _repository.GetByIdAsync(id);
    public Task<IEnumerable<AccountListing>> GetAllAsync() => _repository.GetAllAsync();
    public Task<IEnumerable<AccountListing>> FindAsync(System.Linq.Expressions.Expression<Func<AccountListing, bool>> predicate) => _repository.FindAsync(predicate);
    public async Task<AccountListing> AddAsync(AccountListing entity)
    {
        var result = await _repository.AddAsync(entity);
        await InvalidateCacheAsync(); // Invalidate cache when new listing is added
        return result;
    }
    public async Task UpdateAsync(AccountListing entity)
    {
        await _repository.UpdateAsync(entity);
        await InvalidateCacheAsync(); // Invalidate cache when listing is updated
    }
    public async Task DeleteAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
        await InvalidateCacheAsync(); // Invalidate cache when listing is deleted
    }
    public Task<bool> ExistsAsync(Guid id) => _repository.ExistsAsync(id);
    public Task<IEnumerable<AccountListing>> GetBySellerAsync(Guid sellerId) => _repository.GetBySellerAsync(sellerId);
    public Task<IEnumerable<AccountListing>> GetByStatusAsync(AccountStatus status) => _repository.GetByStatusAsync(status);
    public Task<AccountListing?> GetWithDetailsAsync(Guid id) => _repository.GetWithDetailsAsync(id);

    public async Task<(IEnumerable<AccountListing> Items, int TotalCount)> SearchWithPaginationAsync(
        string? query, 
        AccountCategory? category, 
        decimal? minPrice, 
        decimal? maxPrice, 
        AccountStatus? status,
        bool? isFeatured,
        string sortBy, 
        string sortOrder, 
        int page, 
        int pageSize)
    {
        // For pagination, we don't cache the results as they can vary greatly
        // and caching all combinations would be inefficient
        return await _repository.SearchWithPaginationAsync(
            query, category, minPrice, maxPrice, status, isFeatured, 
            sortBy, sortOrder, page, pageSize);
    }

    public async Task<int> GetTotalCountAsync()
    {
        var cacheKey = "total_count";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult) && int.TryParse(cachedResult, out var cached))
        {
            return cached;
        }

        var result = await _repository.GetTotalCountAsync();
        await _cache.SetStringAsync(cacheKey, result.ToString(), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        });

        return result;
    }

    public async Task<int> GetCountByCategoryAsync(AccountCategory category)
    {
        var cacheKey = $"count_category:{category}";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult) && int.TryParse(cachedResult, out var cached))
        {
            return cached;
        }

        var result = await _repository.GetCountByCategoryAsync(category);
        await _cache.SetStringAsync(cacheKey, result.ToString(), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        });

        return result;
    }

    public async Task<int> GetCountByStatusAsync(AccountStatus status)
    {
        var cacheKey = $"count_status:{status}";
        var cachedResult = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedResult) && int.TryParse(cachedResult, out var cached))
        {
            return cached;
        }

        var result = await _repository.GetCountByStatusAsync(status);
        await _cache.SetStringAsync(cacheKey, result.ToString(), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _cacheDuration
        });

        return result;
    }
}