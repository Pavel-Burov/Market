using Microsoft.AspNetCore.Mvc;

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
    protected IActionResult ErrorResponse(string error, int statusCode = 400)
    {
        return StatusCode(statusCode, new { success = false, error });
    }

    /// <summary>
    /// Returns a standardized success response
    /// </summary>
    protected IActionResult SuccessResponse(object? data = null, string? message = null)
    {
        var response = new { success = true };
        
        if (data != null && message != null)
        {
            return Ok(new { success = true, message, data });
        }
        
        if (data != null)
        {
            return Ok(new { success = true, data });
        }
        
        if (message != null)
        {
            return Ok(new { success = true, message });
        }
        
        return Ok(response);
    }
}