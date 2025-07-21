namespace EpicGamesMarketplace.Application.Common.Models;

public class BuyerDashboardDto
{
    public UserDto User { get; set; } = null!;
    public int TotalPurchases { get; set; }
    public decimal TotalSpent { get; set; }
    public List<PurchaseHistoryDto> RecentPurchases { get; set; } = new();
    public List<AccountListingSummaryDto> RecommendedListings { get; set; } = new();
    public DashboardStatsDto Stats { get; set; } = new();
}