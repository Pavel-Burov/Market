namespace EpicGamesMarketplace.Application.Common.Models;

public class SellerDashboardDto
{
    public UserDto User { get; set; } = null!;
    public int TotalListings { get; set; }
    public int ActiveListings { get; set; }
    public int SoldListings { get; set; }
    public int PendingListings { get; set; }
    public decimal TotalEarnings { get; set; }
    public decimal PendingEarnings { get; set; }
    public List<AccountListingSummaryDto> RecentListings { get; set; } = new();
    public List<SalesSummaryDto> RecentSales { get; set; } = new();
    public DashboardStatsDto Stats { get; set; } = new();
}