using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Common;

public interface IAccountListingRepository : IRepository<AccountListing>
{
    Task<IEnumerable<AccountListing>> GetByCategoryAsync(AccountCategory category);
    Task<IEnumerable<AccountListing>> GetBySellerAsync(Guid sellerId);
    Task<IEnumerable<AccountListing>> GetByStatusAsync(AccountStatus status);
    Task<IEnumerable<AccountListing>> GetByPromoCodeAsync(Guid promoCodeId);
    Task<IEnumerable<AccountListing>> SearchAsync(string query);
    Task<IEnumerable<AccountListing>> SearchWithRankingAsync(string query, int limit = 50);
    Task<IEnumerable<AccountListing>> SearchByCategoryAsync(string query, AccountCategory category);
    Task<IEnumerable<AccountListing>> SearchByPriceRangeAsync(string query, decimal? minPrice, decimal? maxPrice);
    Task<AccountListing?> GetWithDetailsAsync(Guid id);
    Task<IEnumerable<AccountListing>> GetFeaturedAsync();
    Task<IEnumerable<AccountListing>> GetAvailableAsync();
    Task<(IEnumerable<AccountListing> Items, int TotalCount)> SearchWithPaginationAsync(
        string? query, 
        AccountCategory? category, 
        decimal? minPrice, 
        decimal? maxPrice, 
        AccountStatus? status,
        bool? isFeatured,
        string sortBy, 
        string sortOrder, 
        int page, 
        int pageSize);
    Task<int> GetTotalCountAsync();
    Task<int> GetCountByCategoryAsync(AccountCategory category);
    Task<int> GetCountByStatusAsync(AccountStatus status);
}