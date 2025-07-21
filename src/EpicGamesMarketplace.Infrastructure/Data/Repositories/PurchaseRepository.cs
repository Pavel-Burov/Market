using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.Repositories;

public class PurchaseRepository : BaseRepository<Purchase>, IPurchaseRepository
{
    public PurchaseRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<Purchase>> GetByBuyerAsync(Guid buyerId)
    {
        return await _context.Purchases
            .Where(p => p.BuyerId == buyerId)
            .AsSplitQuery()
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.EpicData)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.FortniteData)
            .Include(p => p.ReferralSource)
                .ThenInclude(rs => rs!.Influencer)
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Purchase>> GetBySellerAsync(Guid sellerId)
    {
        return await _context.Purchases
            .Where(p => p.AccountListing.SellerId == sellerId)
            .AsSplitQuery()
            .Include(p => p.Buyer)
                .ThenInclude(b => b.Profile)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.EpicData)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.FortniteData)
            .Include(p => p.ReferralSource)
                .ThenInclude(rs => rs!.Influencer)
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Purchase>> GetByInfluencerAsync(Guid influencerId)
    {
        return await _context.Purchases
            .Where(p => p.ReferralSource != null && p.ReferralSource.InfluencerId == influencerId)
            .AsSplitQuery()
            .Include(p => p.Buyer)
                .ThenInclude(b => b.Profile)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.EpicData)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.FortniteData)
            .Include(p => p.ReferralSource)
                .ThenInclude(rs => rs!.Influencer)
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<decimal> GetTotalCommissionByInfluencerAsync(Guid influencerId)
    {
        return await _context.Purchases
            .Where(p => p.ReferralSource != null && 
                       p.ReferralSource.InfluencerId == influencerId && 
                       p.CommissionAmount.HasValue)
            .SumAsync(p => p.CommissionAmount.Value);
    }

    public async Task<List<Purchase>> GetRecentPurchasesAsync(int count = 10)
    {
        return await _context.Purchases
            .AsSplitQuery()
            .Include(p => p.Buyer)
                .ThenInclude(b => b.Profile)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.EpicData)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.FortniteData)
            .Include(p => p.ReferralSource)
                .ThenInclude(rs => rs!.Influencer)
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Take(Math.Min(count, 50)) // Limit max count for performance
            .ToListAsync();
    }

    public async Task<List<Purchase>> GetPurchasesByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Purchases
            .Where(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate)
            .AsSplitQuery()
            .Include(p => p.Buyer)
                .ThenInclude(b => b.Profile)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.EpicData)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.FortniteData)
            .Include(p => p.ReferralSource)
                .ThenInclude(rs => rs!.Influencer)
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Take(1000) // Limit for performance on large date ranges
            .ToListAsync();
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        return await _context.Purchases
            .Where(p => p.Status == PurchaseStatus.Completed)
            .SumAsync(p => p.Amount);
    }

    public async Task<decimal> GetTotalRevenueByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Purchases
            .Where(p => p.Status == PurchaseStatus.Completed && 
                       p.CreatedAt >= startDate && 
                       p.CreatedAt <= endDate)
            .SumAsync(p => p.Amount);
    }

    public async Task<int> GetTotalSalesCountAsync()
    {
        return await _context.Purchases
            .Where(p => p.Status == PurchaseStatus.Completed)
            .CountAsync();
    }

    public async Task<int> GetSalesCountByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.Purchases
            .Where(p => p.Status == PurchaseStatus.Completed && 
                       p.CreatedAt >= startDate && 
                       p.CreatedAt <= endDate)
            .CountAsync();
    }

    public async Task<(IEnumerable<Purchase> Items, int TotalCount)> GetPurchasesPaginatedAsync(
        Guid? buyerId,
        Guid? sellerId,
        Guid? influencerId,
        PurchaseStatus? status,
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize)
    {
        var queryable = _context.Purchases.AsQueryable();

        // Apply filters in order of selectivity
        if (buyerId.HasValue)
        {
            queryable = queryable.Where(p => p.BuyerId == buyerId.Value);
        }

        if (sellerId.HasValue)
        {
            queryable = queryable.Where(p => p.AccountListing.SellerId == sellerId.Value);
        }

        if (influencerId.HasValue)
        {
            queryable = queryable.Where(p => p.ReferralSource != null && 
                                           p.ReferralSource.InfluencerId == influencerId.Value);
        }

        if (status.HasValue)
        {
            queryable = queryable.Where(p => p.Status == status.Value);
        }

        if (startDate.HasValue)
        {
            queryable = queryable.Where(p => p.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            queryable = queryable.Where(p => p.CreatedAt <= endDate.Value);
        }

        // Use pagination helper for efficient pagination
        return await queryable
            .AsSplitQuery()
            .Include(p => p.Buyer)
                .ThenInclude(b => b.Profile)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.EpicData)
            .Include(p => p.AccountListing)
                .ThenInclude(al => al.FortniteData)
            .Include(p => p.ReferralSource)
                .ThenInclude(rs => rs!.Influencer)
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .PaginateAsync(page, pageSize);
    }
}