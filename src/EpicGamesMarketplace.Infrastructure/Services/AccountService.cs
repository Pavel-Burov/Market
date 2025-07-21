using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace EpicGamesMarketplace.Infrastructure.Services;

public class AccountService : IAccountService
{
    private readonly IAccountListingRepository _accountListingRepository;
    private readonly IPromoCodeRepository _promoCodeRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AccountService> _logger;

    public AccountService(
        IAccountListingRepository accountListingRepository,
        IPromoCodeRepository promoCodeRepository,
        IUserRepository userRepository,
        ITagRepository tagRepository,
        IUnitOfWork unitOfWork,
        ILogger<AccountService> logger)
    {
        _accountListingRepository = accountListingRepository;
        _promoCodeRepository = promoCodeRepository;
        _userRepository = userRepository;
        _tagRepository = tagRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<CreateAccountListingResponse> CreateListingAsync(CreateAccountListingRequest request)
    {
        try
        {
            // Validate seller exists and has seller role
            var seller = await _userRepository.GetByIdAsync(request.SellerId);
            if (seller == null)
            {
                return new CreateAccountListingResponse
                {
                    Success = false,
                    Error = "Seller not found"
                };
            }

            if (seller.Role != UserRole.Seller && seller.Role != UserRole.Admin)
            {
                return new CreateAccountListingResponse
                {
                    Success = false,
                    Error = "User does not have seller permissions"
                };
            }

            // Validate and link promo code if provided
            PromoCode? promoCode = null;
            if (!string.IsNullOrEmpty(request.PromoCode))
            {
                promoCode = await _promoCodeRepository.GetByCodeAsync(request.PromoCode);
                if (promoCode == null)
                {
                    _logger.LogWarning("Invalid promo code provided: {PromoCode}", request.PromoCode);
                    // Continue without promo code rather than failing
                }
                else if (!promoCode.IsActive || (promoCode.ExpiresAt.HasValue && promoCode.ExpiresAt < DateTime.UtcNow))
                {
                    _logger.LogWarning("Expired or inactive promo code provided: {PromoCode}", request.PromoCode);
                    promoCode = null; // Don't use expired/inactive codes
                }
            }

            // Validate category
            if (!Enum.IsDefined(typeof(AccountCategory), request.CategoryId))
            {
                return new CreateAccountListingResponse
                {
                    Success = false,
                    Error = "Invalid category"
                };
            }

            // Create account listing
            var accountListing = new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                Price = request.Price,
                Category = (AccountCategory)request.CategoryId,
                Status = AccountStatus.Pending,
                IsNegotiable = request.IsNegotiable,
                IsFeatured = request.IsFeatured,
                SellerId = request.SellerId,
                PromoCodeId = promoCode?.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create Epic account data
            var epicData = new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountId = request.AccountId,
                Email = request.Email,
                Password = request.Password,
                EmailPassword = request.EmailPassword,
                TotalValue = request.EpicGamesValue,
                TotalGames = request.TotalGames,
                Games = request.Games,
                EpicGamesTitles = request.EpicGamesTitles,
                TotalCostRub = request.TotalCostRub,
                TotalCostUsd = request.TotalCostUsd,
                FormattedTotalRub = request.FormattedTotalRub,
                FormattedTotalUsd = request.FormattedTotalUsd,
                AccountListingId = accountListing.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            accountListing.EpicData = epicData;

            // Create Fortnite data if provided
            if (request.TotalItems > 0 || request.FortniteValue > 0)
            {
                var fortniteData = new FortniteAccountData
                {
                    Id = Guid.NewGuid(),
                    FortniteValue = request.FortniteValue,
                    TotalItems = request.TotalItems,
                    OutfitCount = request.OutfitCount,
                    BackpackCount = request.BackpackCount,
                    PickaxeCount = request.PickaxeCount,
                    GliderCount = request.GliderCount,
                    WrapCount = request.WrapCount,
                    EmoteCount = request.EmoteCount,
                    TypeCounts = request.TypeCounts,
                    AccountListingId = accountListing.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Add Fortnite items
                foreach (var itemDto in request.Outfits)
                {
                    var fortniteItem = new FortniteItem
                    {
                        Id = Guid.NewGuid(),
                        ItemId = itemDto.ItemId,
                        Name = itemDto.Name,
                        Rarity = itemDto.Rarity,
                        Type = itemDto.Type,
                        IconUrl = itemDto.IconUrl,
                        Description = itemDto.Description,
                        Value = itemDto.Value,
                        FortniteAccountDataId = fortniteData.Id,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    fortniteData.Items.Add(fortniteItem);
                }

                accountListing.FortniteData = fortniteData;
            }

            // Add screenshots
            foreach (var screenshotUrl in request.Screenshots)
            {
                var screenshot = new Screenshot
                {
                    Id = Guid.NewGuid(),
                    Url = screenshotUrl,
                    AccountListingId = accountListing.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                accountListing.Screenshots.Add(screenshot);
            }

            // Add tags (many-to-many relationship)
            foreach (var tagName in request.Tags)
            {
                if (string.IsNullOrWhiteSpace(tagName)) continue;
                
                // Find existing tag or create new one
                var existingTag = await _tagRepository.GetByNameAsync(tagName.Trim());
                if (existingTag != null)
                {
                    accountListing.Tags.Add(existingTag);
                }
                else
                {
                    var newTag = new Tag
                    {
                        Id = Guid.NewGuid(),
                        Name = tagName.Trim(),
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    accountListing.Tags.Add(newTag);
                }
            }

            // Save to database
            await _accountListingRepository.AddAsync(accountListing);
            
            // Update promo code usage count if used
            if (promoCode != null)
            {
                promoCode.UsageCount++;
                promoCode.UpdatedAt = DateTime.UtcNow;
                await _promoCodeRepository.UpdateAsync(promoCode);
            }

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Account listing created successfully: {ListingId}", accountListing.Id);

            return new CreateAccountListingResponse
            {
                Success = true,
                Message = "Account listing created successfully",
                ListingId = accountListing.Id,
                ListingUrl = $"/accounts/{accountListing.Id}",
                Status = accountListing.Status.ToString()
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating account listing for seller {SellerId}", request.SellerId);
            return new CreateAccountListingResponse
            {
                Success = false,
                Error = "An error occurred while creating the account listing"
            };
        }
    }

    public async Task<IEnumerable<AccountListingDto>> GetCatalogAsync(AccountCategory? category = null)
    {
        try
        {
            IEnumerable<AccountListing> listings;
            
            if (category.HasValue)
            {
                listings = await _accountListingRepository.GetByCategoryAsync(category.Value);
            }
            else
            {
                listings = await _accountListingRepository.GetAvailableAsync();
            }

            return listings.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving catalog with category {Category}", category);
            return Enumerable.Empty<AccountListingDto>();
        }
    }

    public async Task<AccountListingDto?> GetByIdAsync(Guid id)
    {
        try
        {
            var listing = await _accountListingRepository.GetWithDetailsAsync(id);
            return listing != null ? MapToDto(listing) : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving account listing {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<AccountListingDto>> GetBySellerAsync(Guid sellerId)
    {
        try
        {
            var listings = await _accountListingRepository.GetBySellerAsync(sellerId);
            return listings.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving listings for seller {SellerId}", sellerId);
            return Enumerable.Empty<AccountListingDto>();
        }
    }

    public async Task<IEnumerable<AccountListingDto>> SearchAsync(string query)
    {
        try
        {
            var listings = await _accountListingRepository.SearchAsync(query);
            return listings.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching listings with query {Query}", query);
            return Enumerable.Empty<AccountListingDto>();
        }
    }

    public async Task<SearchResultDto<AccountListingDto>> SearchWithPaginationAsync(SearchRequest request)
    {
        try
        {
            var (items, totalCount) = await _accountListingRepository.SearchWithPaginationAsync(
                request.Query,
                request.Category,
                request.MinPrice,
                request.MaxPrice,
                request.Status,
                request.IsFeatured,
                request.SortBy ?? "CreatedAt",
                request.SortOrder ?? "desc",
                request.Page,
                request.PageSize);

            return new SearchResultDto<AccountListingDto>
            {
                Items = items.Select(MapToDto),
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching listings with pagination. Query: {Query}, Page: {Page}", request.Query, request.Page);
            return new SearchResultDto<AccountListingDto>
            {
                Items = Enumerable.Empty<AccountListingDto>(),
                TotalCount = 0,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }
    }

    public async Task<IEnumerable<AccountListingDto>> SearchByCategoryAsync(string query, AccountCategory category)
    {
        try
        {
            var listings = await _accountListingRepository.SearchByCategoryAsync(query, category);
            return listings.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching listings by category. Query: {Query}, Category: {Category}", query, category);
            return Enumerable.Empty<AccountListingDto>();
        }
    }

    public async Task<IEnumerable<AccountListingDto>> SearchByPriceRangeAsync(string query, decimal? minPrice, decimal? maxPrice)
    {
        try
        {
            var listings = await _accountListingRepository.SearchByPriceRangeAsync(query, minPrice, maxPrice);
            return listings.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching listings by price range. Query: {Query}, MinPrice: {MinPrice}, MaxPrice: {MaxPrice}", 
                query, minPrice, maxPrice);
            return Enumerable.Empty<AccountListingDto>();
        }
    }

    public async Task<IEnumerable<AccountListingDto>> GetFeaturedAsync()
    {
        try
        {
            var listings = await _accountListingRepository.GetFeaturedAsync();
            return listings.Select(MapToDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving featured listings");
            return Enumerable.Empty<AccountListingDto>();
        }
    }

    public async Task<bool> UpdateStatusAsync(Guid id, AccountStatus status)
    {
        try
        {
            var listing = await _accountListingRepository.GetByIdAsync(id);
            if (listing == null)
            {
                return false;
            }

            listing.Status = status;
            listing.UpdatedAt = DateTime.UtcNow;
            
            await _accountListingRepository.UpdateAsync(listing);
            await _unitOfWork.SaveChangesAsync();
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating status for listing {Id}", id);
            return false;
        }
    }

    private static AccountListingDto MapToDto(AccountListing listing)
    {
        return new AccountListingDto
        {
            Id = listing.Id,
            Title = listing.Title,
            Description = listing.Description,
            Price = listing.Price,
            Category = listing.Category,
            Status = listing.Status,
            IsNegotiable = listing.IsNegotiable,
            IsFeatured = listing.IsFeatured,
            CreatedAt = listing.CreatedAt,
            UpdatedAt = listing.UpdatedAt,
            SellerId = listing.SellerId,
            SellerName = listing.Seller?.Profile?.FirstName ?? "Unknown",
            EpicData = listing.EpicData != null ? new EpicAccountDataDto
            {
                AccountId = listing.EpicData.AccountId,
                Email = listing.EpicData.Email,
                TotalValue = listing.EpicData.TotalValue,
                TotalGames = listing.EpicData.TotalGames,
                Games = listing.EpicData.Games,
                EpicGamesTitles = listing.EpicData.EpicGamesTitles,
                TotalCostRub = listing.EpicData.TotalCostRub,
                TotalCostUsd = listing.EpicData.TotalCostUsd,
                FormattedTotalRub = listing.EpicData.FormattedTotalRub,
                FormattedTotalUsd = listing.EpicData.FormattedTotalUsd
            } : null,
            FortniteData = listing.FortniteData != null ? new FortniteAccountDataDto
            {
                FortniteValue = listing.FortniteData.FortniteValue,
                TotalItems = listing.FortniteData.TotalItems,
                OutfitCount = listing.FortniteData.OutfitCount,
                BackpackCount = listing.FortniteData.BackpackCount,
                PickaxeCount = listing.FortniteData.PickaxeCount,
                GliderCount = listing.FortniteData.GliderCount,
                WrapCount = listing.FortniteData.WrapCount,
                EmoteCount = listing.FortniteData.EmoteCount,
                TypeCounts = listing.FortniteData.TypeCounts,
                Items = listing.FortniteData.Items.Select(item => new FortniteItemDto
                {
                    ItemId = item.ItemId,
                    Name = item.Name,
                    Rarity = item.Rarity,
                    Type = item.Type,
                    IconUrl = item.IconUrl,
                    Description = item.Description,
                    Value = item.Value
                }).ToList()
            } : null,
            Screenshots = listing.Screenshots.Select(s => s.Url).ToList(),
            Tags = listing.Tags.Select(t => t.Name).ToList(),
            PromoCode = listing.PromoCode?.Code
        };
    }
}