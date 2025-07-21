namespace EpicGamesMarketplace.Application.Common.Models;

public class DashboardStatsDto
{
    public decimal ThisMonthEarnings { get; set; }
    public decimal LastMonthEarnings { get; set; }
    public decimal EarningsGrowth { get; set; }
    public int ThisMonthSales { get; set; }
    public int LastMonthSales { get; set; }
    public decimal SalesGrowth { get; set; }
    public int ThisMonthListings { get; set; }
    public int LastMonthListings { get; set; }
    public decimal ListingsGrowth { get; set; }
}