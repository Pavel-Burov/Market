using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Оптимизированные данные аккаунта Epic Games Store
/// </summary>
public class EpicAccountDataDto
{
    [JsonPropertyName("account_id")]
    public string AccountId { get; set; } = string.Empty;
    
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    
    [JsonPropertyName("total_games")]
    public int TotalGames { get; set; }
    
    [JsonPropertyName("games")]
    public List<EpicGameDto> Games { get; set; } = new List<EpicGameDto>();
    
    [JsonPropertyName("value")]
    public MoneyDto Value { get; set; } = new();
    
    [JsonPropertyName("stats")]
    public EpicAccountStats Stats { get; set; } = new();
}

/// <summary>
/// Информация об игре в Epic Games Store
/// </summary>
public class EpicGameDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("developer")]
    public string? Developer { get; set; }
    
    [JsonPropertyName("genre")]
    public string? Genre { get; set; }
    
    [JsonPropertyName("value")]
    public MoneyDto? Value { get; set; }
    
    [JsonPropertyName("acquisition_date")]
    public DateTime? AcquisitionDate { get; set; }
}

/// <summary>
/// Статистика аккаунта Epic Games
/// </summary>
public class EpicAccountStats
{
    [JsonPropertyName("total_achievements")]
    public int TotalAchievements { get; set; }
    
    [JsonPropertyName("total_playtime_hours")]
    public decimal TotalPlaytimeHours { get; set; }
    
    [JsonPropertyName("account_level")]
    public int AccountLevel { get; set; }
    
    [JsonPropertyName("friends_count")]
    public int FriendsCount { get; set; }
}