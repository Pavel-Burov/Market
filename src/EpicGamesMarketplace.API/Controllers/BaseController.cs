using EpicGamesMarketplace.Application.Common.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace EpicGamesMarketplace.API.Controllers;

/// <summary>
/// Base controller with common functionality for all API controllers
/// </summary>
[ApiController]
public abstract class BaseController : ControllerBase
{
    /// <summary>
    /// Gets the current user ID from the JWT token claims
    /// </summary>
    protected Guid? CurrentUserId
    {
        get
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
        }
    }

    /// <summary>
    /// Gets the current user email from the JWT token claims
    /// </summary>
    protected string? CurrentUserEmail => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

    /// <summary>
    /// Gets the current user role from the JWT token claims
    /// </summary>
    protected string? CurrentUserRole => User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

    /// <summary>
    /// Checks if the current user is an influencer
    /// </summary>
    protected bool IsInfluencer => bool.TryParse(User.FindFirst("IsInfluencer")?.Value, out var isInfluencer) && isInfluencer;

    /// <summary>
    /// Returns a standardized error response
    /// </summary>
    protected IActionResult ErrorResponse(string error, int statusCode = 400, string? code = null)
    {
        var errorResponse = new ApiErrorResponse
        {
            Error = new ApiError
            {
                Code = code ?? GetErrorCodeFromStatus(statusCode),
                Message = error,
                TraceId = HttpContext.TraceIdentifier
            }
        };
        
        return StatusCode(statusCode, errorResponse);
    }

    /// <summary>
    /// Returns a standardized success response
    /// </summary>
    protected IActionResult SuccessResponse<T>(T? data = default, string? message = null)
    {
        var response = new ApiResponse<T>
        {
            Success = true,
            Data = data,
            Message = message
        };
        
        return Ok(response);
    }

    /// <summary>
    /// Creates a validation error response from model state
    /// </summary>
    protected ApiErrorResponse CreateValidationErrorResponse(ModelStateDictionary modelState)
    {
        var errors = modelState
            .Where(x => x.Value.Errors.Count > 0)
            .Select(x => new ApiErrorDetail
            {
                Field = x.Key,
                Message = string.Join("; ", x.Value.Errors.Select(e => e.ErrorMessage)),
                Code = "FIELD_VALIDATION_ERROR"
            }).ToList();

        return new ApiErrorResponse
        {
            Error = new ApiError
            {
                Code = "VALIDATION_ERROR",
                Message = "The request contains validation errors",
                Details = errors,
                TraceId = HttpContext.TraceIdentifier
            }
        };
    }

    /// <summary>
    /// Creates a paginated response
    /// </summary>
    protected SearchResultDto<T> CreatePaginatedResponse<T>(
        IEnumerable<T> items, 
        int totalCount, 
        int page, 
        int pageSize,
        string? query = null,
        Dictionary<string, object>? filtersApplied = null,
        string sortBy = "CreatedAt",
        string sortOrder = "desc",
        int searchTimeMs = 0)
    {
        var metadata = new SearchMetadataDto
        {
            Pagination = new PaginationInfoDto
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            },
            SearchInfo = new SearchInfoDto
            {
                Query = query,
                SearchType = string.IsNullOrEmpty(query) ? "catalog" : "search",
                ResultsFound = totalCount > 0
            },
            FiltersApplied = filtersApplied ?? new Dictionary<string, object>(),
            SortInfo = new SortInfoDto
            {
                SortBy = sortBy,
                SortOrder = sortOrder
            },
            Performance = new SearchPerformanceDto
            {
                SearchTimeMs = searchTimeMs,
                TotalTimeMs = searchTimeMs
            }
        };

        return new SearchResultDto<T>(items, metadata);
    }

    /// <summary>
    /// Gets appropriate error code from HTTP status
    /// </summary>
    private string GetErrorCodeFromStatus(int statusCode)
    {
        return statusCode switch
        {
            400 => "BAD_REQUEST",
            401 => "UNAUTHORIZED",
            403 => "FORBIDDEN",
            404 => "NOT_FOUND",
            409 => "CONFLICT",
            422 => "VALIDATION_ERROR",
            429 => "RATE_LIMITED",
            500 => "INTERNAL_ERROR",
            _ => "ERROR"
        };
    }
}