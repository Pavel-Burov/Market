namespace EpicGamesMarketplace.Application.Common.Models;

public class MarketplaceFullDataResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? ListingId { get; set; }
    public string? ListingUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Error { get; set; }
    public ProcessingInfoDto? ProcessingInfo { get; set; }
}

public class ProcessingInfoDto
{
    public DateTime ProcessedAt { get; set; }
    public string ProcessingTime { get; set; } = string.Empty;
    public bool DataComplete { get; set; }
    public Dictionary<string, bool> DataCompleteness { get; set; } = new();
    public AnalyticsInfoDto? Analytics { get; set; }
}

public class AnalyticsInfoDto
{
    public string EstimatedDemand { get; set; } = string.Empty;
    public string PriceCompetitiveness { get; set; } = string.Empty;
    public decimal RecommendedPrice { get; set; }
    public int SimilarListingsCount { get; set; }
}
