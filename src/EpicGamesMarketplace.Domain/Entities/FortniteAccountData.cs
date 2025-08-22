using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class FortniteAccountData : BaseEntity
{
    public decimal FortniteValue { get; set; } = 0m;
    public int TotalItems { get; set; } = 0;
    
    // Item counts by type
    public int OutfitCount { get; set; } = 0;
    public int BackpackCount { get; set; } = 0;
    public int PickaxeCount { get; set; } = 0;
    public int GliderCount { get; set; } = 0;
    public int WrapCount { get; set; } = 0;
    public int EmoteCount { get; set; } = 0;
    
    // Calculated property for type counts  
    public Dictionary<string, int> TypeCounts { get; set; } = new Dictionary<string, int>();
    
    // Helper method to update TypeCounts when counts change
    public void UpdateTypeCounts()
    {
        TypeCounts.Clear();
        TypeCounts["outfit"] = OutfitCount;
        TypeCounts["backpack"] = BackpackCount;
        TypeCounts["pickaxe"] = PickaxeCount;
        TypeCounts["glider"] = GliderCount;
        TypeCounts["wrap"] = WrapCount;
        TypeCounts["emote"] = EmoteCount;
    }
    
    // Account listing relationship
    public Guid AccountListingId { get; set; }
    public virtual AccountListing AccountListing { get; set; } = null!;
    
    // Navigation properties
    public virtual ICollection<FortniteItem> Items { get; set; } = new List<FortniteItem>();
}