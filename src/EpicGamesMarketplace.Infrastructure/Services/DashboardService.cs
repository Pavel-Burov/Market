using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly IApplicationDbContext _context;
    private readonly IUserRepository _userRepository;
    private readonly IAccountListingRepository _accountListingRepository;
    private readonly IPurchaseRepository _purchaseRepository;

    public DashboardService(
        IApplicationDbContext context,
        IUserRepository userRepository,
        IAccountListingRepository accountListingRepository,
        IPurchaseRepository purchaseRepository)
    {
        _context = context;
        _userRepository = userRepository;
        _accountListingRepository = accountListingRepository;
        _purchaseRepository = purchaseRepository;
    }

    public async Task<SellerDashboardDto> GetSellerDashboardAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new ArgumentException("User not found");

        // Get seller's listings
        var listings = await _context.AccountListings
            .Where(l => l.SellerId == userId)
            .Include(l => l.Screenshots)
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync();

        // Get seller's sales
        var sales = await _purchaseRepository.GetBySellerAsync(userId);

        // Calculate stats
        var totalListings = listings.Count;
        var activeListings = listings.Count(l => l.Status == AccountStatus.Active);
        var soldListings = listings.Count(l => l.Status == AccountStatus.Sold);
        var pendingListings = listings.Count(l => l.Status == AccountStatus.Pending);

        var totalEarnings = sales.Where(s => s.Status == PurchaseStatus.Completed).Sum(s => s.Amount);
        var pendingEarnings = sales.Where(s => s.Status == PurchaseStatus.Pending).Sum(s => s.Amount);

        // Get recent listings (last 5)
        var recentListings = listings.Take(5).Select(MapToAccountListingSummary).ToList();

        // Get recent sales (last 5)
        var recentSales = sales.Take(5).Select(MapToSalesSummary).ToList();

        // Calculate monthly stats
        var stats = await CalculateSellerStatsAsync(userId);

        return new SellerDashboardDto
        {
            User = MapToUserDto(user),
            TotalListings = totalListings,
            ActiveListings = activeListings,
            SoldListings = soldListings,
            PendingListings = pendingListings,
            TotalEarnings = totalEarnings,
            PendingEarnings = pendingEarnings,
            RecentListings = recentListings,
            RecentSales = recentSales,
            Stats = stats
        };
    }

    public async Task<BuyerDashboardDto> GetBuyerDashboardAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new ArgumentException("User not found");

        // Get buyer's purchases
        var purchases = await _purchaseRepository.GetByBuyerAsync(userId);

        // Calculate stats
        var totalPurchases = purchases.Count;
        var totalSpent = purchases.Where(p => p.Status == PurchaseStatus.Completed).Sum(p => p.Amount);

        // Get recent purchases (last 5)
        var recentPurchases = purchases.Take(5).Select(MapToPurchaseHistory).ToList();

        // Get recommended listings (simple logic - get recent active listings)
        var recommendedListings = await _context.AccountListings
            .Where(l => l.Status == AccountStatus.Active && l.SellerId != userId)
            .Include(l => l.Screenshots)
            .OrderByDescending(l => l.CreatedAt)
            .Take(5)
            .Select(l => MapToAccountListingSummary(l))
            .ToListAsync();

        // Calculate monthly stats
        var stats = await CalculateBuyerStatsAsync(userId);

        return new BuyerDashboardDto
        {
            User = MapToUserDto(user),
            TotalPurchases = totalPurchases,
            TotalSpent = totalSpent,
            RecentPurchases = recentPurchases,
            RecommendedListings = recommendedListings,
            Stats = stats
        };
    }

    public async Task<AdminDashboardDto> GetAdminDashboardAsync()
    {
        // Get user counts
        var totalUsers = await _context.Users.CountAsync();
        var totalBuyers = await _context.Users.CountAsync(u => u.Role == UserRole.Buyer);
        var totalSellers = await _context.Users.CountAsync(u => u.Role == UserRole.Seller);
        var totalInfluencers = await _context.Users.CountAsync(u => u.IsInfluencer);

        // Get listing counts
        var totalListings = await _context.AccountListings.CountAsync();
        var activeListings = await _context.AccountListings.CountAsync(l => l.Status == AccountStatus.Active);
        var pendingListings = await _context.AccountListings.CountAsync(l => l.Status == AccountStatus.Pending);

        // Get sales stats
        var totalSales = await _purchaseRepository.GetTotalSalesCountAsync();
        var totalRevenue = await _purchaseRepository.GetTotalRevenueAsync();
        var totalCommissions = await _context.Purchases
            .Where(p => p.CommissionAmount.HasValue)
            .SumAsync(p => p.CommissionAmount.Value);

        // Get recent data
        var recentUsers = await _context.Users
            .Include(u => u.Profile)
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .Select(u => MapToUserSummary(u))
            .ToListAsync();

        var recentListings = await _context.AccountListings
            .Include(l => l.Screenshots)
            .Include(l => l.Seller)
            .OrderByDescending(l => l.CreatedAt)
            .Take(5)
            .Select(l => MapToAccountListingSummary(l))
            .ToListAsync();

        var recentSales = (await _purchaseRepository.GetRecentPurchasesAsync(5))
            .Select(MapToSalesSummary)
            .ToList();

        // Calculate monthly stats
        var stats = await CalculateAdminStatsAsync();

        return new AdminDashboardDto
        {
            TotalUsers = totalUsers,
            TotalBuyers = totalBuyers,
            TotalSellers = totalSellers,
            TotalInfluencers = totalInfluencers,
            TotalListings = totalListings,
            ActiveListings = activeListings,
            PendingListings = pendingListings,
            TotalSales = totalSales,
            TotalRevenue = totalRevenue,
            TotalCommissions = totalCommissions,
            RecentUsers = recentUsers,
            RecentListings = recentListings,
            RecentSales = recentSales,
            Stats = stats
        };
    }

    private async Task<DashboardStatsDto> CalculateSellerStatsAsync(Guid userId)
    {
        var now = DateTime.UtcNow;
        var thisMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var lastMonthStart = thisMonthStart.AddMonths(-1);
        var lastMonthEnd = thisMonthStart.AddDays(-1);

        var thisMonthSales = await _context.Purchases
            .Where(p => p.AccountListing.SellerId == userId && 
                       p.Status == PurchaseStatus.Completed &&
                       p.CreatedAt >= thisMonthStart)
            .ToListAsync();

        var lastMonthSales = await _context.Purchases
            .Where(p => p.AccountListing.SellerId == userId && 
                       p.Status == PurchaseStatus.Completed &&
                       p.CreatedAt >= lastMonthStart && p.CreatedAt <= lastMonthEnd)
            .ToListAsync();

        var thisMonthListings = await _context.AccountListings
            .CountAsync(l => l.SellerId == userId && l.CreatedAt >= thisMonthStart);

        var lastMonthListings = await _context.AccountListings
            .CountAsync(l => l.SellerId == userId && 
                           l.CreatedAt >= lastMonthStart && l.CreatedAt <= lastMonthEnd);

        var thisMonthEarnings = thisMonthSales.Sum(s => s.Amount);
        var lastMonthEarnings = lastMonthSales.Sum(s => s.Amount);

        return new DashboardStatsDto
        {
            ThisMonthEarnings = thisMonthEarnings,
            LastMonthEarnings = lastMonthEarnings,
            EarningsGrowth = CalculateGrowthPercentage(lastMonthEarnings, thisMonthEarnings),
            ThisMonthSales = thisMonthSales.Count,
            LastMonthSales = lastMonthSales.Count,
            SalesGrowth = CalculateGrowthPercentage(lastMonthSales.Count, thisMonthSales.Count),
            ThisMonthListings = thisMonthListings,
            LastMonthListings = lastMonthListings,
            ListingsGrowth = CalculateGrowthPercentage(lastMonthListings, thisMonthListings)
        };
    }

    private async Task<DashboardStatsDto> CalculateBuyerStatsAsync(Guid userId)
    {
        var now = DateTime.UtcNow;
        var thisMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var lastMonthStart = thisMonthStart.AddMonths(-1);
        var lastMonthEnd = thisMonthStart.AddDays(-1);

        var thisMonthPurchases = await _context.Purchases
            .Where(p => p.BuyerId == userId && 
                       p.Status == PurchaseStatus.Completed &&
                       p.CreatedAt >= thisMonthStart)
            .ToListAsync();

        var lastMonthPurchases = await _context.Purchases
            .Where(p => p.BuyerId == userId && 
                       p.Status == PurchaseStatus.Completed &&
                       p.CreatedAt >= lastMonthStart && p.CreatedAt <= lastMonthEnd)
            .ToListAsync();

        var thisMonthSpent = thisMonthPurchases.Sum(p => p.Amount);
        var lastMonthSpent = lastMonthPurchases.Sum(p => p.Amount);

        return new DashboardStatsDto
        {
            ThisMonthEarnings = thisMonthSpent,
            LastMonthEarnings = lastMonthSpent,
            EarningsGrowth = CalculateGrowthPercentage(lastMonthSpent, thisMonthSpent),
            ThisMonthSales = thisMonthPurchases.Count,
            LastMonthSales = lastMonthPurchases.Count,
            SalesGrowth = CalculateGrowthPercentage(lastMonthPurchases.Count, thisMonthPurchases.Count)
        };
    }

    private async Task<DashboardStatsDto> CalculateAdminStatsAsync()
    {
        var now = DateTime.UtcNow;
        var thisMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var lastMonthStart = thisMonthStart.AddMonths(-1);
        var lastMonthEnd = thisMonthStart.AddDays(-1);

        var thisMonthRevenue = await _purchaseRepository.GetTotalRevenueByDateRangeAsync(thisMonthStart, now);
        var lastMonthRevenue = await _purchaseRepository.GetTotalRevenueByDateRangeAsync(lastMonthStart, lastMonthEnd);

        var thisMonthSales = await _purchaseRepository.GetSalesCountByDateRangeAsync(thisMonthStart, now);
        var lastMonthSales = await _purchaseRepository.GetSalesCountByDateRangeAsync(lastMonthStart, lastMonthEnd);

        var thisMonthListings = await _context.AccountListings
            .CountAsync(l => l.CreatedAt >= thisMonthStart);

        var lastMonthListings = await _context.AccountListings
            .CountAsync(l => l.CreatedAt >= lastMonthStart && l.CreatedAt <= lastMonthEnd);

        return new DashboardStatsDto
        {
            ThisMonthEarnings = thisMonthRevenue,
            LastMonthEarnings = lastMonthRevenue,
            EarningsGrowth = CalculateGrowthPercentage(lastMonthRevenue, thisMonthRevenue),
            ThisMonthSales = thisMonthSales,
            LastMonthSales = lastMonthSales,
            SalesGrowth = CalculateGrowthPercentage(lastMonthSales, thisMonthSales),
            ThisMonthListings = thisMonthListings,
            LastMonthListings = lastMonthListings,
            ListingsGrowth = CalculateGrowthPercentage(lastMonthListings, thisMonthListings)
        };
    }

    private static decimal CalculateGrowthPercentage(decimal oldValue, decimal newValue)
    {
        if (oldValue == 0) return newValue > 0 ? 100 : 0;
        return ((newValue - oldValue) / oldValue) * 100;
    }

    private static decimal CalculateGrowthPercentage(int oldValue, int newValue)
    {
        if (oldValue == 0) return newValue > 0 ? 100 : 0;
        return ((decimal)(newValue - oldValue) / oldValue) * 100;
    }

    private static UserDto MapToUserDto(Domain.Entities.User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role.ToString(),
            Balance = user.Balance,
            IsInfluencer = user.IsInfluencer,
            CommissionRate = user.CommissionRate,
            CreatedAt = user.CreatedAt,
            Profile = user.Profile != null ? new UserProfileDto
            {
                Id = user.Profile.Id,
                UserId = user.Profile.UserId,
                FirstName = user.Profile.FirstName,
                LastName = user.Profile.LastName,
                DisplayName = user.Profile.DisplayName,
                PhoneNumber = user.Profile.PhoneNumber,
                Country = user.Profile.Country,
                City = user.Profile.City,
                AvatarUrl = user.Profile.AvatarUrl,
                DateOfBirth = user.Profile.DateOfBirth,
                EmailVerified = user.Profile.EmailVerified,
                PhoneVerified = user.Profile.PhoneVerified
            } : null
        };
    }

    private static UserSummaryDto MapToUserSummary(Domain.Entities.User user)
    {
        return new UserSummaryDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role.ToString(),
            Balance = user.Balance,
            IsInfluencer = user.IsInfluencer,
            CreatedAt = user.CreatedAt,
            DisplayName = user.Profile?.DisplayName
        };
    }

    private static AccountListingSummaryDto MapToAccountListingSummary(Domain.Entities.AccountListing listing)
    {
        return new AccountListingSummaryDto
        {
            Id = listing.Id,
            Title = listing.Title,
            Description = listing.Description,
            Price = listing.Price,
            Category = listing.Category.ToString(),
            Status = listing.Status.ToString(),
            CreatedAt = listing.CreatedAt,
            SellerEmail = listing.Seller?.Email,
            Screenshots = listing.Screenshots?.Select(s => s.Url).ToList() ?? new List<string>()
        };
    }

    private static PurchaseHistoryDto MapToPurchaseHistory(Domain.Entities.Purchase purchase)
    {
        return new PurchaseHistoryDto
        {
            Id = purchase.Id,
            AccountListingId = purchase.AccountListingId,
            AccountTitle = purchase.AccountListing?.Title ?? "",
            Amount = purchase.Amount,
            Status = purchase.Status.ToString(),
            PurchaseDate = purchase.CreatedAt,
            ReferralSource = purchase.ReferralSource?.SourceValue,
            CommissionAmount = purchase.CommissionAmount
        };
    }

    private static SalesSummaryDto MapToSalesSummary(Domain.Entities.Purchase purchase)
    {
        return new SalesSummaryDto
        {
            Id = purchase.Id,
            AccountListingId = purchase.AccountListingId,
            AccountTitle = purchase.AccountListing?.Title ?? "",
            BuyerEmail = purchase.Buyer?.Email ?? "",
            Amount = purchase.Amount,
            Status = purchase.Status.ToString(),
            SaleDate = purchase.CreatedAt,
            ReferralSource = purchase.ReferralSource?.SourceValue,
            CommissionAmount = purchase.CommissionAmount
        };
    }
}