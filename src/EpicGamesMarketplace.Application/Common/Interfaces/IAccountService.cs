using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IAccountService
{
    Task<CreateAccountListingResponse> CreateListingAsync(CreateAccountListingRequest request);
    Task<IEnumerable<AccountListingDto>> GetCatalogAsync(AccountCategory? category = null);
    Task<AccountListingDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<AccountListingDto>> GetBySellerAsync(Guid sellerId);
    Task<IEnumerable<AccountListingDto>> SearchAsync(string query);
    Task<SearchResultDto<AccountListingDto>> SearchWithPaginationAsync(SearchRequest request);
    Task<IEnumerable<AccountListingDto>> SearchByCategoryAsync(string query, AccountCategory category);
    Task<IEnumerable<AccountListingDto>> SearchByPriceRangeAsync(string query, decimal? minPrice, decimal? maxPrice);
    Task<IEnumerable<AccountListingDto>> GetFeaturedAsync();
    Task<bool> UpdateStatusAsync(Guid id, AccountStatus status);
}