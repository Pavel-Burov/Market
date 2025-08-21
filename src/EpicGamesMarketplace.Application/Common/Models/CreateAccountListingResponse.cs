using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Оптимизированный ответ на создание листинга аккаунта
/// </summary>
public class CreateAccountListingResponse : ApiResponse<AccountListingCreatedDto>
{
    [JsonPropertyName("error")]
    public string? Error { get; set; }
    
    /// <summary>
    /// Статус обработки листинга
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}

/// <summary>
/// Данные созданного листинга аккаунта
/// </summary>
public class AccountListingCreatedDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
    
    [JsonPropertyName("price")]
    public MoneyDto Price { get; set; } = new();
    
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;
    
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
    
    [JsonPropertyName("listing_url")]
    public string? ListingUrl { get; set; }
    
    [JsonPropertyName("estimated_approval_time")]
    public string? EstimatedApprovalTime { get; set; }
    
    [JsonPropertyName("seller_guidelines_url")]
    public string? SellerGuidelinesUrl { get; set; }
}