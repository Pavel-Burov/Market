using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Плоская структура данных аккаунта для API ответов (без паролей)
/// </summary>
public class FlatAccountListingDto
{
    // Базовые данные листинга
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("seller_id")]
    public Guid SellerId { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("price")]
    public decimal Price { get; set; }
    
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";
    
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
    
    [JsonPropertyName("is_negotiable")]
    public bool IsNegotiable { get; set; }
    
    [JsonPropertyName("is_featured")]
    public bool IsFeatured { get; set; }
    
    // Данные аккаунта (без паролей)
    [JsonPropertyName("account_id")]
    public string? AccountId { get; set; }
    
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    
    [JsonPropertyName("total_value")]
    public decimal TotalValue { get; set; }
    
    [JsonPropertyName("is_verified")]
    public bool IsVerified { get; set; }
    
    [JsonPropertyName("processing_status")]
    public string ProcessingStatus { get; set; } = string.Empty;
    
    // Данные Fortnite (плоско)
    [JsonPropertyName("fortnite_value")]
    public decimal FortniteValue { get; set; }
    
    [JsonPropertyName("outfit_count")]
    public int OutfitCount { get; set; }
    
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
    
    [JsonPropertyName("items")]
    public List<FortniteItemDto> Items { get; set; } = new();
    
    // Данные Epic Games (плоско)
    [JsonPropertyName("epic_games_value")]
    public decimal EpicGamesValue { get; set; }
    
    [JsonPropertyName("total_games")]
    public int TotalGames { get; set; }
    
    [JsonPropertyName("games")]
    public List<string> Games { get; set; } = new();
    
    [JsonPropertyName("epic_games_titles")]
    public List<string> EpicGamesTitles { get; set; } = new();
    
    // Дополнительные поля
    [JsonPropertyName("screenshots")]
    public List<string> Screenshots { get; set; } = new();
    
    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = new();
    
    // Даты
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }
    
    [JsonPropertyName("verified_at")]
    public DateTime? VerifiedAt { get; set; }
    
    [JsonPropertyName("processed_at")]
    public DateTime? ProcessedAt { get; set; }
    
    [JsonPropertyName("sold_at")]
    public DateTime? SoldAt { get; set; }
}

