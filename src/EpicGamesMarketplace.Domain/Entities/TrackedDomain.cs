using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class TrackedDomain : BaseEntity
{
    public string Domain { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int ClickCount { get; set; } = 0;
    public int ConversionCount { get; set; } = 0;
    
    // Influencer relationship
    public Guid InfluencerId { get; set; }
    public virtual User Influencer { get; set; } = null!;
    
    // Navigation properties
    public virtual ICollection<ReferralSource> ReferralSources { get; set; } = new List<ReferralSource>();
}