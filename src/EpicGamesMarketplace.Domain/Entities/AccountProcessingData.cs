using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class AccountProcessingData : BaseEntity
{
    public string? PromoCode { get; set; }
    public string? AccountDomain { get; set; }
    public string MarketStatus { get; set; } = "pending";
    public string? ItemId { get; set; }
    public string? MarketItemId { get; set; }
    public string? MarketUrl { get; set; }
    public string? MarketError { get; set; }
    public DateTime? ProcessingStarted { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public bool Verified { get; set; } = false;
    public DateTime? VerifiedAt { get; set; }
    public decimal AccountValue { get; set; }
    public decimal TotalValue { get; set; }
    
    // Categories stored as JSON dictionary in database
    public Dictionary<string, bool> Categories { get; set; } = new();
    public Dictionary<string, decimal> CategoryValues { get; set; } = new();
    
    public DateTime? SoldAt { get; set; }
    public DateTime? HoldUntil { get; set; }
    
    // Account listing relationship
    public Guid AccountListingId { get; set; }
    public virtual AccountListing AccountListing { get; set; } = null!;
}
