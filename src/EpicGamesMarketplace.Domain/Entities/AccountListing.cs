using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Entities;

public class AccountListing : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public AccountCategory Category { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Pending;
    public bool IsNegotiable { get; set; } = false;
    public bool IsFeatured { get; set; } = false;
    
    // Consolidated account credentials (moved from EpicAccountData)
    public string? AccountEmail { get; set; }
    public string? AccountPassword { get; set; }
    public string? EmailPassword { get; set; }
    public string? AccountId { get; set; }
    
    // Consolidated processing data (moved from AccountProcessingData)
    public decimal TotalValue { get; set; } = 0m;
    public string ProcessingStatus { get; set; } = "pending";
    public DateTime? ProcessedAt { get; set; }
    public bool IsVerified { get; set; } = false;
    public DateTime? VerifiedAt { get; set; }
    public DateTime? SoldAt { get; set; }
    
    // Seller information
    public Guid SellerId { get; set; }
    public virtual User Seller { get; set; } = null!;
    
    // Simplified account data relationships (one-to-one)
    public virtual EpicAccountData? EpicData { get; set; }
    public virtual FortniteAccountData? FortniteData { get; set; }
    
    // Media and metadata
    public virtual ICollection<Screenshot> Screenshots { get; set; } = new List<Screenshot>();
    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
    
    // Navigation properties
    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}