namespace EpicGamesMarketplace.Infrastructure.Caching;

public interface ICacheWarmupService
{
    Task WarmupCatalogCacheAsync();
    Task WarmupFeaturedCacheAsync();
    Task WarmupPopularSearchesAsync();
}