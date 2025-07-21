using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Infrastructure.Caching;
using EpicGamesMarketplace.Infrastructure.Data;
using EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;
using EpicGamesMarketplace.Infrastructure.Data.Repositories;
using EpicGamesMarketplace.Infrastructure.Identity;
using EpicGamesMarketplace.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Distributed;

namespace EpicGamesMarketplace.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Redis Cache
        var redisConnectionString = configuration.GetConnectionString("Redis");
        if (!string.IsNullOrEmpty(redisConnectionString))
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
            });
        }
        else
        {
            // Fallback to in-memory cache if Redis is not configured
            services.AddDistributedMemoryCache();
        }

        // JWT Configuration
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        // Authentication Services
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IApiKeyService, ApiKeyService>();
        services.AddScoped<IRoleManagementService, RoleManagementService>();
        
        // User Services
        services.AddScoped<IUserService, Services.UserService>();
        services.AddScoped<IDashboardService, Services.DashboardService>();
        services.AddScoped<IBalanceService, Services.BalanceService>();
        
        // Account Services with caching decorator
        services.AddScoped<Services.AccountService>();
        services.AddScoped<IAccountService>(provider =>
        {
            var baseService = provider.GetRequiredService<Services.AccountService>();
            var cache = provider.GetRequiredService<IDistributedCache>();
            var logger = provider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<CachedAccountService>>();
            return new CachedAccountService(baseService, cache, logger);
        });

        // Caching Services
        services.AddScoped<ICacheWarmupService, CacheWarmupService>();
        services.AddHostedService<CacheWarmupBackgroundService>();

        // Query Optimization Services
        services.AddScoped<IQueryOptimizationService, QueryOptimizationService>();
        services.AddScoped<IDatabaseOptimizationService, DatabaseOptimizationService>();

        // Repositories
        services.AddScoped(typeof(IRepository<>), typeof(BaseRepository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPromoCodeRepository, PromoCodeRepository>();
        services.AddScoped<Domain.Common.IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IApiKeyRepository, ApiKeyRepository>();
        services.AddScoped<IPurchaseRepository, PurchaseRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        
        // Account listing repository with caching decorator
        services.AddScoped<AccountListingRepository>();
        services.AddScoped<IAccountListingRepository>(provider =>
        {
            var baseRepository = provider.GetRequiredService<AccountListingRepository>();
            var cache = provider.GetRequiredService<IDistributedCache>();
            return new CachedAccountListingRepository(baseRepository, cache);
        });

        // Database seeder
        services.AddScoped<DatabaseSeeder>();

        return services;
    }

    public static IServiceCollection AddAuthenticationAndAuthorization(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure authorization policies
        services.AddAuthorization(options =>
        {
            AuthorizationPolicies.ConfigurePolicies(options);
        });

        // Add API Key authentication scheme
        services.AddAuthentication()
            .AddScheme<ApiKeyAuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
                ApiKeyAuthenticationSchemeOptions.DefaultScheme, 
                options => { });

        return services;
    }
}