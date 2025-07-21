using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Application.Common.Models;

public class SearchRequest
{
    public string? Query { get; set; }
    public AccountCategory? Category { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public AccountStatus? Status { get; set; }
    public bool? IsFeatured { get; set; }
    public string? SortBy { get; set; } = "CreatedAt"; // CreatedAt, Price, Title
    public string? SortOrder { get; set; } = "desc"; // asc, desc
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}