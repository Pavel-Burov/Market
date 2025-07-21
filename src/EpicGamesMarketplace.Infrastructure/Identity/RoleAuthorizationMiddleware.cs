using System.Security.Claims;
using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace EpicGamesMarketplace.Infrastructure.Identity;

public class RoleAuthorizationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RoleAuthorizationMiddleware> _logger;

    public RoleAuthorizationMiddleware(RequestDelegate next, ILogger<RoleAuthorizationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IRoleManagementService roleManagementService)
    {
        // Skip authorization for non-authenticated requests
        if (!context.User.Identity?.IsAuthenticated == true)
        {
            await _next(context);
            return;
        }

        // Get user ID from claims
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            await _next(context);
            return;
        }

        // Add role information to context for easier access
        var roleClaim = context.User.FindFirst(ClaimTypes.Role);
        UserRole userRole = UserRole.Buyer; // Default value
        if (roleClaim != null && Enum.TryParse<UserRole>(roleClaim.Value, out userRole))
        {
            context.Items["UserRole"] = userRole;
            context.Items["UserId"] = userId;
        }

        // Check if user is an influencer
        var isInfluencerClaim = context.User.FindFirst("IsInfluencer");
        if (isInfluencerClaim != null && bool.TryParse(isInfluencerClaim.Value, out var isInfluencer))
        {
            context.Items["IsInfluencer"] = isInfluencer;
        }

        // Log access for audit purposes
        _logger.LogInformation("User {UserId} with role {Role} accessing {Path}", 
            userId, userRole, context.Request.Path);

        await _next(context);
    }
}

// Extension method for easier registration
public static class RoleAuthorizationMiddlewareExtensions
{
    public static IApplicationBuilder UseRoleAuthorization(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RoleAuthorizationMiddleware>();
    }
}