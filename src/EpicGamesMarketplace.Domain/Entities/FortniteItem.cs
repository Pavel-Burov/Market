using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class FortniteItem : BaseEntity
{
    public string ItemId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Rarity { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public string? Description { get; set; }
    public decimal? Value { get; set; }
    
    // Fortnite account data relationship
    public Guid FortniteAccountDataId { get; set; }
    public virtual FortniteAccountData FortniteAccountData { get; set; } = null!;
}