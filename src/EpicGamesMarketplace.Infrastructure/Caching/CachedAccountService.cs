using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Domain.Entities;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace EpicGamesMarketplace.Infrastructure.Caching;

public class CachedAccountService : IAccountService
{
    private readonly IAccountService _accountService;
    private readonly IDistributedCache _cache;
    private readonly ILogger<CachedAccountService> _logger;
    
    // Cache configuration
    private readonly TimeSpan _catalogCacheDuration = TimeSpan.FromMinutes(15);
    private readonly TimeSpan _accountDetailsCacheDuration = TimeSpan.FromMinutes(30);
    private readonly TimeSpan _searchCacheDuration = TimeSpan.FromMinutes(10);
    private readonly TimeSpan _featuredCacheDuration = TimeSpan.FromMinutes(20);

    // Cache key prefixes
    private const string CatalogCacheKeyPrefix = "catalog";
    private const string AccountDetailsCacheKeyPrefix = "account";
    private const string SearchCacheKeyPrefix = "search";
    private const string FeaturedCacheKey = "featured";
    private const string SellerListingsCacheKeyPrefix = "seller";

    public CachedAccountService(
        IAccountService accountService,
        IDistributedCache cache,
        ILogger<CachedAccountService> logger)
    {
        _accountService = accountService;
        _cache = cache;
        _logger = logger;
    }

    public async Task<CreateAccountListingResponse> CreateListingAsync(CreateAccountListingRequest request)
    {
        // Create the listing first
        var result = await _accountService.CreateListingAsync(request);
        
        if (result.Success)
        {
            // Invalidate relevant caches when new listing is created
            await InvalidateCatalogCacheAsync();
            await InvalidateFeaturedCacheAsync();
            if (Guid.TryParse(request.SellerId, out var sellerId))
            {
                await InvalidateSellerCacheAsync(sellerId);
            }
            
            _logger.LogInformation("Cache invalidated after creating new listing {ListingId}", result.Data?.Id);
        }
        
        return result;
    }

    public async Task<MarketplaceFullDataResponse> CreateListingWithFullDataAsync(MarketplaceFullDataRequest request)
    {
        // Create the listing with full data - this should not be cached
        var result = await _accountService.CreateListingWithFullDataAsync(request);
        
        if (result.Success)
        {
            // Invalidate relevant caches when new listing is created
            await InvalidateCatalogCacheAsync();
            await InvalidateFeaturedCacheAsync();
            
            if (Guid.TryParse(request.SellerId, out var sellerId))
            {
                await InvalidateSellerCacheAsync(sellerId);
            }
            
            _logger.LogInformation("Cache invalidated after creating new listing with full data {ListingId}", result.ListingId);
        }
        
        return result;
    }

