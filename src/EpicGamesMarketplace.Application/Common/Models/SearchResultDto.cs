using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Расширенный результат поиска с метаданными
/// </summary>
/// <typeparam name="T">Тип элементов в результатах</typeparam>
public class SearchResultDto<T> : ApiResponse<SearchDataDto<T>>
{
    public SearchResultDto()
    {
        Success = true;
        Data = new SearchDataDto<T>();
    }
    
    public SearchResultDto(IEnumerable<T> items, SearchMetadataDto metadata)
    {
        Success = true;
        Data = new SearchDataDto<T>
        {
            Items = items.ToList(),
            Metadata = metadata
        };
    }
}

/// <summary>
/// Данные результата поиска
/// </summary>
/// <typeparam name="T">Тип элементов</typeparam>
public class SearchDataDto<T>
{
    [JsonPropertyName("items")]
    public List<T> Items { get; set; } = new();
    
    [JsonPropertyName("metadata")]
    public SearchMetadataDto Metadata { get; set; } = new();
}

/// <summary>
/// Метаданные поиска и пагинации
/// </summary>
public class SearchMetadataDto
{
    [JsonPropertyName("pagination")]
    public PaginationInfoDto Pagination { get; set; } = new();
    
    [JsonPropertyName("search_info")]
    public SearchInfoDto SearchInfo { get; set; } = new();
    
    [JsonPropertyName("filters_applied")]
    public Dictionary<string, object> FiltersApplied { get; set; } = new();
    
    [JsonPropertyName("sort_info")]
    public SortInfoDto SortInfo { get; set; } = new();
    
    [JsonPropertyName("performance")]
    public SearchPerformanceDto Performance { get; set; } = new();
}

/// <summary>
/// Информация о пагинации
/// </summary>
public class PaginationInfoDto
{
    [JsonPropertyName("total_count")]
    public int TotalCount { get; set; }
    
    [JsonPropertyName("page")]
    public int Page { get; set; }
    
    [JsonPropertyName("page_size")]
    public int PageSize { get; set; }
    
    [JsonPropertyName("total_pages")]
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    
    [JsonPropertyName("has_next_page")]
    public bool HasNextPage => Page < TotalPages;
    
    [JsonPropertyName("has_previous_page")]
    public bool HasPreviousPage => Page > 1;
    
    [JsonPropertyName("items_from")]
    public int ItemsFrom => TotalCount > 0 && PageSize > 0 ? (Page - 1) * PageSize + 1 : 0;
    
    [JsonPropertyName("items_to")]
    public int ItemsTo => Math.Min(Page * PageSize, TotalCount);
}

/// <summary>
/// Информация о поиске
/// </summary>
public class SearchInfoDto
{
    [JsonPropertyName("query")]
    public string? Query { get; set; }
    
    [JsonPropertyName("search_type")]
    public string SearchType { get; set; } = "standard"; // "standard", "advanced", "catalog"
    
    [JsonPropertyName("results_found")]
    public bool ResultsFound { get; set; } = true;
    
    [JsonPropertyName("suggestions")]
    public List<string> Suggestions { get; set; } = new();
}

/// <summary>
/// Информация о сортировке
/// </summary>
public class SortInfoDto
{
    [JsonPropertyName("sort_by")]
    public string SortBy { get; set; } = string.Empty;
    
    [JsonPropertyName("sort_order")]
    public string SortOrder { get; set; } = "desc";
    
    [JsonPropertyName("available_sorts")]
    public List<SortOptionDto> AvailableSorts { get; set; } = new();
}

/// <summary>
/// Опция сортировки
/// </summary>
public class SortOptionDto
{
    [JsonPropertyName("field")]
    public string Field { get; set; } = string.Empty;
    
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;
    
    [JsonPropertyName("directions")]
    public List<string> Directions { get; set; } = new() { "asc", "desc" };
}

/// <summary>
/// Информация о производительности поиска
/// </summary>
public class SearchPerformanceDto
{
    [JsonPropertyName("search_time_ms")]
    public int SearchTimeMs { get; set; }
    
    [JsonPropertyName("total_time_ms")]
    public int TotalTimeMs { get; set; }
    
    [JsonPropertyName("cached")]
    public bool Cached { get; set; }
    
    [JsonPropertyName("index_used")]
    public string? IndexUsed { get; set; }
}