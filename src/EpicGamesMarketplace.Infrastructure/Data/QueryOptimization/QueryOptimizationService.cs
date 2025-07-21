using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;

public class QueryOptimizationService : IQueryOptimizationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<QueryOptimizationService> _logger;

    public QueryOptimizationService(ApplicationDbContext context, ILogger<QueryOptimizationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        try
        {
            return await CompiledQueries.GetUserByEmailAsync(_context, email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by email {Email}", email);
            return null;
        }
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        try
        {
            return await CompiledQueries.EmailExistsAsync(_context, email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if email exists {Email}", email);
            return false;
        }
    }

    public async Task<decimal> GetUserBalanceAsync(Guid userId)
    {
        try
        {
            return await CompiledQueries.GetUserBalanceAsync(_context, userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user balance {UserId}", userId);
            return 0;
        }
    }

    public async Task<IEnumerable<AccountListing>> GetListingsByCategoryAsync(AccountCategory category)
    {
        try
        {
            var results = new List<AccountListing>();
            await foreach (var listing in CompiledQueries.GetListingsByCategoryAsync(_context, category))
            {
                results.Add(listing);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting listings by category {Category}", category);
            return Enumerable.Empty<AccountListing>();
        }
    }

    public async Task<AccountListing?> GetListingByIdAsync(Guid id)
    {
        try
        {
            return await CompiledQueries.GetListingByIdAsync(_context, id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting listing by id {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<AccountListing>> GetListingsBySellerAsync(Guid sellerId)
    {
        try
        {
            var results = new List<AccountListing>();
            await foreach (var listing in CompiledQueries.GetListingsBySellerAsync(_context, sellerId))
            {
                results.Add(listing);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting listings by seller {SellerId}", sellerId);
            return Enumerable.Empty<AccountListing>();
        }
    }

    public async Task<IEnumerable<AccountListing>> GetFeaturedListingsAsync()
    {
        try
        {
            var results = new List<AccountListing>();
            await foreach (var listing in CompiledQueries.GetFeaturedListingsAsync(_context))
            {
                results.Add(listing);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting featured listings");
            return Enumerable.Empty<AccountListing>();
        }
    }

    public async Task<IEnumerable<AccountListing>> GetListingsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
    {
        try
        {
            var results = new List<AccountListing>();
            await foreach (var listing in CompiledQueries.GetListingsByPriceRangeAsync(_context, minPrice, maxPrice))
            {
                results.Add(listing);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting listings by price range {MinPrice}-{MaxPrice}", minPrice, maxPrice);
            return Enumerable.Empty<AccountListing>();
        }
    }

    public async Task<int> GetTotalListingsCountAsync()
    {
        try
        {
            return await CompiledQueries.GetTotalListingsCountAsync(_context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting total listings count");
            return 0;
        }
    }

    public async Task<int> GetListingsCountByCategoryAsync(AccountCategory category)
    {
        try
        {
            return await CompiledQueries.GetListingsCountByCategoryAsync(_context, category);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting listings count by category {Category}", category);
            return 0;
        }
    }

    public async Task<int> GetListingsCountByStatusAsync(AccountStatus status)
    {
        try
        {
            return await CompiledQueries.GetListingsCountByStatusAsync(_context, status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting listings count by status {Status}", status);
            return 0;
        }
    }

    public async Task<int> GetSellerListingsCountAsync(Guid sellerId)
    {
        try
        {
            return await CompiledQueries.GetSellerListingsCountAsync(_context, sellerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting seller listings count {SellerId}", sellerId);
            return 0;
        }
    }

    public async Task<int> GetBuyerPurchasesCountAsync(Guid buyerId)
    {
        try
        {
            return await CompiledQueries.GetBuyerPurchasesCountAsync(_context, buyerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting buyer purchases count {BuyerId}", buyerId);
            return 0;
        }
    }

    public async Task<ApiKey?> GetApiKeyByHashAsync(string keyHash)
    {
        try
        {
            return await CompiledQueries.GetApiKeyByHashAsync(_context, keyHash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting API key by hash");
            return null;
        }
    }

    public async Task<PromoCode?> GetPromoCodeByCodeAsync(string code)
    {
        try
        {
            return await CompiledQueries.GetPromoCodeByCodeAsync(_context, code);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting promo code by code {Code}", code);
            return null;
        }
    }

    public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
    {
        try
        {
            return await CompiledQueries.GetRefreshTokenAsync(_context, token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting refresh token");
            return null;
        }
    }

    public async Task<IEnumerable<Purchase>> GetPurchasesByBuyerAsync(Guid buyerId)
    {
        try
        {
            var results = new List<Purchase>();
            await foreach (var purchase in CompiledQueries.GetPurchasesByBuyerAsync(_context, buyerId))
            {
                results.Add(purchase);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting purchases by buyer {BuyerId}", buyerId);
            return Enumerable.Empty<Purchase>();
        }
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByUserAsync(Guid userId)
    {
        try
        {
            var results = new List<Transaction>();
            await foreach (var transaction in CompiledQueries.GetTransactionsByUserAsync(_context, userId))
            {
                results.Add(transaction);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting transactions by user {UserId}", userId);
            return Enumerable.Empty<Transaction>();
        }
    }
}