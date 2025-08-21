using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

public class MarketplaceFullDataRequest
{
    [JsonPropertyName("api_key")]
    public string ApiKey { get; set; } = string.Empty;
    
    [JsonPropertyName("seller_id")]
    public string SellerId { get; set; } = string.Empty;
    
    [JsonPropertyName("account_credentials")]
    public AccountCredentialsDto AccountCredentials { get; set; } = new();
    
    [JsonPropertyName("listing_details")]
    public ListingDetailsDto ListingDetails { get; set; } = new();
    
    [JsonPropertyName("fortnite_data")]
    public FortniteDataDto? FortniteData { get; set; }
    
    [JsonPropertyName("epic_games_data")]
    public EpicGamesDataDto EpicGamesData { get; set; } = new();
    
    [JsonPropertyName("database_data")]
    public DatabaseDataDto? DatabaseData { get; set; }
    
    [JsonPropertyName("user_data")]
    public UserDataDto? UserData { get; set; }
    
    [JsonPropertyName("metadata")]
    public MetadataDto Metadata { get; set; } = new();
    
    [JsonPropertyName("analytics")]
    public AnalyticsDto Analytics { get; set; } = new();
}

public class AccountCredentialsDto
{
    [JsonPropertyName("account_id")]
    public string AccountId { get; set; } = string.Empty;
    
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
    
    [JsonPropertyName("email_password")]
    public string? EmailPassword { get; set; }
    
    [JsonPropertyName("old_email")]
    public string? OldEmail { get; set; }
    
    [JsonPropertyName("token")]
    public string? Token { get; set; }
    
    [JsonPropertyName("cookies")]
    public string? Cookies { get; set; }
}

public class ListingDetailsDto
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("price")]
    public decimal Price { get; set; }
    
    [JsonPropertyName("category_id")]
    public int CategoryId { get; set; }
    
    [JsonPropertyName("is_negotiable")]
    public bool IsNegotiable { get; set; }
    
    [JsonPropertyName("is_featured")]
    public bool IsFeatured { get; set; }
    
    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = new();
    
    [JsonPropertyName("screenshots")]
    public List<string> Screenshots { get; set; } = new();
}

public class FortniteDataDto
{
    [JsonPropertyName("total_value")]
    public decimal TotalValue { get; set; }
    
    [JsonPropertyName("outfit_count")]
    public int OutfitCount { get; set; }
    
    [JsonPropertyName("outfits")]
    public List<FortniteItemDto> Outfits { get; set; } = new();
    
    [JsonPropertyName("backpack_count")]
    public int BackpackCount { get; set; }
    
    [JsonPropertyName("pickaxe_count")]
    public int PickaxeCount { get; set; }
    
    [JsonPropertyName("glider_count")]
    public int GliderCount { get; set; }
    
    [JsonPropertyName("wrap_count")]
    public int WrapCount { get; set; }
    
    [JsonPropertyName("emote_count")]
    public int EmoteCount { get; set; }
    
    [JsonPropertyName("total_items")]
    public int TotalItems { get; set; }
    
    [JsonPropertyName("type_counts")]
    public Dictionary<string, int> TypeCounts { get; set; } = new();
    
    [JsonPropertyName("rare_items")]
    public List<RareItemDto> RareItems { get; set; } = new();
}

public class RareItemDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("rarity")]
    public string Rarity { get; set; } = string.Empty;
    
    [JsonPropertyName("estimated_value")]
    public decimal EstimatedValue { get; set; }
}

public class EpicGamesDataDto
{
    [JsonPropertyName("total_value")]
    public decimal TotalValue { get; set; }
    
    [JsonPropertyName("total_games")]
    public int TotalGames { get; set; }
    
    [JsonPropertyName("games")]
    public List<GameInfoDto> Games { get; set; } = new();
    
    [JsonPropertyName("total_cost_rub")]
    public decimal TotalCostRub { get; set; }
    
    [JsonPropertyName("total_cost_usd")]
    public decimal TotalCostUsd { get; set; }
    
    [JsonPropertyName("formatted_total_rub")]
    public string FormattedTotalRub { get; set; } = string.Empty;
    
