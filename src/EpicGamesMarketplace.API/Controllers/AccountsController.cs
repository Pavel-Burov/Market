using EpicGamesMarketplace.API.Filters;
using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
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
    /// Get account catalog with optional category filtering
    /// </summary>
    /// <param name="category">Optional category filter (Fortnite, EpicGames)</param>
    /// <returns>List of account listings</returns>
    [HttpGet("catalog")]
    public async Task<IActionResult> GetCatalog([FromQuery] string? category = null)
    {
        try
        {
            AccountCategory? categoryEnum = null;
            if (!string.IsNullOrEmpty(category) && Enum.TryParse<AccountCategory>(category, true, out var parsedCategory))
            {
                categoryEnum = parsedCategory;
            }

            var accounts = await _accountService.GetCatalogAsync(categoryEnum);
            return SuccessResponse(accounts);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving the catalog", 500);
        }
    }

    /// <summary>
    /// Get account details by ID
    /// </summary>
    /// <param name="id">Account listing ID</param>
    /// <returns>Account listing details</returns>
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

            return SuccessResponse(account);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving the account", 500);
        }
    }

    /// <summary>
    /// Search accounts with query and optional filters
    /// </summary>
    /// <param name="query">Search query</param>
    /// <param name="category">Optional category filter</param>
    /// <param name="minPrice">Optional minimum price filter</param>
    /// <param name="maxPrice">Optional maximum price filter</param>
    /// <returns>Search results</returns>
    [HttpGet("search")]
    public async Task<IActionResult> SearchAccounts(
        [FromQuery] string query,
        [FromQuery] string? category = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return ErrorResponse("Search query is required");
            }

            IEnumerable<AccountListingDto> results;

            if (!string.IsNullOrEmpty(category) && Enum.TryParse<AccountCategory>(category, true, out var categoryEnum))
            {
                results = await _accountService.SearchByCategoryAsync(query, categoryEnum);
            }
            else if (minPrice.HasValue || maxPrice.HasValue)
            {
                results = await _accountService.SearchByPriceRangeAsync(query, minPrice, maxPrice);
            }
            else
            {
                results = await _accountService.SearchAsync(query);
            }

            return SuccessResponse(results);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while searching accounts", 500);
        }
    }

    /// <summary>
    /// Get featured accounts
    /// </summary>
    /// <returns>List of featured account listings</returns>
    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedAccounts()
    {
        try
        {
            var accounts = await _accountService.GetFeaturedAsync();
            return SuccessResponse(accounts);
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
            return SuccessResponse(accounts);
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

            if (CurrentUserRole != "Admin" && account.SellerId != CurrentUserId.Value)
            {
                return ErrorResponse("You don't have permission to update this listing", 403);
            }

            var success = await _accountService.UpdateStatusAsync(id, request.Status);
            if (!success)
            {
                return ErrorResponse("Failed to update account status");
            }

            return SuccessResponse(message: "Account status updated successfully");
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while updating account status", 500);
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