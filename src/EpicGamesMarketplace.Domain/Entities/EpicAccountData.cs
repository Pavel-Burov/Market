using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class EpicAccountData : BaseEntity
{
    public decimal TotalValue { get; set; } = 0m;
    public int TotalGames { get; set; } = 0;
    
    // Games list stored as JSON in database for backward compatibility
    public List<string> Games { get; set; } = new List<string>();
    public List<string> EpicGamesTitles { get; set; } = new List<string>();
    
    // Navigation properties for detailed games
    public virtual ICollection<EpicGame> EpicGames { get; set; } = new List<EpicGame>();
    
    // Account listing relationship
    public Guid AccountListingId { get; set; }
    public virtual AccountListing AccountListing { get; set; } = null!;
}