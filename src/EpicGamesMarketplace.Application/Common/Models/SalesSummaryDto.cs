namespace EpicGamesMarketplace.Application.Common.Models;

public class SalesSummaryDto
{
    public Guid Id { get; set; }
    public Guid AccountListingId { get; set; }
    public string AccountTitle { get; set; } = string.Empty;
    public string BuyerEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public string? ReferralSource { get; set; }
    public decimal? CommissionAmount { get; set; }
}