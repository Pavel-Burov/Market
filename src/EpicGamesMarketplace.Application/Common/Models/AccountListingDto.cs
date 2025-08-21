using System.Text.Json.Serialization;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Оптимизированная модель листинга аккаунта
/// </summary>
public class AccountListingDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    
    [JsonPropertyName("price")]
    public MoneyDto Price { get; set; } = new();
    
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
    
    [JsonPropertyName("is_negotiable")]
    public bool IsNegotiable { get; set; }
    
    [JsonPropertyName("is_featured")]
    public bool IsFeatured { get; set; }
    
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }
    
    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }
    
    [JsonPropertyName("seller")]
    public SellerInfoDto Seller { get; set; } = new();
    
    [JsonPropertyName("account_data")]
    public AccountDataDto AccountData { get; set; } = new();
    
    [JsonPropertyName("media")]
    public AccountMediaDto Media { get; set; } = new();
    
    [JsonPropertyName("metadata")]
    public AccountMetadataDto Metadata { get; set; } = new();
}

/// <summary>
/// Информация о продавце
/// </summary>
public class SellerInfoDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    
    [JsonPropertyName("rating")]
    public decimal? Rating { get; set; }
    
    [JsonPropertyName("total_sales")]
    public int TotalSales { get; set; }
    
    [JsonPropertyName("member_since")]
    public DateTime MemberSince { get; set; }
    
    [JsonPropertyName("is_verified")]
    public bool IsVerified { get; set; }
}

/// <summary>
/// Унифицированные данные аккаунта (Fortnite или Epic Games)
/// </summary>
public class AccountDataDto
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty; // "fortnite" или "epic_games"
    
    [JsonPropertyName("fortnite")]
    public FortniteAccountDataDto? Fortnite { get; set; }
    
    [JsonPropertyName("epic_games")]
    public EpicAccountDataDto? EpicGames { get; set; }
    
    [JsonPropertyName("credentials")]
    public AccountCredentialsDto? Credentials { get; set; } // Только для владельца/покупателя
}

/// <summary>
/// Учетные данные аккаунта (конфиденциально)
/// </summary>
public class AccountCredentialsDto
{
    [JsonPropertyName("username")]
    public string? Username { get; set; }
    
    [JsonPropertyName("email")]
    public string? Email { get; set; }
    
    [JsonPropertyName("password")]
    public string? Password { get; set; }
    
    [JsonPropertyName("email_password")]
    public string? EmailPassword { get; set; }
    
    [JsonPropertyName("two_factor_enabled")]
    public bool TwoFactorEnabled { get; set; }
}

/// <summary>
/// Медиа материалы аккаунта
/// </summary>
public class AccountMediaDto
{
    [JsonPropertyName("screenshots")]
    public List<MediaFileDto> Screenshots { get; set; } = new();
    
    [JsonPropertyName("videos")]
    public List<MediaFileDto> Videos { get; set; } = new();
    
    [JsonPropertyName("thumbnail")]
    public string? Thumbnail { get; set; }
}

/// <summary>
/// Информация о медиа файле
/// </summary>
public class MediaFileDto
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    
    [JsonPropertyName("title")]
    public string? Title { get; set; }
    
    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("size")]
    public long? Size { get; set; }
    
    [JsonPropertyName("mime_type")]
    public string? MimeType { get; set; }
}

/// <summary>
/// Метаданные аккаунта
/// </summary>
public class AccountMetadataDto
{
    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = new();
    
    [JsonPropertyName("view_count")]
    public int ViewCount { get; set; }
    
    [JsonPropertyName("favorite_count")]
    public int FavoriteCount { get; set; }
    
    [JsonPropertyName("last_updated")]
    public DateTime? LastUpdated { get; set; }
    
    [JsonPropertyName("verification_status")]
    public string VerificationStatus { get; set; } = "pending"; // "pending", "verified", "rejected"
    
    [JsonPropertyName("quality_score")]
    public decimal? QualityScore { get; set; } // 0.0 - 10.0
}