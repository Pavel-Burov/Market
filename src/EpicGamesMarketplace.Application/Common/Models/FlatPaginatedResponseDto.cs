using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Пагинированный ответ с плоской структурой аккаунтов
/// </summary>
public class FlatPaginatedResponseDto
{
    [JsonPropertyName("items")]
    public List<FlatAccountListingDto> Items { get; set; } = new();
    
    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }
    
    [JsonPropertyName("page")]
    public int Page { get; set; }
    
    [JsonPropertyName("page_size")]
    public int PageSize { get; set; }
    
    [JsonPropertyName("total_pages")]
    public int TotalPages { get; set; }
    
    [JsonPropertyName("has_next_page")]
    public bool HasNextPage { get; set; }
    
    [JsonPropertyName("has_previous_page")]
    public bool HasPreviousPage { get; set; }
}

