using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Оптимизированные данные Fortnite аккаунта
/// </summary>
public class FortniteAccountDataDto
{
    [JsonPropertyName("value")]
    public MoneyDto Value { get; set; } = new();
    
    [JsonPropertyName("total_items")]
    public int TotalItems { get; set; }
    
    [JsonPropertyName("items")]
    public List<FortniteItemDto> Items { get; set; } = new List<FortniteItemDto>();
    
    [JsonPropertyName("item_counts")]
    public Dictionary<string, int> ItemCounts { get; set; } = new Dictionary<string, int>();
    
    [JsonPropertyName("stats")]
    public FortniteAccountStats Stats { get; set; } = new();
    
    [JsonPropertyName("battle_pass")]
    public FortniteBattlePassDto? BattlePass { get; set; }
    
    [JsonPropertyName("currencies")]
    public FortniteCurrenciesDto Currencies { get; set; } = new();
    
    /// <summary>
    /// Получить количество предметов определенного типа
    /// </summary>
    public int GetItemCount(string type)
    {
        return ItemCounts.TryGetValue(type, out var count) ? count : 0;
    }
}

/// <summary>
/// Статистика Fortnite аккаунта
/// </summary>
public class FortniteAccountStats
{
    [JsonPropertyName("level")]
    public int Level { get; set; }
    
    [JsonPropertyName("wins")]
    public int Wins { get; set; }
    
    [JsonPropertyName("kills")]
    public int Kills { get; set; }
    
    [JsonPropertyName("matches_played")]
    public int MatchesPlayed { get; set; }
    
    [JsonPropertyName("kd_ratio")]
    public decimal KdRatio { get; set; }
    
    [JsonPropertyName("win_rate")]
    public decimal WinRate { get; set; }
    
    [JsonPropertyName("season_stats")]
    public Dictionary<int, FortniteSeasonStats> SeasonStats { get; set; } = new();
}

/// <summary>
/// Статистика по сезону Fortnite
/// </summary>
public class FortniteSeasonStats
{
    [JsonPropertyName("season")]
    public int Season { get; set; }
    
    [JsonPropertyName("level")]
    public int Level { get; set; }
    
    [JsonPropertyName("wins")]
    public int Wins { get; set; }
    
    [JsonPropertyName("kills")]
    public int Kills { get; set; }
    
    [JsonPropertyName("matches")]
    public int Matches { get; set; }
}

/// <summary>
/// Данные Battle Pass
/// </summary>
public class FortniteBattlePassDto
{
    [JsonPropertyName("season")]
    public int Season { get; set; }
    
    [JsonPropertyName("tier")]
    public int Tier { get; set; }
    
    [JsonPropertyName("is_purchased")]
    public bool IsPurchased { get; set; }
    
    [JsonPropertyName("completed_seasons")]
    public List<int> CompletedSeasons { get; set; } = new();
}

/// <summary>
/// Валюты Fortnite аккаунта
/// </summary>
public class FortniteCurrenciesDto
{
    [JsonPropertyName("v_bucks")]
    public int VBucks { get; set; }
    
    [JsonPropertyName("battle_stars")]
    public int BattleStars { get; set; }
    
    [JsonPropertyName("seasonal_xp")]
    public long SeasonalXp { get; set; }
}