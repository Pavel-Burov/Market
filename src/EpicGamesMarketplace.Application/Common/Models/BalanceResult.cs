namespace EpicGamesMarketplace.Application.Common.Models;

public class BalanceResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public decimal NewBalance { get; set; }
    public Guid? TransactionId { get; set; }
}