using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class PromoCode : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? ExpiresAt { get; set; }
    public int UsageCount { get; set; } = 0;
    public decimal TotalCommissionEarned { get; set; } = 0m;
    
    // Influencer relationship
    public Guid InfluencerId { get; set; }
    public virtual User Influencer { get; set; } = null!;
    
    // Navigation properties
    public virtual ICollection<AccountListing> AccountListings { get; set; } = new List<AccountListing>();
    public virtual ICollection<ReferralSource> ReferralSources { get; set; } = new List<ReferralSource>();
}