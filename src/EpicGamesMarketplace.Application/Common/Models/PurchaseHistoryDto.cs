namespace EpicGamesMarketplace.Application.Common.Models;

public class PurchaseHistoryDto
{
    public Guid Id { get; set; }
    public Guid AccountListingId { get; set; }
    public string AccountTitle { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public string? ReferralSource { get; set; }
    public decimal? CommissionAmount { get; set; }
}