    [JsonPropertyName("formatted_total_usd")]
    public string FormattedTotalUsd { get; set; } = string.Empty;
}

public class GameInfoDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("estimated_value")]
    public decimal EstimatedValue { get; set; }
    
    [JsonPropertyName("original_price_rub")]
    public decimal OriginalPriceRub { get; set; }
    
    [JsonPropertyName("original_price_usd")]
    public decimal OriginalPriceUsd { get; set; }
}

public class DatabaseDataDto
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }
    
    [JsonPropertyName("account_id")]
    public string AccountId { get; set; } = string.Empty;
    
    [JsonPropertyName("promo_code")]
    public string? PromoCode { get; set; }
    
    [JsonPropertyName("account_domain")]
    public string? AccountDomain { get; set; }
    
    [JsonPropertyName("market_status")]
    public string MarketStatus { get; set; } = string.Empty;
    
    [JsonPropertyName("item_id")]
    public string? ItemId { get; set; }
    
    [JsonPropertyName("market_item_id")]
    public string? MarketItemId { get; set; }
    
    [JsonPropertyName("market_url")]
    public string? MarketUrl { get; set; }
    
    [JsonPropertyName("market_error")]
    public string? MarketError { get; set; }
    
    [JsonPropertyName("processing_started")]
    public DateTime? ProcessingStarted { get; set; }
    
    [JsonPropertyName("processed_at")]
    public DateTime? ProcessedAt { get; set; }
    
    [JsonPropertyName("verified")]
    public bool Verified { get; set; }
    
    [JsonPropertyName("verified_at")]
    public DateTime? VerifiedAt { get; set; }
    
    [JsonPropertyName("account_value")]
    public decimal AccountValue { get; set; }
    
    [JsonPropertyName("total_value")]
    public decimal TotalValue { get; set; }
    
    [JsonPropertyName("categories")]
    public Dictionary<string, bool> Categories { get; set; } = new();
    
    [JsonPropertyName("category_values")]
    public Dictionary<string, decimal> CategoryValues { get; set; } = new();
    
    [JsonPropertyName("sold_at")]
    public DateTime? SoldAt { get; set; }
    
    [JsonPropertyName("hold_until")]
    public DateTime? HoldUntil { get; set; }
    
    [JsonPropertyName("user_id")]
    public int? UserId { get; set; }
}

public class UserDataDto
{
    [JsonPropertyName("user_id")]
    public int UserId { get; set; }
    
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
    
    [JsonPropertyName("user_role")]
    public string UserRole { get; set; } = string.Empty;
    
    [JsonPropertyName("balance")]
    public decimal Balance { get; set; }
    
    [JsonPropertyName("sales")]
    public decimal Sales { get; set; }
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
    
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("last_activity")]
    public DateTime LastActivity { get; set; }
}

public class MetadataDto
{
    [JsonPropertyName("processing_time")]
    public string ProcessingTime { get; set; } = string.Empty;
    
    [JsonPropertyName("checker_version")]
    public string CheckerVersion { get; set; } = string.Empty;
    
    [JsonPropertyName("api_version")]
    public string ApiVersion { get; set; } = string.Empty;
    
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }
    
    [JsonPropertyName("success_rate")]
    public int SuccessRate { get; set; }
    
    [JsonPropertyName("data_completeness")]
    public Dictionary<string, bool> DataCompleteness { get; set; } = new();
}

public class AnalyticsDto
{
    [JsonPropertyName("estimated_demand")]
    public string EstimatedDemand { get; set; } = string.Empty;
    
    [JsonPropertyName("price_competitiveness")]
    public string PriceCompetitiveness { get; set; } = string.Empty;
    
    [JsonPropertyName("recommended_category")]
    public int RecommendedCategory { get; set; }
    
    [JsonPropertyName("similar_listings_count")]
    public int SimilarListingsCount { get; set; }
    
    [JsonPropertyName("average_market_price")]
    public decimal AverageMarketPrice { get; set; }
    
    [JsonPropertyName("price_range")]
    public PriceRangeDto PriceRange { get; set; } = new();
}

public class PriceRangeDto
{
    [JsonPropertyName("min")]
    public decimal Min { get; set; }
    
    [JsonPropertyName("max")]
    public decimal Max { get; set; }
}
