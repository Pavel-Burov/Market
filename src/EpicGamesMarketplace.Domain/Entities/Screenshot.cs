using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class Screenshot : BaseEntity
{
    public string Url { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Order { get; set; } = 0;
    
    // Account listing relationship
    public Guid AccountListingId { get; set; }
    public virtual AccountListing AccountListing { get; set; } = null!;
}