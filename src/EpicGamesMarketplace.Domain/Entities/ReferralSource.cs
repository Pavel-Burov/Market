using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Entities;

public class ReferralSource : BaseEntity
{
    public ReferralType Type { get; set; }
    public string SourceValue { get; set; } = string.Empty; // Code or domain name
    public bool IsActive { get; set; } = true;
    
    // Influencer relationship
    public Guid InfluencerId { get; set; }
    public virtual User Influencer { get; set; } = null!;
    
    // Optional relationships to specific promo code or tracked domain
    public Guid? PromoCodeId { get; set; }
    public virtual PromoCode? PromoCode { get; set; }
    
    public Guid? TrackedDomainId { get; set; }
    public virtual TrackedDomain? TrackedDomain { get; set; }
    
    // Tracking statistics
    public int TotalClicks { get; set; } = 0;
    public int TotalConversions { get; set; } = 0;
    public decimal TotalCommissionEarned { get; set; } = 0m;
    
    // Navigation properties
    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}