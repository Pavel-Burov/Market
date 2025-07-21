using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.Repositories;

public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
{
    public TransactionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<List<Transaction>> GetByUserIdAsync(Guid userId)
    {
        return await _context.Transactions
            .Where(t => t.UserId == userId)
            .AsSplitQuery()
            .Include(t => t.Purchase)
                .ThenInclude(p => p!.AccountListing)
            .Include(t => t.User)
                .ThenInclude(u => u.Profile)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Take(100) // Limit for performance
            .ToListAsync();
    }

    public async Task<List<Transaction>> GetByUserIdAndTypeAsync(Guid userId, TransactionType type)
    {
        return await _context.Transactions
            .Where(t => t.UserId == userId && t.Type == type)
            .AsSplitQuery()
            .Include(t => t.Purchase)
                .ThenInclude(p => p!.AccountListing)
            .Include(t => t.User)
                .ThenInclude(u => u.Profile)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Take(100) // Limit for performance
            .ToListAsync();
    }

    public async Task<List<Transaction>> GetByUserIdAndDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate)
    {
        return await _context.Transactions
            .Where(t => t.UserId == userId && 
                       t.CreatedAt >= startDate && 
                       t.CreatedAt <= endDate)
            .AsSplitQuery()
            .Include(t => t.Purchase)
                .ThenInclude(p => p!.AccountListing)
            .Include(t => t.User)
                .ThenInclude(u => u.Profile)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Take(500) // Limit for performance on date ranges
            .ToListAsync();
    }

    public async Task<decimal> GetTotalByUserIdAndTypeAsync(Guid userId, TransactionType type)
    {
        return await _context.Transactions
            .Where(t => t.UserId == userId && 
                       t.Type == type && 
                       t.Status == TransactionStatus.Completed)
            .SumAsync(t => t.Amount);
    }

    public async Task<Transaction?> GetByReferenceAsync(string reference)
    {
        return await _context.Transactions
            .Where(t => t.Reference == reference)
            .AsSplitQuery()
            .Include(t => t.User)
                .ThenInclude(u => u.Profile)
            .Include(t => t.Purchase)
                .ThenInclude(p => p!.AccountListing)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<List<Transaction>> GetPendingTransactionsAsync()
    {
        return await _context.Transactions
            .Where(t => t.Status == TransactionStatus.Pending)
            .AsSplitQuery()
            .Include(t => t.User)
                .ThenInclude(u => u.Profile)
            .Include(t => t.Purchase)
                .ThenInclude(p => p!.AccountListing)
            .AsNoTracking()
            .OrderBy(t => t.CreatedAt)
            .Take(100) // Limit for performance
            .ToListAsync();
    }

    public async Task<(IEnumerable<Transaction> Items, int TotalCount)> GetTransactionsPaginatedAsync(
        Guid? userId,
        TransactionType? type,
        TransactionStatus? status,
        DateTime? startDate,
        DateTime? endDate,
        int page,
        int pageSize)
    {
        var queryable = _context.Transactions.AsQueryable();

        // Apply filters in order of selectivity
        if (userId.HasValue)
        {
            queryable = queryable.Where(t => t.UserId == userId.Value);
        }

        if (type.HasValue)
        {
            queryable = queryable.Where(t => t.Type == type.Value);
        }

        if (status.HasValue)
        {
            queryable = queryable.Where(t => t.Status == status.Value);
        }

        if (startDate.HasValue)
        {
            queryable = queryable.Where(t => t.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            queryable = queryable.Where(t => t.CreatedAt <= endDate.Value);
        }

        // Use pagination helper for efficient pagination
        return await queryable
            .AsSplitQuery()
            .Include(t => t.User)
                .ThenInclude(u => u.Profile)
            .Include(t => t.Purchase)
                .ThenInclude(p => p!.AccountListing)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .PaginateAsync(page, pageSize);
    }
}