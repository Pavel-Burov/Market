using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class AccountMetadata : BaseEntity
{
    public string ProcessingTime { get; set; } = string.Empty;
    public string CheckerVersion { get; set; } = string.Empty;
    public string ApiVersion { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public int SuccessRate { get; set; }
    
    // Data completeness stored as JSON dictionary in database
    public Dictionary<string, bool> DataCompleteness { get; set; } = new();
    
    // Account listing relationship
    public Guid AccountListingId { get; set; }
    public virtual AccountListing AccountListing { get; set; } = null!;
}
