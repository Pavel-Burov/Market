using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace EpicGamesMarketplace.Infrastructure.Caching;

public class CacheWarmupBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CacheWarmupBackgroundService> _logger;
    private readonly TimeSpan _warmupInterval = TimeSpan.FromHours(2); // Warm up cache every 2 hours

    public CacheWarmupBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<CacheWarmupBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Initial warmup after a short delay to allow application to fully start
        await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken);
        
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var cacheWarmupService = scope.ServiceProvider.GetRequiredService<ICacheWarmupService>();

                _logger.LogInformation("Starting scheduled cache warmup");

                // Run warmup tasks in parallel
                var warmupTasks = new[]
                {
                    cacheWarmupService.WarmupCatalogCacheAsync(),
                    cacheWarmupService.WarmupFeaturedCacheAsync(),
                    cacheWarmupService.WarmupPopularSearchesAsync()
                };

                await Task.WhenAll(warmupTasks);

                _logger.LogInformation("Scheduled cache warmup completed successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during scheduled cache warmup");
            }

            // Wait for the next warmup cycle
            await Task.Delay(_warmupInterval, stoppingToken);
        }
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Cache warmup background service starting");
        await base.StartAsync(cancellationToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Cache warmup background service stopping");
        await base.StopAsync(cancellationToken);
    }
}