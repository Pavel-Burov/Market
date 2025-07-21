using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;

/// <summary>
/// Compiled queries for frequently executed database operations to improve performance
/// </summary>
public static class CompiledQueries
{
    // User queries
    public static readonly Func<ApplicationDbContext, string, Task<User?>> GetUserByEmailAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, string email) =>
            context.Users
                .Where(u => !u.IsDeleted && u.Email == email)
                .Include(u => u.Profile)
                .FirstOrDefault());

    public static readonly Func<ApplicationDbContext, string, Task<bool>> EmailExistsAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, string email) =>
            context.Users.Any(u => !u.IsDeleted && u.Email == email));

    // Account listing queries
    public static readonly Func<ApplicationDbContext, AccountCategory, IAsyncEnumerable<AccountListing>> GetListingsByCategoryAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, AccountCategory category) =>
            context.AccountListings
                .Where(al => !al.IsDeleted && al.Category == category && al.Status == AccountStatus.Active)
                .Include(al => al.Seller)
                .Include(al => al.EpicData)
                .Include(al => al.FortniteData)
                .OrderByDescending(al => al.IsFeatured)
                .ThenByDescending(al => al.CreatedAt)
                .AsNoTracking());

    public static readonly Func<ApplicationDbContext, Guid, Task<AccountListing?>> GetListingByIdAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, Guid id) =>
            context.AccountListings
                .Where(al => !al.IsDeleted && al.Id == id)
                .Include(al => al.Seller)
                    .ThenInclude(s => s.Profile)
                .Include(al => al.EpicData)
                .Include(al => al.FortniteData)
                    .ThenInclude(fd => fd!.Items.Where(i => !i.IsDeleted))
                .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
                .Include(al => al.Tags.Where(t => !t.IsDeleted))
                .Include(al => al.PromoCode)
                    .ThenInclude(pc => pc!.Influencer)
                .AsNoTracking()
                .FirstOrDefault());

    public static readonly Func<ApplicationDbContext, Guid, IAsyncEnumerable<AccountListing>> GetListingsBySellerAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, Guid sellerId) =>
            context.AccountListings
                .Where(al => !al.IsDeleted && al.SellerId == sellerId)
                .Include(al => al.EpicData)
                .Include(al => al.FortniteData)
                .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
                .Include(al => al.Tags.Where(t => !t.IsDeleted))
                .OrderByDescending(al => al.CreatedAt)
                .AsNoTracking());

    public static readonly Func<ApplicationDbContext, IAsyncEnumerable<AccountListing>> GetFeaturedListingsAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context) =>
            context.AccountListings
                .Where(al => !al.IsDeleted && al.IsFeatured && al.Status == AccountStatus.Active)
                .Include(al => al.Seller)
                    .ThenInclude(s => s.Profile)
                .Include(al => al.EpicData)
                .Include(al => al.FortniteData)
                .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
                .Include(al => al.Tags.Where(t => !t.IsDeleted))
                .OrderByDescending(al => al.CreatedAt)
                .Take(20)
                .AsNoTracking());

    // Count queries for statistics
    public static readonly Func<ApplicationDbContext, Task<int>> GetTotalListingsCountAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context) =>
            context.AccountListings.Count(al => !al.IsDeleted));

    public static readonly Func<ApplicationDbContext, AccountCategory, Task<int>> GetListingsCountByCategoryAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, AccountCategory category) =>
            context.AccountListings.Count(al => !al.IsDeleted && al.Category == category));

    public static readonly Func<ApplicationDbContext, AccountStatus, Task<int>> GetListingsCountByStatusAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, AccountStatus status) =>
            context.AccountListings.Count(al => !al.IsDeleted && al.Status == status));

    // Authentication queries
    public static readonly Func<ApplicationDbContext, string, Task<ApiKey?>> GetApiKeyByHashAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, string keyHash) =>
            context.ApiKeys
                .Where(ak => ak.Key == keyHash && ak.IsActive && !ak.IsDeleted)
                .Include(ak => ak.User)
                .FirstOrDefault());

    public static readonly Func<ApplicationDbContext, string, Task<PromoCode?>> GetPromoCodeByCodeAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, string code) =>
            context.PromoCodes
                .Where(pc => pc.Code == code && pc.IsActive && !pc.IsDeleted)
                .Include(pc => pc.Influencer)
                .FirstOrDefault());

    public static readonly Func<ApplicationDbContext, string, Task<RefreshToken?>> GetRefreshTokenAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, string token) =>
            context.RefreshTokens
                .Where(rt => rt.Token == token && !rt.IsRevoked && rt.ExpiresAt > DateTime.UtcNow)
                .Include(rt => rt.User)
                .FirstOrDefault());

    // Purchase and transaction queries
    public static readonly Func<ApplicationDbContext, Guid, IAsyncEnumerable<Purchase>> GetPurchasesByBuyerAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, Guid buyerId) =>
            context.Purchases
                .Where(p => p.BuyerId == buyerId)
                .Include(p => p.AccountListing)
                    .ThenInclude(al => al.EpicData)
                .Include(p => p.AccountListing)
                    .ThenInclude(al => al.FortniteData)
                .OrderByDescending(p => p.CreatedAt)
                .AsNoTracking());

    public static readonly Func<ApplicationDbContext, Guid, IAsyncEnumerable<Transaction>> GetTransactionsByUserAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, Guid userId) =>
            context.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .AsNoTracking());

    // Dashboard statistics queries
    public static readonly Func<ApplicationDbContext, Guid, Task<decimal>> GetUserBalanceAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, Guid userId) =>
            context.Users
                .Where(u => u.Id == userId && !u.IsDeleted)
                .Select(u => u.Balance)
                .FirstOrDefault());

    public static readonly Func<ApplicationDbContext, Guid, Task<int>> GetSellerListingsCountAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, Guid sellerId) =>
            context.AccountListings
                .Count(al => !al.IsDeleted && al.SellerId == sellerId));

    public static readonly Func<ApplicationDbContext, Guid, Task<int>> GetBuyerPurchasesCountAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, Guid buyerId) =>
            context.Purchases
                .Count(p => p.BuyerId == buyerId));

    // Price range queries
    public static readonly Func<ApplicationDbContext, decimal, decimal, IAsyncEnumerable<AccountListing>> GetListingsByPriceRangeAsync =
        EF.CompileAsyncQuery((ApplicationDbContext context, decimal minPrice, decimal maxPrice) =>
            context.AccountListings
                .Where(al => !al.IsDeleted && 
                           al.Status == AccountStatus.Active && 
                           al.Price >= minPrice && 
                           al.Price <= maxPrice)
                .Include(al => al.Seller)
                    .ThenInclude(s => s.Profile)
                .Include(al => al.EpicData)
                .Include(al => al.FortniteData)
                .OrderByDescending(al => al.IsFeatured)
                .ThenBy(al => al.Price)
                .AsNoTracking());
}