    public async Task<IEnumerable<AccountListingDto>> GetCatalogAsync(AccountCategory? category = null)
    {
        var cacheKey = GenerateCatalogCacheKey(category);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<IEnumerable<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for catalog with category {Category}", category);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for catalog with category {Category}", category);
        }

        // Cache miss - get from service
        var result = await _accountService.GetCatalogAsync(category);
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _catalogCacheDuration
            });
            
            _logger.LogDebug("Cached catalog result for category {Category}", category);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching catalog result for category {Category}", category);
        }

        return result;
    }

    public async Task<AccountListingDto?> GetByIdAsync(Guid id)
    {
        var cacheKey = GenerateAccountDetailsCacheKey(id);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<AccountListingDto>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for account details {AccountId}", id);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for account {AccountId}", id);
        }

        // Cache miss - get from service
        var result = await _accountService.GetByIdAsync(id);
        
        // Cache the result if found
        if (result != null)
        {
            try
            {
                var serializedResult = JsonSerializer.Serialize(result);
                await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = _accountDetailsCacheDuration
                });
                
                _logger.LogDebug("Cached account details for {AccountId}", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error caching account details for {AccountId}", id);
            }
        }

        return result;
    }

    public async Task<IEnumerable<AccountListingDto>> GetBySellerAsync(Guid sellerId)
    {
        var cacheKey = GenerateSellerListingsCacheKey(sellerId);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<IEnumerable<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for seller listings {SellerId}", sellerId);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for seller {SellerId}", sellerId);
        }

        // Cache miss - get from service
        var result = await _accountService.GetBySellerAsync(sellerId);
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _catalogCacheDuration
            });
            
            _logger.LogDebug("Cached seller listings for {SellerId}", sellerId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching seller listings for {SellerId}", sellerId);
        }

        return result;
    }

    public async Task<IEnumerable<AccountListingDto>> SearchAsync(string query)
    {
        var cacheKey = GenerateSearchCacheKey(query);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<IEnumerable<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for search query {Query}", query);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for search query {Query}", query);
        }

        // Cache miss - get from service
        var result = await _accountService.SearchAsync(query);
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _searchCacheDuration
            });
            
            _logger.LogDebug("Cached search result for query {Query}", query);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching search result for query {Query}", query);
        }

        return result;
    }

    public async Task<SearchResultDto<AccountListingDto>> SearchWithPaginationAsync(SearchRequest request)
    {
        var cacheKey = GenerateSearchPaginationCacheKey(request);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<SearchResultDto<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for paginated search {Query} page {Page}", request.Query, request.Page);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for paginated search {Query} page {Page}", request.Query, request.Page);
        }

        // Cache miss - get from service
        var result = await _accountService.SearchWithPaginationAsync(request);
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _searchCacheDuration
            });
            
            _logger.LogDebug("Cached paginated search result for query {Query} page {Page}", request.Query, request.Page);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching paginated search result for query {Query} page {Page}", request.Query, request.Page);
        }

        return result;
    }

    public async Task<IEnumerable<AccountListingDto>> SearchByCategoryAsync(string query, AccountCategory category)
    {
        var cacheKey = GenerateSearchByCategoryCacheKey(query, category);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<IEnumerable<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for category search {Query} in {Category}", query, category);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for category search {Query} in {Category}", query, category);
        }

        // Cache miss - get from service
        var result = await _accountService.SearchByCategoryAsync(query, category);
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _searchCacheDuration
            });
            
            _logger.LogDebug("Cached category search result for query {Query} in {Category}", query, category);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching category search result for query {Query} in {Category}", query, category);
        }

        return result;
    }

    public async Task<IEnumerable<AccountListingDto>> SearchByPriceRangeAsync(string query, decimal? minPrice, decimal? maxPrice)
    {
        var cacheKey = GenerateSearchByPriceRangeCacheKey(query, minPrice, maxPrice);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<IEnumerable<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for price range search {Query} ({MinPrice}-{MaxPrice})", query, minPrice, maxPrice);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for price range search {Query} ({MinPrice}-{MaxPrice})", query, minPrice, maxPrice);
        }

        // Cache miss - get from service
        var result = await _accountService.SearchByPriceRangeAsync(query, minPrice, maxPrice);
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _searchCacheDuration
            });
            
            _logger.LogDebug("Cached price range search result for query {Query} ({MinPrice}-{MaxPrice})", query, minPrice, maxPrice);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching price range search result for query {Query} ({MinPrice}-{MaxPrice})", query, minPrice, maxPrice);
        }

        return result;
    }

    public async Task<IEnumerable<AccountListingDto>> GetFeaturedAsync()
    {
        try
        {
            var cachedResult = await _cache.GetStringAsync(FeaturedCacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<IEnumerable<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for featured listings");
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for featured listings");
        }

        // Cache miss - get from service
        var result = await _accountService.GetFeaturedAsync();
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(FeaturedCacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _featuredCacheDuration
            });
            
            _logger.LogDebug("Cached featured listings result");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching featured listings result");
        }

        return result;
    }

    public async Task<bool> UpdateStatusAsync(Guid id, AccountStatus status)
    {
        var result = await _accountService.UpdateStatusAsync(id, status);
        
        if (result)
        {
            // Invalidate caches when status is updated
            await InvalidateAccountDetailsCacheAsync(id);
            await InvalidateCatalogCacheAsync();
            await InvalidateFeaturedCacheAsync();
            
            _logger.LogInformation("Cache invalidated after updating status for listing {ListingId}", id);
        }
        
        return result;
    }

    public async Task<SearchResultDto<AccountListingDto>> GetCatalogWithPaginationAsync(SearchRequest request)
    {
        var cacheKey = GenerateCatalogPaginationCacheKey(request);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<SearchResultDto<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for catalog pagination category {Category} page {Page}", request.Category, request.Page);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for catalog pagination category {Category} page {Page}", request.Category, request.Page);
        }

        // Cache miss - get from service
        var result = await _accountService.GetCatalogWithPaginationAsync(request);
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _catalogCacheDuration
            });
            
            _logger.LogDebug("Cached catalog pagination result for category {Category} page {Page}", request.Category, request.Page);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching catalog pagination result for category {Category} page {Page}", request.Category, request.Page);
        }

        return result;
    }

    public async Task<SearchResultDto<AccountListingDto>> GetFeaturedWithPaginationAsync(SearchRequest request)
    {
        var cacheKey = GenerateFeaturedPaginationCacheKey(request);
        
        try
        {
            var cachedResult = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                var deserializedResult = JsonSerializer.Deserialize<SearchResultDto<AccountListingDto>>(cachedResult);
                if (deserializedResult != null)
                {
                    _logger.LogDebug("Cache hit for featured pagination category {Category} page {Page}", request.Category, request.Page);
                    return deserializedResult;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error reading from cache for featured pagination category {Category} page {Page}", request.Category, request.Page);
        }

        // Cache miss - get from service
        var result = await _accountService.GetFeaturedWithPaginationAsync(request);
        
        // Cache the result
        try
        {
            var serializedResult = JsonSerializer.Serialize(result);
            await _cache.SetStringAsync(cacheKey, serializedResult, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = _featuredCacheDuration
            });
            
            _logger.LogDebug("Cached featured pagination result for category {Category} page {Page}", request.Category, request.Page);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error caching featured pagination result for category {Category} page {Page}", request.Category, request.Page);
        }

        return result;
    }

    public async Task<PurchaseResponse> PurchaseAccountAsync(Guid accountId, Guid buyerId, PurchaseRequest request)
    {
        // Purchase operations should not be cached - always go to the service
        // This is a transactional operation that should be processed fresh each time
        var result = await _accountService.PurchaseAccountAsync(accountId, buyerId, request);
        
        if (result.Success)
        {
            // Invalidate relevant caches after successful purchase
            await InvalidateAccountDetailsCacheAsync(accountId);
            await InvalidateCatalogCacheAsync();
            await InvalidateFeaturedCacheAsync();
            
            _logger.LogInformation("Cache invalidated after successful purchase of account {AccountId} by buyer {BuyerId}", accountId, buyerId);
        }
        
        return result;
    }

    // Cache key generation methods
    private static string GenerateCatalogCacheKey(AccountCategory? category)
    {
        return $"{CatalogCacheKeyPrefix}:{category?.ToString() ?? "all"}";
    }

    private static string GenerateAccountDetailsCacheKey(Guid id)
    {
        return $"{AccountDetailsCacheKeyPrefix}:{id}";
    }

    private static string GenerateSearchCacheKey(string query)
    {
        return $"{SearchCacheKeyPrefix}:{query?.ToLowerInvariant() ?? "empty"}";
    }

    private static string GenerateSearchPaginationCacheKey(SearchRequest request)
    {
        var keyParts = new List<string>
        {
            SearchCacheKeyPrefix,
            "paginated",
            request.Query?.ToLowerInvariant() ?? "empty",
            request.Category?.ToString() ?? "all",
            request.MinPrice?.ToString() ?? "nomin",
            request.MaxPrice?.ToString() ?? "nomax",
            request.Status?.ToString() ?? "anystatus",
            request.IsFeatured?.ToString() ?? "anyfeatured",
            request.SortBy ?? "default",
            request.SortOrder ?? "asc",
            request.Page.ToString(),
            request.PageSize.ToString()
        };
        
        return string.Join(":", keyParts);
    }

    private static string GenerateSearchByCategoryCacheKey(string query, AccountCategory category)
    {
        return $"{SearchCacheKeyPrefix}:category:{category}:{query?.ToLowerInvariant() ?? "empty"}";
    }

    private static string GenerateSearchByPriceRangeCacheKey(string query, decimal? minPrice, decimal? maxPrice)
    {
        return $"{SearchCacheKeyPrefix}:price:{minPrice ?? 0}:{maxPrice ?? 999999}:{query?.ToLowerInvariant() ?? "empty"}";
    }

    private static string GenerateSellerListingsCacheKey(Guid sellerId)
    {
        return $"{SellerListingsCacheKeyPrefix}:{sellerId}";
    }

    private static string GenerateCatalogPaginationCacheKey(SearchRequest request)
    {
        var keyParts = new List<string>
        {
            CatalogCacheKeyPrefix,
            "paginated",
            request.Category?.ToString() ?? "all",
            request.MinPrice?.ToString() ?? "nomin",
            request.MaxPrice?.ToString() ?? "nomax",
            request.SortBy ?? "default",
            request.SortOrder ?? "asc",
            request.Page.ToString(),
            request.PageSize.ToString()
        };
        
        return string.Join(":", keyParts);
    }

    private static string GenerateFeaturedPaginationCacheKey(SearchRequest request)
    {
        var keyParts = new List<string>
        {
            FeaturedCacheKey,
            "paginated",
            request.Category?.ToString() ?? "all",
            request.MinPrice?.ToString() ?? "nomin",
            request.MaxPrice?.ToString() ?? "nomax",
            request.SortBy ?? "default",
            request.SortOrder ?? "asc",
            request.Page.ToString(),
            request.PageSize.ToString()
        };
        
        return string.Join(":", keyParts);
    }

    // Cache invalidation methods
    private async Task InvalidateCatalogCacheAsync()
    {
        var cacheKeys = new[]
        {
            GenerateCatalogCacheKey(null),
            GenerateCatalogCacheKey(AccountCategory.Fortnite),
            GenerateCatalogCacheKey(AccountCategory.EpicGames)
        };

        var tasks = cacheKeys.Select(key => SafeRemoveFromCacheAsync(key));
        await Task.WhenAll(tasks);
    }

    private async Task InvalidateAccountDetailsCacheAsync(Guid id)
    {
        var cacheKey = GenerateAccountDetailsCacheKey(id);
        await SafeRemoveFromCacheAsync(cacheKey);
    }

    private async Task InvalidateFeaturedCacheAsync()
    {
        await SafeRemoveFromCacheAsync(FeaturedCacheKey);
    }

    private async Task InvalidateSellerCacheAsync(Guid sellerId)
    {
        var cacheKey = GenerateSellerListingsCacheKey(sellerId);
        await SafeRemoveFromCacheAsync(cacheKey);
    }

    private async Task SafeRemoveFromCacheAsync(string cacheKey)
    {
        try
        {
            await _cache.RemoveAsync(cacheKey);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Error removing cache key {CacheKey}", cacheKey);
        }
    }


}