using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class AccountAnalytics : BaseEntity
{
    public string EstimatedDemand { get; set; } = string.Empty;
    public string PriceCompetitiveness { get; set; } = string.Empty;
    public int RecommendedCategory { get; set; }
    public int SimilarListingsCount { get; set; }
    public decimal AverageMarketPrice { get; set; }
    public decimal PriceRangeMin { get; set; }
    public decimal PriceRangeMax { get; set; }
    
    // Account listing relationship
    public Guid AccountListingId { get; set; }
    public virtual AccountListing AccountListing { get; set; } = null!;
}
