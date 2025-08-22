using EpicGamesMarketplace.API.Filters;
using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Application.Common.Extensions;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EpicGamesMarketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : BaseController
{
    private readonly IAccountService _accountService;
    private readonly IApiKeyService _apiKeyService;

    public AccountsController(IAccountService accountService, IApiKeyService apiKeyService)
    {
        _accountService = accountService;
        _apiKeyService = apiKeyService;
    }

    /// <summary>
    /// Get account catalog with optional category filtering.
    /// 
    /// Возвращает каталог всех доступных аккаунтов. Это публичный эндпоинт, не требующий авторизации.
    /// Отличается от поиска тем, что возвращает все активные листинги без текстового поиска.
    /// </summary>
    /// <param name="category">
    /// Необязательный фильтр по категории аккаунтов:
    /// - "Fortnite": Только аккаунты Fortnite с косметикой и статистикой
    /// - "EpicGames": Только аккаунты Epic Games Store с коллекцией игр
    /// - Если не указано: возвращает все категории аккаунтов
    /// </param>
    /// <returns>Список всех доступных листингов аккаунтов, отсортированных по актуальности</returns>
    [HttpGet("catalog")]
    public async Task<IActionResult> GetCatalog(
        [FromQuery] string? category = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = null)
    {
        try
        {
            AccountCategory? categoryEnum = null;
            if (!string.IsNullOrEmpty(category) && Enum.TryParse<AccountCategory>(category, true, out var parsedCategory))
            {
                categoryEnum = parsedCategory;
            }

            var request = new SearchRequest
            {
                Category = categoryEnum,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SortBy = sortBy ?? "CreatedAt",
                SortOrder = sortOrder ?? "desc",
                Page = page,
                PageSize = Math.Min(pageSize, 100) // Ограничиваем максимальный размер страницы
            };

            var result = await _accountService.GetCatalogWithPaginationAsync(request);
            
            // Преобразуем в плоскую структуру без паролей
            if (result.Success && result.Data?.Items != null)
            {
                var response = result.Data.Items.ToFlatPaginatedDto(
                    result.Data.Metadata.Pagination.TotalCount, 
                    result.Data.Metadata.Pagination.Page, 
                    result.Data.Metadata.Pagination.PageSize);
                return Ok(response);
            }
            
            return ErrorResponse("Failed to retrieve catalog");
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving the catalog", 500);
        }
    }

    /// <summary>
    /// Get detailed account information by ID.
    /// 
    /// Возвращает полную информацию об аккаунте по его уникальному идентификатору.
    /// Это публичный эндпоинт, не требующий авторизации.
    /// </summary>
    /// <param name="id">
    /// Уникальный идентификатор листинга аккаунта в формате GUID.
    /// Пример: 550e8400-e29b-41d4-a716-446655440000
    /// </param>
    /// <returns>
    /// Подробная информация об аккаунте, включая:
    /// - Основные данные (название, описание, цена, категория)
    /// - Информация о продавце
    /// - Детальные игровые данные (для Fortnite: косметика, статистика)
    /// - Скриншоты и изображения
    /// - Теги и метки
    /// </returns>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAccountById(Guid id)
    {
        try
        {
            var account = await _accountService.GetByIdAsync(id);
            if (account == null)
            {
                return ErrorResponse("Account not found", 404);
            }

            // Преобразуем в плоскую структуру без паролей
            var response = account.ToFlatDto();
            return Ok(response);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving the account", 500);
        }
    }

    /// <summary>
    /// Search accounts with query and optional filters.
    /// 
    /// Выполняет текстовый поиск по аккаунтам. Это публичный эндпоинт, не требующий авторизации.
    /// Отличается от каталога тем, что выполняет поиск по названию, описанию и тегам аккаунтов.
    /// </summary>
    /// <param name="query">
    /// Обязательная поисковая строка. Ищет совпадения в:
    /// - Названии листинга (title)
    /// - Описании аккаунта (description) 
    /// - Тегах аккаунта (tags)
    /// - Названиях косметических предметов (для Fortnite аккаунтов)
    /// Примеры: "Skull Trooper", "Battle Pass", "rare skins", "Rocket League"
    /// </param>
    /// <param name="category">
    /// Необязательный фильтр по категории для сужения результатов поиска:
    /// - "Fortnite": Поиск только среди Fortnite аккаунтов
    /// - "EpicGames": Поиск только среди аккаунтов Epic Games Store
    /// - Если не указано: поиск по всем категориям
    /// </param>
    /// <param name="minPrice">
    /// Необязательная минимальная цена в USD для фильтрации результатов.
    /// Показывает только аккаунты дороже указанной суммы.
    /// Примеры: 50.00, 100.00, 250.00
    /// </param>
    /// <param name="maxPrice">
    /// Необязательная максимальная цена в USD для фильтрации результатов.
    /// Показывает только аккаунты дешевле указанной суммы.
    /// Примеры: 200.00, 500.00, 1000.00
    /// </param>
    /// <returns>Список аккаунтов, соответствующих поисковому запросу и фильтрам</returns>
    [HttpGet("search")]
    public async Task<IActionResult> SearchAccounts(
        [FromQuery] string query,
        [FromQuery] string? category = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return ErrorResponse("Search query is required");
            }

            AccountCategory? categoryEnum = null;
            if (!string.IsNullOrEmpty(category) && Enum.TryParse<AccountCategory>(category, true, out var parsedCategory))
            {
                categoryEnum = parsedCategory;
            }

            var request = new SearchRequest
            {
                Query = query,
                Category = categoryEnum,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SortBy = sortBy ?? "CreatedAt",
                SortOrder = sortOrder ?? "desc",
                Page = page,
                PageSize = Math.Min(pageSize, 100)
            };

            var result = await _accountService.SearchWithPaginationAsync(request);
            
            // Преобразуем в плоскую структуру без паролей
            if (result.Success && result.Data?.Items != null)
            {
                var response = result.Data.Items.ToFlatPaginatedDto(
                    result.Data.Metadata.Pagination.TotalCount, 
                    result.Data.Metadata.Pagination.Page, 
                    result.Data.Metadata.Pagination.PageSize);
                return Ok(response);
            }
            
            return ErrorResponse("Search failed");
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while searching accounts", 500);
        }
    }

    /// <summary>
    /// Get featured/recommended accounts.
    /// 
    /// Возвращает список рекомендуемых аккаунтов, отмеченных как "featured".
    /// Это публичный эндпоинт, не требующий авторизации.
    /// </summary>
    /// <returns>
    /// Список избранных аккаунтов, которые:
    /// - Отмечены администратором как рекомендуемые (IsFeatured = true)
    /// - Имеют высокое качество или особую ценность
    /// - Подходят для демонстрации возможностей платформы
    /// - Отсортированы по популярности и актуальности
    /// </returns>
    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedAccounts(
        [FromQuery] string? category = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = null)
    {
        try
        {
            AccountCategory? categoryEnum = null;
            if (!string.IsNullOrEmpty(category) && Enum.TryParse<AccountCategory>(category, true, out var parsedCategory))
            {
                categoryEnum = parsedCategory;
            }

            var request = new SearchRequest
            {
                Category = categoryEnum,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                SortBy = sortBy ?? "CreatedAt",
                SortOrder = sortOrder ?? "desc",
                Page = page,
                PageSize = Math.Min(pageSize, 100)
            };

            var result = await _accountService.GetFeaturedWithPaginationAsync(request);
            
            // Преобразуем в плоскую структуру без паролей
            if (result.Success && result.Data?.Items != null)
            {
                var response = result.Data.Items.ToFlatPaginatedDto(
                    result.Data.Metadata.Pagination.TotalCount, 
                    result.Data.Metadata.Pagination.Page, 
                    result.Data.Metadata.Pagination.PageSize);
                return Ok(response);
            }
            
            return ErrorResponse("Failed to get featured accounts");
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving featured accounts", 500);
        }
    }

    /// <summary>
    /// Create new account listing (API key authentication required)
    /// </summary>
    /// <param name="request">Account listing details</param>
    /// <returns>Account creation response</returns>
    [HttpPost]
    [ServiceFilter(typeof(ApiKeyAuthenticationFilter))]
    public async Task<IActionResult> CreateAccount([FromBody] CreateAccountListingRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new CreateAccountListingResponse
                {
                    Success = false,
                    Error = string.Join("; ", errors),
                    Status = "validation_error"
                });
            }

            var result = await _accountService.CreateListingAsync(request);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new CreateAccountListingResponse
            {
                Success = false,
                Error = "An error occurred while creating the account listing",
                Status = "error"
            });
        }
    }

    /// <summary>
    /// Create account listing with full marketplace data (API key authentication required)
    /// </summary>
    /// <param name="request">Complete marketplace data including analytics, metadata, and processing info</param>
    /// <returns>Account creation response with processing details</returns>
    [HttpPost("full-data")]
    [ServiceFilter(typeof(ApiKeyAuthenticationFilter))]
    public async Task<IActionResult> CreateAccountWithFullData([FromBody] MarketplaceFullDataRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new MarketplaceFullDataResponse
                {
                    Success = false,
                    Error = string.Join("; ", errors),
                    Status = "validation_error"
                });
            }

            var result = await _accountService.CreateListingWithFullDataAsync(request);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new MarketplaceFullDataResponse
            {
                Success = false,
                Error = "An error occurred while creating the account listing with full data",
                Status = "error"
            });
        }
    }

    /// <summary>
    /// Add new account listing (API key authentication required) - Legacy endpoint
    /// </summary>
    /// <param name="request">Account listing details</param>
    /// <returns>Account creation response</returns>
    [HttpPost("add_account")]
    [ServiceFilter(typeof(ApiKeyAuthenticationFilter))]
    public async Task<IActionResult> AddAccount([FromBody] CreateAccountListingRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return BadRequest(new CreateAccountListingResponse
                {
                    Success = false,
                    Error = string.Join("; ", errors),
                    Status = "validation_error"
                });
            }

            var result = await _accountService.CreateListingAsync(request);
            
            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new CreateAccountListingResponse
            {
                Success = false,
                Error = "An error occurred while creating the account listing",
                Status = "error"
            });
        }
    }

    /// <summary>
    /// Get seller's account listings (requires authentication)
    /// </summary>
    /// <returns>List of seller's account listings</returns>
    [HttpGet("my-listings")]
    [Authorize]
    public async Task<IActionResult> GetMyListings()
    {
        try
        {
            if (!CurrentUserId.HasValue)
            {
                return ErrorResponse("User not authenticated", 401);
            }

            var accounts = await _accountService.GetBySellerAsync(CurrentUserId.Value);
            // Return format matching documentation
            return Ok(new
            {
                success = true,
                data = accounts
            });
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving your listings", 500);
        }
    }

    /// <summary>
    /// Update account listing status (seller or admin only)
    /// </summary>
    /// <param name="id">Account listing ID</param>
    /// <param name="status">New status</param>
    /// <returns>Success response</returns>
    [HttpPatch("{id:guid}/status")]
    [Authorize]
    public async Task<IActionResult> UpdateAccountStatus(Guid id, [FromBody] UpdateAccountStatusRequest request)
    {
        try
        {
            if (!CurrentUserId.HasValue)
            {
                return ErrorResponse("User not authenticated", 401);
            }

            // Check if user is admin or the seller of this listing
            var account = await _accountService.GetByIdAsync(id);
            if (account == null)
            {
                return ErrorResponse("Account not found", 404);
            }

            if (CurrentUserRole != "Admin" && account.Seller.Id != CurrentUserId.Value)
            {
                return ErrorResponse("You don't have permission to update this listing", 403);
            }

            var success = await _accountService.UpdateStatusAsync(id, request.Status);
            if (!success)
            {
                return ErrorResponse("Failed to update account status");
            }

            // Return format matching documentation
            return Ok(new
            {
                success = true,
                message = "Account status updated successfully",
                data = new
                {
                    id = id,
                    status = request.Status.ToString(),
                    updatedAt = DateTime.UtcNow
                }
            });
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while updating account status", 500);
        }
    }

    /// <summary>
    /// Purchase an account (requires authentication)
    /// </summary>
    /// <param name="id">Account listing ID</param>
    /// <param name="request">Purchase request details</param>
    /// <returns>Purchase response with account credentials</returns>
    [HttpPost("{id:guid}/purchase")]
    [Authorize]
    public async Task<IActionResult> PurchaseAccount(Guid id, [FromBody] PurchaseRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!CurrentUserId.HasValue)
            {
                return ErrorResponse("User not authenticated", 401);
            }

            var result = await _accountService.PurchaseAccountAsync(id, CurrentUserId.Value, request);
            
            if (!result.Success)
            {
                return ErrorResponse(result.Error ?? "Purchase failed", 400);
            }

            return Ok(new
            {
                success = true,
                purchaseId = result.PurchaseId,
                message = result.Message,
                accountDetails = result.AccountDetails,
                transactionId = result.TransactionId
            });
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while processing the purchase", 500);
        }
    }
}

/// <summary>
/// Request model for updating account status
/// </summary>
public class UpdateAccountStatusRequest
{
    public AccountStatus Status { get; set; }
}