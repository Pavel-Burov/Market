using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;

/// <summary>
/// Helper class for efficient pagination of large datasets
/// </summary>
public static class PaginationHelper
{
    /// <summary>
    /// Applies pagination to a queryable with efficient counting
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <param name="queryable">The queryable to paginate</param>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <returns>Tuple containing the paginated items and total count</returns>
    public static async Task<(IEnumerable<T> Items, int TotalCount)> PaginateAsync<T>(
        this IQueryable<T> queryable, 
        int page, 
        int pageSize) where T : class
    {
        // Validate parameters
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100; // Limit max page size for performance

        // Get total count efficiently (without includes)
        var totalCount = await queryable.CountAsync();

        // Calculate skip amount
        var skip = (page - 1) * pageSize;

        // Get paginated items
        var items = await queryable
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <summary>
    /// Applies pagination with cursor-based approach for better performance on large datasets
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    /// <typeparam name="TKey">Key type for cursor</typeparam>
    /// <param name="queryable">The queryable to paginate</param>
    /// <param name="keySelector">Function to select the cursor key</param>
    /// <param name="cursor">The cursor value to start from (null for first page)</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="ascending">Whether to sort in ascending order</param>
    /// <returns>Paginated items with next cursor</returns>
    public static async Task<(IEnumerable<T> Items, TKey? NextCursor, bool HasMore)> PaginateWithCursorAsync<T, TKey>(
        this IQueryable<T> queryable,
        Func<T, TKey> keySelector,
        TKey? cursor,
        int pageSize,
        bool ascending = true) where T : class where TKey : IComparable<TKey>
    {
        // Validate parameters
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        // Apply cursor filter if provided
        if (cursor != null)
        {
            if (ascending)
            {
                queryable = queryable.Where(x => keySelector(x).CompareTo(cursor) > 0);
            }
            else
            {
                queryable = queryable.Where(x => keySelector(x).CompareTo(cursor) < 0);
            }
        }

        // Get one extra item to check if there are more pages
        var items = await queryable
            .Take(pageSize + 1)
            .ToListAsync();

        var hasMore = items.Count > pageSize;
        if (hasMore)
        {
            items = items.Take(pageSize).ToList();
        }

        var nextCursor = items.Any() ? keySelector(items.Last()) : default(TKey);

        return (items, nextCursor, hasMore);
    }

    /// <summary>
    /// Creates a paginated result with metadata
    /// </summary>
    /// <typeparam name="T">Item type</typeparam>
    /// <param name="items">The items for current page</param>
    /// <param name="totalCount">Total number of items</param>
    /// <param name="page">Current page number</param>
    /// <param name="pageSize">Page size</param>
    /// <returns>Paginated result with metadata</returns>
    public static PaginatedResult<T> CreatePaginatedResult<T>(
        IEnumerable<T> items,
        int totalCount,
        int page,
        int pageSize)
    {
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        
        return new PaginatedResult<T>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            HasPreviousPage = page > 1,
            HasNextPage = page < totalPages
        };
    }
}

/// <summary>
/// Represents a paginated result with metadata
/// </summary>
/// <typeparam name="T">Item type</typeparam>
public class PaginatedResult<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public bool HasPreviousPage { get; set; }
    public bool HasNextPage { get; set; }
}