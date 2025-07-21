using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

public class CreateAccountListingRequest
{
    [JsonPropertyName("seller_id")]
    public Guid SellerId { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("account_id")]
    public string AccountId { get; set; } = string.Empty;
    
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;
    
    [JsonPropertyName("email_password")]
    public string? EmailPassword { get; set; }
    
    [JsonPropertyName("price")]
    public decimal Price { get; set; }
    
    [JsonPropertyName("category_id")]
    public int CategoryId { get; set; }
    
    // Fortnite data
    [JsonPropertyName("fortnite_value")]
    public decimal FortniteValue { get; set; }
    
    [JsonPropertyName("outfit_count")]
    public int OutfitCount { get; set; }
    
    [JsonPropertyName("outfits")]
    public List<FortniteItemDto> Outfits { get; set; } = new List<FortniteItemDto>();
    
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
    public Dictionary<string, int> TypeCounts { get; set; } = new Dictionary<string, int>();
    
    // Epic Games data
    [JsonPropertyName("epic_games_value")]
    public decimal EpicGamesValue { get; set; }
    
    [JsonPropertyName("total_games")]
    public int TotalGames { get; set; }
    
    [JsonPropertyName("games")]
    public List<string> Games { get; set; } = new List<string>();
    
    [JsonPropertyName("epic_games_titles")]
    public List<string> EpicGamesTitles { get; set; } = new List<string>();
    
    [JsonPropertyName("total_cost_rub")]
    public decimal TotalCostRub { get; set; }
    
    [JsonPropertyName("total_cost_usd")]
    public decimal TotalCostUsd { get; set; }
    
    [JsonPropertyName("formatted_total_rub")]
    public string FormattedTotalRub { get; set; } = string.Empty;
    
    [JsonPropertyName("formatted_total_usd")]
    public string FormattedTotalUsd { get; set; } = string.Empty;
    
    // Media and metadata
    [JsonPropertyName("screenshots")]
    public List<string> Screenshots { get; set; } = new List<string>();
    
    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = new List<string>();
    
    [JsonPropertyName("is_negotiable")]
    public bool IsNegotiable { get; set; } = false;
    
    [JsonPropertyName("is_featured")]
    public bool IsFeatured { get; set; } = false;
    
    // Optional promo code for referral tracking
    [JsonPropertyName("promo_code")]
    public string? PromoCode { get; set; }
}