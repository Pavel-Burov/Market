using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace EpicGamesMarketplace.Infrastructure.Caching;

public class CacheWarmupService : ICacheWarmupService
{
    private readonly IAccountService _accountService;
    private readonly ILogger<CacheWarmupService> _logger;

    // Popular search terms that should be pre-cached
    private readonly string[] _popularSearchTerms = 
    {
        "fortnite",
        "epic games",
        "rare skins",
        "battle pass",
        "vbucks",
        "legendary",
        "mythic",
        "exclusive",
        "og",
        "season 1"
    };

    public CacheWarmupService(IAccountService accountService, ILogger<CacheWarmupService> logger)
    {
        _accountService = accountService;
        _logger = logger;
    }

    public async Task WarmupCatalogCacheAsync()
    {
        try
        {
            _logger.LogInformation("Starting catalog cache warmup");

            // Warm up catalog for all categories
            var catalogTasks = new List<Task>
            {
                _accountService.GetCatalogAsync(), // All categories
                _accountService.GetCatalogAsync(AccountCategory.Fortnite),
                _accountService.GetCatalogAsync(AccountCategory.EpicGames)
            };

            await Task.WhenAll(catalogTasks);
            
            _logger.LogInformation("Catalog cache warmup completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during catalog cache warmup");
        }
    }

    public async Task WarmupFeaturedCacheAsync()
    {
        try
        {
            _logger.LogInformation("Starting featured cache warmup");
            
            await _accountService.GetFeaturedAsync();
            
            _logger.LogInformation("Featured cache warmup completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during featured cache warmup");
        }
    }

    public async Task WarmupPopularSearchesAsync()
    {
        try
        {
            _logger.LogInformation("Starting popular searches cache warmup");

            var searchTasks = _popularSearchTerms.Select(term => _accountService.SearchAsync(term));
            await Task.WhenAll(searchTasks);

            // Also warm up category-specific searches for popular terms
            var categorySearchTasks = new List<Task>();
            foreach (var term in _popularSearchTerms.Take(5)) // Limit to top 5 to avoid too many requests
            {
                categorySearchTasks.Add(_accountService.SearchByCategoryAsync(term, AccountCategory.Fortnite));
                categorySearchTasks.Add(_accountService.SearchByCategoryAsync(term, AccountCategory.EpicGames));
            }

            await Task.WhenAll(categorySearchTasks);
            
            _logger.LogInformation("Popular searches cache warmup completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during popular searches cache warmup");
        }
    }
}