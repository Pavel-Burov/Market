using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

public class FortniteItemDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("rarity")]
    public string Rarity { get; set; } = string.Empty;
    
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    
    [JsonPropertyName("icon_url")]
    public string? IconUrl { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("value")]
    public decimal? Value { get; set; }
    
    // Backward compatibility
    [JsonIgnore]
    public string ItemId 
    { 
        get => Id; 
        set => Id = value; 
    }
}