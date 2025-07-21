using EpicGamesMarketplace.Application.Common.Interfaces;

namespace EpicGamesMarketplace.API.Middleware;

/// <summary>
/// Middleware for tracking referrals from domains
/// This is a placeholder implementation that will be completed in task 8.2
/// </summary>
public class ReferralTrackingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ReferralTrackingMiddleware> _logger;

    public ReferralTrackingMiddleware(RequestDelegate next, ILogger<ReferralTrackingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // TODO: Implement referral tracking logic in task 8.2
        // This will include:
        // - Check if request comes from a tracked domain
        // - Store referral info in session for later use during purchase
        // - Handle priority logic (promo code over domain tracking)
        
        _logger.LogDebug("ReferralTrackingMiddleware: Processing request from {RemoteIpAddress}", 
            context.Connection.RemoteIpAddress);

        await _next(context);
    }
}