using EpicGamesMarketplace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;

namespace EpicGamesMarketplace.Infrastructure.Identity;

public static class AuthorizationPolicies
{
    public const string RequireBuyerRole = "RequireBuyerRole";
    public const string RequireSellerRole = "RequireSellerRole";
    public const string RequireAdminRole = "RequireAdminRole";
    public const string RequireInfluencerRole = "RequireInfluencerRole";
    public const string RequireSellerOrAdmin = "RequireSellerOrAdmin";
    public const string RequireApiKey = "RequireApiKey";

    public static void ConfigurePolicies(AuthorizationOptions options)
    {
        // Buyer role policy
        options.AddPolicy(RequireBuyerRole, policy =>
            policy.RequireRole(UserRole.Buyer.ToString()));

        // Seller role policy
        options.AddPolicy(RequireSellerRole, policy =>
            policy.RequireRole(UserRole.Seller.ToString()));

        // Admin role policy
        options.AddPolicy(RequireAdminRole, policy =>
            policy.RequireRole(UserRole.Admin.ToString()));

        // Influencer policy (can be any role but must have IsInfluencer = true)
        options.AddPolicy(RequireInfluencerRole, policy =>
            policy.RequireClaim("IsInfluencer", "True"));

        // Seller or Admin policy
        options.AddPolicy(RequireSellerOrAdmin, policy =>
            policy.RequireRole(UserRole.Seller.ToString(), UserRole.Admin.ToString()));

        // API Key authentication policy
        options.AddPolicy(RequireApiKey, policy =>
            policy.RequireClaim("AuthenticationType", "ApiKey"));
    }
}