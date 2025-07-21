using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class Tag : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    
    // Many-to-many relationship with AccountListing
    public virtual ICollection<AccountListing> AccountListings { get; set; } = new List<AccountListing>();
}