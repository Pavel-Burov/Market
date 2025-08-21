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
    private readonly IUserRepository _userRepository;
    private readonly ITagRepository _tagRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AccountService> _logger;

    public AccountService(
        IAccountListingRepository accountListingRepository,
        IUserRepository userRepository,
        ITagRepository tagRepository,
        IPurchaseRepository purchaseRepository,
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork,
        ILogger<AccountService> logger)
    {
        _accountListingRepository = accountListingRepository;
        _userRepository = userRepository;
        _tagRepository = tagRepository;
        _purchaseRepository = purchaseRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<CreateAccountListingResponse> CreateListingAsync(CreateAccountListingRequest request)
    {
        try
        {
            // Validate seller exists and has seller role
            if (!Guid.TryParse(request.SellerId, out var sellerId))
            {
                return new CreateAccountListingResponse
                {
                    Success = false,
                    Error = "Invalid seller ID format"
                };
            }

            var seller = await _userRepository.GetByIdAsync(sellerId);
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
                SellerId = sellerId,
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
                EpicGamesTitles = request.Games, // Используем games для backward compatibility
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
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Account listing created successfully: {ListingId}", accountListing.Id);

            // Convert RUB to USD (approximate rate: 1 USD = 90 RUB)
            const decimal usdRate = 90m;
            var priceUsd = Math.Round(request.Price / usdRate, 2);

            return new CreateAccountListingResponse
            {
                Success = true,
                Message = "Аккаунт успешно добавлен на маркетплейс",
                Data = new AccountListingCreatedDto
                {
                    Id = accountListing.Id,
                    Title = request.Title,
                    Price = new MoneyDto(request.Price, "RUB")
                    {
                        ExchangeRates = new Dictionary<string, decimal> { { "USD", priceUsd } }
                    },
                    Category = ((AccountCategory)request.CategoryId).ToString(),
                    Status = "pending_review",
                    ListingUrl = $"https://marketplace.example.com/listings/{accountListing.Id}",
                    EstimatedApprovalTime = "1-2 business days",
                    SellerGuidelinesUrl = "https://marketplace.example.com/guidelines"
                },
                Status = "pending_review"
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

    public async Task<MarketplaceFullDataResponse> CreateListingWithFullDataAsync(MarketplaceFullDataRequest request)
    {
        try
        {
            // Validate seller exists
            if (!Guid.TryParse(request.SellerId, out var sellerId))
            {
                return new MarketplaceFullDataResponse
                {
                    Success = false,
                    Error = "Invalid seller ID format"
                };
            }

            var seller = await _userRepository.GetByIdAsync(sellerId);
            if (seller == null)
            {
                return new MarketplaceFullDataResponse
                {
                    Success = false,
                    Error = "Seller not found"
                };
            }

            if (seller.Role != UserRole.Seller && seller.Role != UserRole.Admin)
            {
                return new MarketplaceFullDataResponse
                {
                    Success = false,
                    Error = "User does not have seller permissions"
                };
            }

            // Validate category
            if (!Enum.IsDefined(typeof(AccountCategory), request.ListingDetails.CategoryId))
            {
                return new MarketplaceFullDataResponse
                {
                    Success = false,
                    Error = "Invalid category"
                };
            }

            // Create account listing
            var accountListing = new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = request.ListingDetails.Title,
                Description = request.ListingDetails.Description,
                Price = request.ListingDetails.Price,
                Category = (AccountCategory)request.ListingDetails.CategoryId,
                Status = AccountStatus.Pending,
                IsNegotiable = request.ListingDetails.IsNegotiable,
                IsFeatured = request.ListingDetails.IsFeatured,
                SellerId = sellerId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create Epic account data
            var epicData = new EpicAccountData
            {
                Id = Guid.NewGuid(),
                AccountId = request.AccountCredentials.Username ?? request.AccountCredentials.Email ?? "unknown",
                Email = request.AccountCredentials.Email,
                Password = request.AccountCredentials.Password,
                EmailPassword = request.AccountCredentials.EmailPassword,
                TotalValue = request.EpicGamesData.TotalValue,
                TotalGames = request.EpicGamesData.TotalGames,
                Games = request.EpicGamesData.Games?.Select(g => g.Name).ToList() ?? new List<string>(),
                EpicGamesTitles = request.EpicGamesData.Games?.Select(g => g.Name).ToList() ?? new List<string>(),
                TotalCostRub = request.EpicGamesData.TotalCostRub,
                TotalCostUsd = request.EpicGamesData.TotalCostUsd,
                FormattedTotalRub = request.EpicGamesData.FormattedTotalRub,
                FormattedTotalUsd = request.EpicGamesData.FormattedTotalUsd,
                AccountListingId = accountListing.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Add detailed Epic Games
            foreach (var game in request.EpicGamesData.Games ?? new List<GameInfoDto>())
            {
                var epicGame = new EpicGame
                {
                    Id = Guid.NewGuid(),
                    Name = game.Name,
                    EstimatedValue = game.EstimatedValue,
                    OriginalPriceRub = game.OriginalPriceRub,
                    OriginalPriceUsd = game.OriginalPriceUsd,
                    EpicAccountDataId = epicData.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                epicData.EpicGames.Add(epicGame);
            }

            accountListing.EpicData = epicData;

            // Create Fortnite data if provided
            if (request.FortniteData != null && (request.FortniteData.TotalItems > 0 || request.FortniteData.TotalValue > 0))
            {
                var fortniteData = new FortniteAccountData
                {
                    Id = Guid.NewGuid(),
                    FortniteValue = request.FortniteData.TotalValue,
                    TotalItems = request.FortniteData.TotalItems,
                    OutfitCount = request.FortniteData.OutfitCount,
                    BackpackCount = request.FortniteData.BackpackCount,
                    PickaxeCount = request.FortniteData.PickaxeCount,
                    GliderCount = request.FortniteData.GliderCount,
                    WrapCount = request.FortniteData.WrapCount,
                    EmoteCount = request.FortniteData.EmoteCount,
                    TypeCounts = request.FortniteData.TypeCounts,
                    AccountListingId = accountListing.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Add Fortnite items
                foreach (var itemDto in request.FortniteData.Outfits ?? new List<FortniteItemDto>())
                {
                    var fortniteItem = new FortniteItem
                    {
                        Id = Guid.NewGuid(),
                        ItemId = itemDto.Id,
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

            // Create processing data if provided
            if (request.DatabaseData != null)
            {
                var processingData = new AccountProcessingData
                {
                    Id = Guid.NewGuid(),
                    PromoCode = request.DatabaseData.PromoCode,
                    AccountDomain = request.DatabaseData.AccountDomain,
                    MarketStatus = request.DatabaseData.MarketStatus,
                    ItemId = request.DatabaseData.ItemId,
                    MarketItemId = request.DatabaseData.MarketItemId,
                    MarketUrl = request.DatabaseData.MarketUrl,
                    MarketError = request.DatabaseData.MarketError,
                    ProcessingStarted = request.DatabaseData.ProcessingStarted,
                    ProcessedAt = request.DatabaseData.ProcessedAt,
                    Verified = request.DatabaseData.Verified,
                    VerifiedAt = request.DatabaseData.VerifiedAt,
                    AccountValue = request.DatabaseData.AccountValue,
                    TotalValue = request.DatabaseData.TotalValue,
                    Categories = request.DatabaseData.Categories,
                    CategoryValues = request.DatabaseData.CategoryValues,
                    SoldAt = request.DatabaseData.SoldAt,
                    HoldUntil = request.DatabaseData.HoldUntil,
                    AccountListingId = accountListing.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                accountListing.ProcessingData = processingData;
            }

            // Create metadata
            var metadata = new AccountMetadata
            {
                Id = Guid.NewGuid(),
                ProcessingTime = request.Metadata.ProcessingTime,
                CheckerVersion = request.Metadata.CheckerVersion,
                ApiVersion = request.Metadata.ApiVersion,
                Timestamp = request.Metadata.Timestamp,
                SuccessRate = request.Metadata.SuccessRate,
                DataCompleteness = request.Metadata.DataCompleteness,
                AccountListingId = accountListing.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            accountListing.Metadata = metadata;

            // Create analytics
            var analytics = new AccountAnalytics
            {
                Id = Guid.NewGuid(),
                EstimatedDemand = request.Analytics.EstimatedDemand,
                PriceCompetitiveness = request.Analytics.PriceCompetitiveness,
                RecommendedCategory = request.Analytics.RecommendedCategory,
                SimilarListingsCount = request.Analytics.SimilarListingsCount,
                AverageMarketPrice = request.Analytics.AverageMarketPrice,
                PriceRangeMin = request.Analytics.PriceRange.Min,
                PriceRangeMax = request.Analytics.PriceRange.Max,
                AccountListingId = accountListing.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            accountListing.Analytics = analytics;

            // Add screenshots
            foreach (var screenshotUrl in request.ListingDetails.Screenshots ?? new List<string>())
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
            foreach (var tagName in request.ListingDetails.Tags ?? new List<string>())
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
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Account listing with full data created successfully: {ListingId}", accountListing.Id);

            return new MarketplaceFullDataResponse
            {
                Success = true,
                Message = "Account listing with full data created successfully",
                ListingId = accountListing.Id,
                ListingUrl = $"/accounts/{accountListing.Id}",
                Status = accountListing.Status.ToString(),
                ProcessingInfo = new ProcessingInfoDto
                {
                    ProcessedAt = DateTime.UtcNow,
                    ProcessingTime = request.Metadata.ProcessingTime,
                    DataComplete = request.Metadata.DataCompleteness.Values.All(x => x),
                    DataCompleteness = request.Metadata.DataCompleteness,
                    Analytics = new AnalyticsInfoDto
                    {
                        EstimatedDemand = request.Analytics.EstimatedDemand,
                        PriceCompetitiveness = request.Analytics.PriceCompetitiveness,
                        RecommendedPrice = request.Analytics.AverageMarketPrice,
                        SimilarListingsCount = request.Analytics.SimilarListingsCount
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating account listing with full data for seller {SellerId}", request.SellerId);
            return new MarketplaceFullDataResponse
            {
                Success = false,
                Error = "An error occurred while creating the account listing with full data"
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

            return new SearchResultDto<AccountListingDto>(
                items.Select(MapToDto),
                new SearchMetadataDto
                {
                    Pagination = new PaginationInfoDto
                    {
                        TotalCount = totalCount,
                        Page = request.Page,
                        PageSize = request.PageSize
                    },
                    SearchInfo = new SearchInfoDto
                    {
                        SearchType = "search",
                        ResultsFound = totalCount > 0
                    },
                    FiltersApplied = new Dictionary<string, object?>
                    {
                        ["query"] = request.Query,
                        ["category"] = request.Category,
                        ["minPrice"] = request.MinPrice,
                        ["maxPrice"] = request.MaxPrice,
                        ["status"] = request.Status,
                        ["isFeatured"] = request.IsFeatured
                    },
                    SortInfo = new SortInfoDto
                    {
                        SortBy = request.SortBy ?? "CreatedAt",
                        SortOrder = request.SortOrder ?? "desc"
                    },
                    Performance = new SearchPerformanceDto
                    {
                        SearchTimeMs = 0,
                        TotalTimeMs = 0,
                        Cached = false
                    }
                }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching listings with pagination. Query: {Query}, Page: {Page}", request.Query, request.Page);
            return new SearchResultDto<AccountListingDto>(
                Enumerable.Empty<AccountListingDto>(),
                new SearchMetadataDto
                {
                    Pagination = new PaginationInfoDto
                    {
                        TotalCount = 0,
                        Page = request.Page,
                        PageSize = request.PageSize
                    },
                    SearchInfo = new SearchInfoDto
                    {
                        SearchType = "search",
                        ResultsFound = false
                    }
                }
            );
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
        const decimal usdRate = 90m; // Approximate conversion rate
        var priceUsd = Math.Round(listing.Price / usdRate, 2);
        
        return new AccountListingDto
        {
            Id = listing.Id,
            Title = listing.Title,
            Description = listing.Description,
            Price = new MoneyDto(listing.Price, "RUB")
            {
                ExchangeRates = new Dictionary<string, decimal>
                {
                    { "USD", priceUsd }
                }
            },
            Category = listing.Category.ToString(),
            Status = listing.Status.ToString(),
            IsNegotiable = listing.IsNegotiable,
            IsFeatured = listing.IsFeatured,
            CreatedAt = listing.CreatedAt,
            UpdatedAt = listing.UpdatedAt,
            Seller = new SellerInfoDto
            {
                Id = listing.SellerId,
                Name = listing.Seller?.Profile?.FirstName ?? listing.Seller?.Email ?? "Unknown",
                Rating = 4.5m, // TODO: Calculate real rating
                TotalSales = 10, // TODO: Get real sales count
                MemberSince = listing.Seller?.CreatedAt ?? DateTime.UtcNow,
                IsVerified = true // TODO: Check real verification status
            },
            AccountData = new AccountDataDto
            {
                Type = listing.Category == AccountCategory.Fortnite ? "fortnite" : "epic_games",
                Credentials = new AccountCredentialsDto
                {
                    Username = listing.EpicData?.AccountId,
                    Email = listing.EpicData?.Email,
                    // Note: Don't expose passwords in DTO
                    TwoFactorEnabled = false // TODO: Get real 2FA status
                },
                Fortnite = listing.FortniteData != null ? new FortniteAccountDataDto
                {
                    Value = new MoneyDto(listing.FortniteData.FortniteValue, "USD"),
                    TotalItems = listing.FortniteData.TotalItems,
                    ItemCounts = listing.FortniteData.TypeCounts ?? new Dictionary<string, int>(),
                    Items = listing.FortniteData.Items?.Select(item => new FortniteItemDto
                    {
                        ItemId = item.ItemId,
                        Name = item.Name,
                        Rarity = item.Rarity,
                        Type = item.Type,
                        IconUrl = item.IconUrl,
                        Description = item.Description,
                        Value = item.Value
                    }).ToList() ?? new List<FortniteItemDto>(),
                    Stats = new FortniteAccountStats
                    {
                        Level = 0, // TODO: Store in database
                        Wins = 0, // TODO: Store in database
                        Kills = 0, // TODO: Store in database
                        MatchesPlayed = 0, // TODO: Store in database
                        KdRatio = 0, // TODO: Store in database
                        WinRate = 0 // TODO: Store in database
                    },
                    BattlePass = new FortniteBattlePassDto
                    {
                        Season = 0, // TODO: Store in database
                        Tier = 0, // TODO: Store in database
                        IsPurchased = false, // TODO: Store in database
                        CompletedSeasons = new List<int>()
                    },
                    Currencies = new FortniteCurrenciesDto
                    {
                        VBucks = 0, // TODO: Store in database
                        BattleStars = 0,
                        SeasonalXp = 0
                    }
                } : null,
                EpicGames = listing.EpicData != null ? new EpicAccountDataDto
                {
                    Value = new MoneyDto(listing.EpicData.TotalValue, "USD"),
                    TotalGames = listing.EpicData.TotalGames,
                    Games = listing.EpicData.Games?.Select(game => new EpicGameDto
                    {
                        Title = game,
                        Value = new MoneyDto(0, "USD") // TODO: Calculate individual game values
                    }).ToList() ?? new List<EpicGameDto>(),
                    Stats = new EpicAccountStats
                    {
                        TotalAchievements = 0, // TODO: Store in database
                        TotalPlaytimeHours = 0, // TODO: Store in database
                        AccountLevel = 1, // TODO: Store in database
                        FriendsCount = 0 // TODO: Store in database
                    }
                } : null
            },
            Media = new AccountMediaDto
            {
                Screenshots = listing.Screenshots?.Select(s => new MediaFileDto
                {
                    Url = s.Url,
                    Title = "Screenshot",
                    Description = s.Description
                }).ToList() ?? new List<MediaFileDto>(),
                Videos = new List<MediaFileDto>(),
                Thumbnail = listing.Screenshots?.FirstOrDefault()?.Url
            },
            Metadata = new AccountMetadataDto
            {
                Tags = listing.Tags?.Select(t => t.Name).ToList() ?? new List<string>(),
                ViewCount = 0, // TODO: Implement view tracking
                FavoriteCount = 0, // TODO: Implement favorites
                VerificationStatus = "verified", // TODO: Real verification
                QualityScore = 8.5m // TODO: Calculate quality score
            }
        };
    }

    public async Task<SearchResultDto<AccountListingDto>> GetCatalogWithPaginationAsync(SearchRequest request)
    {
        try
        {
            var (items, totalCount) = await _accountListingRepository.SearchWithPaginationAsync(
                null, // No query for catalog - get all
                request.Category,
                request.MinPrice,
                request.MaxPrice,
                AccountStatus.Active, // Only active listings in catalog
                request.IsFeatured,
                request.SortBy ?? "CreatedAt",
                request.SortOrder ?? "desc",
                request.Page,
                request.PageSize);

            return new SearchResultDto<AccountListingDto>(
                items.Select(MapToDto),
                new SearchMetadataDto
                {
                    Pagination = new PaginationInfoDto
                    {
                        TotalCount = totalCount,
                        Page = request.Page,
                        PageSize = request.PageSize
                    },
                    SearchInfo = new SearchInfoDto
                    {
                        SearchType = "catalog",
                        ResultsFound = totalCount > 0
                    },
                    FiltersApplied = new Dictionary<string, object?>
                    {
                        ["category"] = request.Category,
                        ["minPrice"] = request.MinPrice,
                        ["maxPrice"] = request.MaxPrice,
                        ["isFeatured"] = request.IsFeatured
                    },
                    SortInfo = new SortInfoDto
                    {
                        SortBy = request.SortBy ?? "CreatedAt",
                        SortOrder = request.SortOrder ?? "desc"
                    },
                    Performance = new SearchPerformanceDto
                    {
                        SearchTimeMs = 0,
                        TotalTimeMs = 0,
                        Cached = false
                    }
                }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting catalog with pagination. Page: {Page}", request.Page);
            return new SearchResultDto<AccountListingDto>(
                Enumerable.Empty<AccountListingDto>(),
                new SearchMetadataDto
                {
                    Pagination = new PaginationInfoDto
                    {
                        TotalCount = 0,
                        Page = request.Page,
                        PageSize = request.PageSize
                    },
                    SearchInfo = new SearchInfoDto
                    {
                        SearchType = "catalog",
                        ResultsFound = false
                    }
                }
            );
        }
    }

    public async Task<SearchResultDto<AccountListingDto>> GetFeaturedWithPaginationAsync(SearchRequest request)
    {
        try
        {
            var (items, totalCount) = await _accountListingRepository.SearchWithPaginationAsync(
                null, // No query for featured - get all featured
                request.Category,
                request.MinPrice,
                request.MaxPrice,
                AccountStatus.Active, // Only active listings
                true, // Only featured listings
                request.SortBy ?? "CreatedAt",
                request.SortOrder ?? "desc",
                request.Page,
                request.PageSize);

            return new SearchResultDto<AccountListingDto>(
                items.Select(MapToDto),
                new SearchMetadataDto
                {
                    Pagination = new PaginationInfoDto
                    {
                        TotalCount = totalCount,
                        Page = request.Page,
                        PageSize = request.PageSize
                    },
                    SearchInfo = new SearchInfoDto
                    {
                        SearchType = "featured",
                        ResultsFound = totalCount > 0
                    },
                    FiltersApplied = new Dictionary<string, object?>
                    {
                        ["category"] = request.Category,
                        ["minPrice"] = request.MinPrice,
                        ["maxPrice"] = request.MaxPrice,
                        ["isFeatured"] = true
                    },
                    SortInfo = new SortInfoDto
                    {
                        SortBy = request.SortBy ?? "CreatedAt",
                        SortOrder = request.SortOrder ?? "desc"
                    },
                    Performance = new SearchPerformanceDto
                    {
                        SearchTimeMs = 0,
                        TotalTimeMs = 0,
                        Cached = false
                    }
                }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting featured accounts with pagination. Page: {Page}", request.Page);
            return new SearchResultDto<AccountListingDto>(
                Enumerable.Empty<AccountListingDto>(),
                new SearchMetadataDto
                {
                    Pagination = new PaginationInfoDto
                    {
                        TotalCount = 0,
                        Page = request.Page,
                        PageSize = request.PageSize
                    },
                    SearchInfo = new SearchInfoDto
                    {
                        SearchType = "featured",
                        ResultsFound = false
                    }
                }
            );
        }
    }

    public async Task<PurchaseResponse> PurchaseAccountAsync(Guid accountId, Guid buyerId, PurchaseRequest request)
    {
        try
        {
            // Получение аккаунта
            var account = await _accountListingRepository.GetByIdAsync(accountId);
            if (account == null)
            {
                return new PurchaseResponse
                {
                    Success = false,
                    Error = "Account not found"
                };
            }

            // Проверка что аккаунт доступен для продажи
            if (account.Status != AccountStatus.Active)
            {
                return new PurchaseResponse
                {
                    Success = false,
                    Error = "Account is not available for purchase"
                };
            }

            // Проверка что покупатель не тот же что и продавец
            if (account.SellerId == buyerId)
            {
                return new PurchaseResponse
                {
                    Success = false,
                    Error = "You cannot purchase your own account"
                };
            }

            // Получение покупателя
            var buyer = await _userRepository.GetByIdAsync(buyerId);
            if (buyer == null)
            {
                return new PurchaseResponse
                {
                    Success = false,
                    Error = "Buyer not found"
                };
            }

            // Проверка баланса покупателя
            if (buyer.Balance < account.Price)
            {
                return new PurchaseResponse
                {
                    Success = false,
                    Error = $"Insufficient balance. Required: ${account.Price:F2}, Available: ${buyer.Balance:F2}"
                };
            }

            // Получение продавца
            var seller = await _userRepository.GetByIdAsync(account.SellerId);
            if (seller == null)
            {
                return new PurchaseResponse
                {
                    Success = false,
                    Error = "Seller not found"
                };
            }

            // Создание покупки
            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                AccountListingId = accountId,
                BuyerId = buyerId,
                SellerId = account.SellerId,
                Amount = account.Price,
                Price = account.Price,
                Status = PurchaseStatus.Completed,
                CreatedAt = DateTime.UtcNow,
                CompletedAt = DateTime.UtcNow
            };

            // Создание транзакции для покупателя (списание)
            var buyerTransaction = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = buyerId,
                Type = TransactionType.Purchase,
                Amount = -account.Price,
                Description = $"Purchase of account: {account.Title}",
                Status = TransactionStatus.Completed,
                RelatedEntityId = accountId,
                CreatedAt = DateTime.UtcNow
            };

            // Создание транзакции для продавца (зачисление с учетом комиссии)
            var commission = account.Price * (seller.IsInfluencer ? seller.CommissionRate : 0.05m); // 5% базовая комиссия
            var sellerAmount = account.Price - commission;

            var sellerTransaction = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = account.SellerId,
                Type = TransactionType.Sale,
                Amount = sellerAmount,
                Description = $"Sale of account: {account.Title}",
                Status = TransactionStatus.Completed,
                RelatedEntityId = accountId,
                CreatedAt = DateTime.UtcNow
            };

            // Обновление балансов
            buyer.Balance -= account.Price;
            seller.Balance += sellerAmount;

            // Изменение статуса аккаунта на проданный
            account.Status = AccountStatus.Sold;
            account.UpdatedAt = DateTime.UtcNow;

            // Получение данных аккаунта для передачи покупателю
            var epicData = account.EpicData;
            AccountCredentials? credentials = null;
            
            if (epicData != null)
            {
                credentials = new AccountCredentials
                {
                    Username = epicData.AccountId,
                    Email = epicData.Email,
                    Password = epicData.Password,
                    EmailPassword = epicData.EmailPassword
                };
            }

            // Сохранение всех изменений
            await _accountListingRepository.UpdateAsync(account);
            await _userRepository.UpdateAsync(buyer);
            await _userRepository.UpdateAsync(seller);
            
            // Добавляем Purchase и Transaction через репозитории
            await _purchaseRepository.AddAsync(purchase);
            await _transactionRepository.AddAsync(buyerTransaction);
            await _transactionRepository.AddAsync(sellerTransaction);
            
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Account {AccountId} purchased by user {BuyerId} for ${Price}", 
                accountId, buyerId, account.Price);

            return new PurchaseResponse
            {
                Success = true,
                PurchaseId = purchase.Id,
                TransactionId = buyerTransaction.Id,
                Message = "Purchase completed successfully",
                AccountDetails = credentials
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error purchasing account {AccountId} by user {BuyerId}", accountId, buyerId);
            return new PurchaseResponse
            {
                Success = false,
                Error = "An error occurred while processing the purchase"
            };
        }
    }
}