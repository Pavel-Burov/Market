using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class EpicGame : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public decimal EstimatedValue { get; set; }
    public decimal OriginalPriceRub { get; set; }
    public decimal OriginalPriceUsd { get; set; }
    
    // Epic account data relationship
    public Guid EpicAccountDataId { get; set; }
    public virtual EpicAccountData EpicAccountData { get; set; } = null!;
}
