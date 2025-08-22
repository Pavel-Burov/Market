using System.Security.Claims;
using EpicGamesMarketplace.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EpicGamesMarketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : BaseController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Get seller dashboard data
    /// </summary>
    /// <returns>Seller dashboard information</returns>
    [HttpGet("seller")]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<IActionResult> GetSellerDashboard()
    {
        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        try
        {
            var dashboard = await _dashboardService.GetSellerDashboardAsync(CurrentUserId.Value);
            // Return format matching documentation
            return Ok(new
            {
                success = true,
                data = dashboard
            });
        }
        catch (ArgumentException ex)
        {
            return ErrorResponse(ex.Message);
        }
    }

    /// <summary>
    /// Get buyer dashboard data
    /// </summary>
    /// <returns>Buyer dashboard information</returns>
    [HttpGet("buyer")]
    [Authorize(Roles = "Buyer,Admin")]
    public async Task<IActionResult> GetBuyerDashboard()
    {
        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        try
        {
            var dashboard = await _dashboardService.GetBuyerDashboardAsync(CurrentUserId.Value);
            // Return format matching documentation
            return Ok(new
            {
                success = true,
                data = dashboard
            });
        }
        catch (ArgumentException ex)
        {
            return ErrorResponse(ex.Message);
        }
    }

    /// <summary>
    /// Get admin dashboard data (Admin only)
    /// </summary>
    /// <returns>Admin dashboard information</returns>
    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAdminDashboard()
    {
        try
        {
            var dashboard = await _dashboardService.GetAdminDashboardAsync();
            // Return format matching documentation
            return Ok(new
            {
                success = true,
                data = dashboard
            });
        }
        catch (Exception ex)
        {
            return ErrorResponse("Failed to load admin dashboard", 500);
        }
    }

    /// <summary>
    /// Get dashboard data based on user role
    /// </summary>
    /// <returns>Role-appropriate dashboard information</returns>
    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        if (!CurrentUserId.HasValue || string.IsNullOrEmpty(CurrentUserRole))
            return ErrorResponse("User not authenticated", 401);

        try
        {
            return CurrentUserRole.ToLower() switch
            {
                "seller" => await GetSellerDashboard(),
                "buyer" => await GetBuyerDashboard(),
                "admin" => await GetAdminDashboard(),
                _ => ErrorResponse("Invalid user role")
            };
        }
        catch (Exception ex)
        {
            return ErrorResponse("Failed to load dashboard", 500);
        }
    }
}