using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Data.QueryOptimization;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.Email == email)
            .Include(u => u.Profile)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.Email == email)
            .AsNoTracking()
            .AnyAsync();
    }

    public async Task<IEnumerable<User>> GetByRoleAsync(UserRole role)
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.Role == role)
            .Include(u => u.Profile)
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> GetInfluencersAsync()
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.IsInfluencer)
            .Include(u => u.Profile)
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .ToListAsync();
    }

    public async Task<User?> GetWithPromoCodesAsync(Guid userId)
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.Id == userId)
            .AsSplitQuery()
            .Include(u => u.Profile)
            .Include(u => u.PromoCodes.Where(pc => !pc.IsDeleted))
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<User?> GetWithTrackedDomainsAsync(Guid userId)
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.Id == userId)
            .AsSplitQuery()
            .Include(u => u.Profile)
            .Include(u => u.TrackedDomains.Where(td => !td.IsDeleted))
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public override async Task<User?> GetByIdAsync(Guid id)
    {
        return await _dbSet
            .Where(u => !u.IsDeleted && u.Id == id)
            .Include(u => u.Profile)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public override async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _dbSet
            .Where(u => !u.IsDeleted)
            .Include(u => u.Profile)
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .ToListAsync();
    }

    public async Task<(IEnumerable<User> Items, int TotalCount)> GetUsersPaginatedAsync(
        UserRole? role, 
        bool? isInfluencer, 
        string? searchTerm,
        int page, 
        int pageSize)
    {
        var queryable = _dbSet.Where(u => !u.IsDeleted);

        // Apply filters
        if (role.HasValue)
        {
            queryable = queryable.Where(u => u.Role == role.Value);
        }

        if (isInfluencer.HasValue)
        {
            queryable = queryable.Where(u => u.IsInfluencer == isInfluencer.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            queryable = queryable.Where(u => 
                u.Email.Contains(searchTerm) ||
                (u.Profile != null && 
                 (u.Profile.FirstName.Contains(searchTerm) || 
                  u.Profile.LastName.Contains(searchTerm))));
        }

        // Use pagination helper for efficient pagination
        return await queryable
            .Include(u => u.Profile)
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .PaginateAsync(page, pageSize);
    }

    public async Task<(IEnumerable<User> Items, int TotalCount)> GetInfluencersPaginatedAsync(
        string? searchTerm,
        int page, 
        int pageSize)
    {
        var queryable = _dbSet
            .Where(u => !u.IsDeleted && u.IsInfluencer);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            queryable = queryable.Where(u => 
                u.Email.Contains(searchTerm) ||
                (u.Profile != null && 
                 (u.Profile.FirstName.Contains(searchTerm) || 
                  u.Profile.LastName.Contains(searchTerm))));
        }

        return await queryable
            .AsSplitQuery()
            .Include(u => u.Profile)
            .Include(u => u.PromoCodes.Where(pc => !pc.IsDeleted))
            .Include(u => u.TrackedDomains.Where(td => !td.IsDeleted))
            .AsNoTracking()
            .OrderBy(u => u.Email)
            .PaginateAsync(page, pageSize);
    }
}