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
    
    // Seller information
    public Guid SellerId { get; set; }
    public virtual User Seller { get; set; } = null!;
    
    // Account data relationships (one-to-one)
    public virtual EpicAccountData? EpicData { get; set; }
    public virtual FortniteAccountData? FortniteData { get; set; }
    
    // Processing and analytics data
    public virtual AccountProcessingData? ProcessingData { get; set; }
    public virtual AccountMetadata? Metadata { get; set; }
    public virtual AccountAnalytics? Analytics { get; set; }
    
    // Media and metadata
    public virtual ICollection<Screenshot> Screenshots { get; set; } = new List<Screenshot>();
    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
    
    // Navigation properties
    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}