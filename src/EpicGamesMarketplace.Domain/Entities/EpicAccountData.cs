using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class EpicAccountData : BaseEntity
{
    public string AccountId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? EmailPassword { get; set; }
    public decimal TotalValue { get; set; } = 0m;
    public int TotalGames { get; set; } = 0;
    
    // Games list stored as JSON in database
    public List<string> Games { get; set; } = new List<string>();
    public List<string> EpicGamesTitles { get; set; } = new List<string>();
    
    // Currency values
    public decimal TotalCostRub { get; set; } = 0m;
    public decimal TotalCostUsd { get; set; } = 0m;
    public string FormattedTotalRub { get; set; } = string.Empty;
    public string FormattedTotalUsd { get; set; } = string.Empty;
    
    // Account listing relationship
    public Guid AccountListingId { get; set; }
    public virtual AccountListing AccountListing { get; set; } = null!;
}