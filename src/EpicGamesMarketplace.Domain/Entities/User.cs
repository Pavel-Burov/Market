using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Buyer;
    public decimal Balance { get; set; } = 0m;
    
    // Influencer-specific properties
    public bool IsInfluencer { get; set; } = false;
    public decimal CommissionRate { get; set; } = 0m;
    
    // Navigation properties
    public virtual UserProfile? Profile { get; set; }
    public virtual ICollection<PromoCode> PromoCodes { get; set; } = new List<PromoCode>();
    public virtual ICollection<TrackedDomain> TrackedDomains { get; set; } = new List<TrackedDomain>();
    public virtual ICollection<AccountListing> AccountListings { get; set; } = new List<AccountListing>();
    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}