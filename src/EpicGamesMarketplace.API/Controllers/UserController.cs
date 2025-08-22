using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EpicGamesMarketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : BaseController
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Get current user profile
    /// </summary>
    /// <returns>User profile information</returns>
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        try
        {
            var profile = await _userService.GetUserProfileAsync(CurrentUserId.Value);
            if (profile == null)
            {
                return ErrorResponse("User profile not found", 404);
            }

            // Return direct profile object as per documentation
            return Ok(profile);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving user profile", 500);
        }
    }

    /// <summary>
    /// Update current user profile
    /// </summary>
    /// <param name="request">Profile update request</param>
    /// <returns>Updated profile information</returns>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        try
        {
            var updatedProfile = await _userService.UpdateUserProfileAsync(CurrentUserId.Value, request);
            // Return format matching documentation
            return Ok(new
            {
                success = true,
                message = "Profile updated successfully",
                data = updatedProfile
            });
        }
        catch (ArgumentException ex)
        {
            return ErrorResponse(ex.Message);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while updating profile", 500);
        }
    }

    /// <summary>
    /// Get current user information
    /// </summary>
    /// <returns>User information</returns>
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        try
        {
            var user = await _userService.GetUserByIdAsync(CurrentUserId.Value);
            if (user == null)
            {
                return ErrorResponse("User not found", 404);
            }

            // Return format matching documentation
            return Ok(new
            {
                success = true,
                data = user
            });
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving user information", 500);
        }
    }

    /// <summary>
    /// Change user password
    /// </summary>
    /// <param name="request">Password change request</param>
    /// <returns>Success response</returns>
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        try
        {
            var success = await _userService.ChangePasswordAsync(CurrentUserId.Value, request);
            if (!success)
            {
                return ErrorResponse("Failed to change password. Please check your current password.");
            }

            return Ok(new
            {
                success = true,
                message = "Password changed successfully"
            });
        }
        catch (ArgumentException ex)
        {
            return ErrorResponse(ex.Message);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while changing password", 500);
        }
    }

    /// <summary>
    /// Get user balance (convenience endpoint)
    /// </summary>
    /// <returns>User balance</returns>
    [HttpGet("balance")]
    public async Task<IActionResult> GetUserBalance()
    {
        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        try
        {
            var balance = await _userService.GetUserBalanceAsync(CurrentUserId.Value);
            // Return format matching documentation
            return Ok(new
            {
                success = true,
                data = new
                {
                    balance = balance,
                    currency = "USD",
                    lastUpdated = DateTime.UtcNow
                }
            });
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving balance", 500);
        }
    }

    /// <summary>
    /// Update user role (Admin only)
    /// </summary>
    /// <param name="userId">User ID to update</param>
    /// <param name="request">Role update request</param>
    /// <returns>Success response</returns>
    [HttpPatch("{userId:guid}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateUserRole(Guid userId, [FromBody] UpdateUserRoleRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var success = await _userService.UpdateUserRoleAsync(userId, request.Role);
            if (!success)
            {
                return ErrorResponse("Failed to update user role");
            }

            return SuccessResponse<object>(null, "User role updated successfully");
        }
        catch (ArgumentException ex)
        {
            return ErrorResponse(ex.Message);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while updating user role", 500);
        }
    }

    /// <summary>
    /// Get user by ID (Admin only)
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>User information</returns>
    [HttpGet("{userId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUserById(Guid userId)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return ErrorResponse("User not found", 404);
            }

            return SuccessResponse(user);
        }
        catch (Exception ex)
        {
            return ErrorResponse("An error occurred while retrieving user", 500);
        }
    }
}