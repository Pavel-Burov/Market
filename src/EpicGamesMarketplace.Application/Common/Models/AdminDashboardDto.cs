namespace EpicGamesMarketplace.Application.Common.Models;

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }
    public int TotalBuyers { get; set; }
    public int TotalSellers { get; set; }
    public int TotalInfluencers { get; set; }
    public int TotalListings { get; set; }
    public int ActiveListings { get; set; }
    public int PendingListings { get; set; }
    public int TotalSales { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalCommissions { get; set; }
    public List<UserSummaryDto> RecentUsers { get; set; } = new();
    public List<AccountListingSummaryDto> RecentListings { get; set; } = new();
    public List<SalesSummaryDto> RecentSales { get; set; } = new();
    public DashboardStatsDto Stats { get; set; } = new();
}