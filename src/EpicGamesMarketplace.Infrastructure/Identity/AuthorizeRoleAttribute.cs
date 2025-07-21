using EpicGamesMarketplace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace EpicGamesMarketplace.Infrastructure.Identity;

/// <summary>
/// Authorization attribute for role-based access control
/// </summary>
public class AuthorizeRoleAttribute : AuthorizeAttribute
{
    public AuthorizeRoleAttribute(UserRole role)
    {
        Roles = role.ToString();
    }

    public AuthorizeRoleAttribute(params UserRole[] roles)
    {
        Roles = string.Join(",", roles.Select(r => r.ToString()));
    }
}

/// <summary>
/// Authorization attribute specifically for seller access
/// </summary>
public class AuthorizeSellerAttribute : AuthorizeAttribute
{
    public AuthorizeSellerAttribute()
    {
        Policy = AuthorizationPolicies.RequireSellerRole;
    }
}

/// <summary>
/// Authorization attribute specifically for admin access
/// </summary>
public class AuthorizeAdminAttribute : AuthorizeAttribute
{
    public AuthorizeAdminAttribute()
    {
        Policy = AuthorizationPolicies.RequireAdminRole;
    }
}

/// <summary>
/// Authorization attribute for seller or admin access
/// </summary>
public class AuthorizeSellerOrAdminAttribute : AuthorizeAttribute
{
    public AuthorizeSellerOrAdminAttribute()
    {
        Policy = AuthorizationPolicies.RequireSellerOrAdmin;
    }
}

/// <summary>
/// Authorization attribute for influencer access
/// </summary>
public class AuthorizeInfluencerAttribute : AuthorizeAttribute
{
    public AuthorizeInfluencerAttribute()
    {
        Policy = AuthorizationPolicies.RequireInfluencerRole;
    }
}

/// <summary>
/// Authorization attribute for API key access
/// </summary>
public class AuthorizeApiKeyAttribute : AuthorizeAttribute
{
    public AuthorizeApiKeyAttribute()
    {
        Policy = AuthorizationPolicies.RequireApiKey;
    }
}