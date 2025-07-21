using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;

public interface IQueryOptimizationService
{
    // User operations
    Task<User?> GetUserByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<decimal> GetUserBalanceAsync(Guid userId);

    // Account listing operations
    Task<IEnumerable<AccountListing>> GetListingsByCategoryAsync(AccountCategory category);
    Task<AccountListing?> GetListingByIdAsync(Guid id);
    Task<IEnumerable<AccountListing>> GetListingsBySellerAsync(Guid sellerId);
    Task<IEnumerable<AccountListing>> GetFeaturedListingsAsync();
    Task<IEnumerable<AccountListing>> GetListingsByPriceRangeAsync(decimal minPrice, decimal maxPrice);

    // Count operations
    Task<int> GetTotalListingsCountAsync();
    Task<int> GetListingsCountByCategoryAsync(AccountCategory category);
    Task<int> GetListingsCountByStatusAsync(AccountStatus status);
    Task<int> GetSellerListingsCountAsync(Guid sellerId);
    Task<int> GetBuyerPurchasesCountAsync(Guid buyerId);

    // Authentication operations
    Task<ApiKey?> GetApiKeyByHashAsync(string keyHash);
    Task<PromoCode?> GetPromoCodeByCodeAsync(string code);
    Task<RefreshToken?> GetRefreshTokenAsync(string token);

    // Purchase and transaction operations
    Task<IEnumerable<Purchase>> GetPurchasesByBuyerAsync(Guid buyerId);
    Task<IEnumerable<Transaction>> GetTransactionsByUserAsync(Guid userId);
}