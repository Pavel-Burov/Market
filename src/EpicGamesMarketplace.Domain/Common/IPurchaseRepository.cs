using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Domain.Common;

public interface IPurchaseRepository : IRepository<Purchase>
{
    Task<List<Purchase>> GetByBuyerAsync(Guid buyerId);
    Task<List<Purchase>> GetBySellerAsync(Guid sellerId);
    Task<List<Purchase>> GetByInfluencerAsync(Guid influencerId);
    Task<decimal> GetTotalCommissionByInfluencerAsync(Guid influencerId);
    Task<List<Purchase>> GetRecentPurchasesAsync(int count = 10);
    Task<List<Purchase>> GetPurchasesByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalRevenueAsync();
    Task<decimal> GetTotalRevenueByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<int> GetTotalSalesCountAsync();
    Task<int> GetSalesCountByDateRangeAsync(DateTime startDate, DateTime endDate);
}