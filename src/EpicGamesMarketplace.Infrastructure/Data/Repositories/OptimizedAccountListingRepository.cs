using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.Repositories;

/// <summary>
/// Optimized version of AccountListingRepository with improved query patterns and eager loading
/// </summary>
public class OptimizedAccountListingRepository : BaseRepository<AccountListing>, IAccountListingRepository
{
    public OptimizedAccountListingRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<AccountListing>> GetByCategoryAsync(AccountCategory category)
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Category == category && al.Status == AccountStatus.Active)
            .AsSplitQuery() // Use split queries for better performance with multiple includes
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .OrderByDescending(al => al.IsFeatured)
            .ThenByDescending(al => al.CreatedAt)
            .AsNoTracking() // Use no tracking for read-only queries
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> GetBySellerAsync(Guid sellerId)
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.SellerId == sellerId)
            .AsSplitQuery()
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .OrderByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> GetByStatusAsync(AccountStatus status)
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Status == status)
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .OrderByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> GetByPromoCodeAsync(Guid promoCodeId)
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.PromoCodeId == promoCodeId)
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.PromoCode)
                .ThenInclude(pc => pc!.Influencer)
            .OrderByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> SearchAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetAvailableAsync();
        }

        // Optimized full-text search with proper indexing
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Status == AccountStatus.Active)
            .Where(al => EF.Functions.ToTsVector("english", al.Title + " " + al.Description)
                        .Matches(EF.Functions.WebSearchToTsQuery("english", query)) ||
                        al.Tags.Any(t => !t.IsDeleted && 
                                   EF.Functions.ToTsVector("english", t.Name)
                                   .Matches(EF.Functions.WebSearchToTsQuery("english", query))))
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .OrderByDescending(al => al.IsFeatured)
            .ThenByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .Take(100) // Limit results for performance
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> SearchWithRankingAsync(string query, int limit = 50)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetAvailableAsync();
        }

        // Use compiled query for better performance on repeated searches
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Status == AccountStatus.Active)
            .Where(al => EF.Functions.ToTsVector("english", al.Title + " " + al.Description)
                        .Matches(EF.Functions.WebSearchToTsQuery("english", query)))
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .OrderByDescending(al => al.IsFeatured)
            .ThenByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .Take(limit)
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> SearchByCategoryAsync(string query, AccountCategory category)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return await GetByCategoryAsync(category);
        }

        return await _dbSet
            .Where(al => !al.IsDeleted && 
                        al.Status == AccountStatus.Active && 
                        al.Category == category)
            .Where(al => EF.Functions.ToTsVector("english", al.Title + " " + al.Description)
                        .Matches(EF.Functions.WebSearchToTsQuery("english", query)) ||
                        al.Tags.Any(t => !t.IsDeleted && 
                                   EF.Functions.ToTsVector("english", t.Name)
                                   .Matches(EF.Functions.WebSearchToTsQuery("english", query))))
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .OrderByDescending(al => al.IsFeatured)
            .ThenByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .Take(100)
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> SearchByPriceRangeAsync(string query, decimal? minPrice, decimal? maxPrice)
    {
        var queryable = _dbSet
            .Where(al => !al.IsDeleted && al.Status == AccountStatus.Active);

        // Apply price range filter first (most selective)
        if (minPrice.HasValue)
        {
            queryable = queryable.Where(al => al.Price >= minPrice.Value);
        }
        
        if (maxPrice.HasValue)
        {
            queryable = queryable.Where(al => al.Price <= maxPrice.Value);
        }

        // Apply text search if query is provided
        if (!string.IsNullOrWhiteSpace(query))
        {
            queryable = queryable.Where(al => 
                EF.Functions.ToTsVector("english", al.Title + " " + al.Description)
                .Matches(EF.Functions.WebSearchToTsQuery("english", query)) ||
                al.Tags.Any(t => !t.IsDeleted && 
                           EF.Functions.ToTsVector("english", t.Name)
                           .Matches(EF.Functions.WebSearchToTsQuery("english", query))));
        }

        return await queryable
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .OrderByDescending(al => al.IsFeatured)
            .ThenBy(al => al.Price)
            .ThenByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .Take(100)
            .ToListAsync();
    }

    public async Task<AccountListing?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Id == id)
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
                .ThenInclude(fd => fd!.Items.Where(i => !i.IsDeleted))
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .Include(al => al.PromoCode)
                .ThenInclude(pc => pc!.Influencer)
                    .ThenInclude(i => i.Profile)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<AccountListing>> GetFeaturedAsync()
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.IsFeatured && al.Status == AccountStatus.Active)
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .OrderByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .Take(20) // Limit featured items for performance
            .ToListAsync();
    }

    public async Task<IEnumerable<AccountListing>> GetAvailableAsync()
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Status == AccountStatus.Active)
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .OrderByDescending(al => al.IsFeatured)
            .ThenByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .Take(200) // Limit for performance
            .ToListAsync();
    }

    public override async Task<AccountListing?> GetByIdAsync(Guid id)
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Id == id)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public override async Task<IEnumerable<AccountListing>> GetAllAsync()
    {
        return await _dbSet
            .Where(al => !al.IsDeleted)
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .OrderByDescending(al => al.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<(IEnumerable<AccountListing> Items, int TotalCount)> SearchWithPaginationAsync(
        string? query, 
        AccountCategory? category, 
        decimal? minPrice, 
        decimal? maxPrice, 
        AccountStatus? status,
        bool? isFeatured,
        string sortBy, 
        string sortOrder, 
        int page, 
        int pageSize)
    {
        var queryable = _dbSet.Where(al => !al.IsDeleted);

        // Apply filters in order of selectivity (most selective first)
        if (status.HasValue)
        {
            queryable = queryable.Where(al => al.Status == status.Value);
        }
        else
        {
            queryable = queryable.Where(al => al.Status == AccountStatus.Active);
        }

        if (category.HasValue)
        {
            queryable = queryable.Where(al => al.Category == category.Value);
        }

        if (minPrice.HasValue)
        {
            queryable = queryable.Where(al => al.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            queryable = queryable.Where(al => al.Price <= maxPrice.Value);
        }

        if (isFeatured.HasValue)
        {
            queryable = queryable.Where(al => al.IsFeatured == isFeatured.Value);
        }

        // Apply text search if query is provided
        if (!string.IsNullOrWhiteSpace(query))
        {
            queryable = queryable.Where(al => 
                EF.Functions.ToTsVector("english", al.Title + " " + al.Description)
                .Matches(EF.Functions.WebSearchToTsQuery("english", query)) ||
                al.Tags.Any(t => !t.IsDeleted && 
                           EF.Functions.ToTsVector("english", t.Name)
                           .Matches(EF.Functions.WebSearchToTsQuery("english", query))));
        }

        // Get total count efficiently (without includes)
        var totalCount = await queryable.CountAsync();

        // Apply sorting
        queryable = ApplySorting(queryable, sortBy, sortOrder);

        // Apply pagination and includes
        var items = await queryable
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .Include(al => al.Seller)
                .ThenInclude(s => s.Profile)
            .Include(al => al.EpicData)
            .Include(al => al.FortniteData)
            .Include(al => al.Screenshots.Where(s => !s.IsDeleted))
            .Include(al => al.Tags.Where(t => !t.IsDeleted))
            .AsNoTracking()
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<int> GetTotalCountAsync()
    {
        return await _dbSet
            .Where(al => !al.IsDeleted)
            .CountAsync();
    }

    public async Task<int> GetCountByCategoryAsync(AccountCategory category)
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Category == category)
            .CountAsync();
    }

    public async Task<int> GetCountByStatusAsync(AccountStatus status)
    {
        return await _dbSet
            .Where(al => !al.IsDeleted && al.Status == status)
            .CountAsync();
    }

    private IQueryable<AccountListing> ApplySorting(IQueryable<AccountListing> queryable, string sortBy, string sortOrder)
    {
        var isDescending = sortOrder.ToLower() == "desc";

        return sortBy.ToLower() switch
        {
            "price" => isDescending 
                ? queryable.OrderByDescending(al => al.Price)
                : queryable.OrderBy(al => al.Price),
            "title" => isDescending 
                ? queryable.OrderByDescending(al => al.Title)
                : queryable.OrderBy(al => al.Title),
            "createdat" => isDescending 
                ? queryable.OrderByDescending(al => al.CreatedAt)
                : queryable.OrderBy(al => al.CreatedAt),
            "updatedat" => isDescending 
                ? queryable.OrderByDescending(al => al.UpdatedAt)
                : queryable.OrderBy(al => al.UpdatedAt),
            "relevance" when !string.IsNullOrEmpty(sortBy) => isDescending
                ? queryable.OrderByDescending(al => al.IsFeatured)
                         .ThenByDescending(al => al.CreatedAt)
                : queryable.OrderBy(al => al.IsFeatured)
                         .ThenBy(al => al.CreatedAt),
            _ => queryable.OrderByDescending(al => al.IsFeatured)
                          .ThenByDescending(al => al.CreatedAt)
        };
    }
}