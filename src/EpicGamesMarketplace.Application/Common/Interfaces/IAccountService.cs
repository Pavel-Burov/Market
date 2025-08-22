using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IAccountService
{
    Task<CreateAccountListingResponse> CreateListingAsync(CreateAccountListingRequest request);
    Task<MarketplaceFullDataResponse> CreateListingWithFullDataAsync(MarketplaceFullDataRequest request);
    Task<IEnumerable<AccountListingDto>> GetCatalogAsync(AccountCategory? category = null);
    Task<SearchResultDto<AccountListingDto>> GetCatalogWithPaginationAsync(SearchRequest request);
    Task<AccountListingDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<AccountListingDto>> GetBySellerAsync(Guid sellerId);
    Task<IEnumerable<AccountListingDto>> SearchAsync(string query);
    Task<SearchResultDto<AccountListingDto>> SearchWithPaginationAsync(SearchRequest request);
    Task<IEnumerable<AccountListingDto>> SearchByCategoryAsync(string query, AccountCategory category);
    Task<IEnumerable<AccountListingDto>> SearchByPriceRangeAsync(string query, decimal? minPrice, decimal? maxPrice);
    Task<IEnumerable<AccountListingDto>> GetFeaturedAsync();
    Task<SearchResultDto<AccountListingDto>> GetFeaturedWithPaginationAsync(SearchRequest request);
    Task<bool> UpdateStatusAsync(Guid id, AccountStatus status);
    Task<PurchaseResponse> PurchaseAccountAsync(Guid accountId, Guid buyerId, PurchaseRequest request);


}