using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.Repositories;

public class TagRepository : BaseRepository<Tag>, ITagRepository
{
    public TagRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Tag?> GetByNameAsync(string name)
    {
        return await _dbSet
            .Where(t => !t.IsDeleted)
            .FirstOrDefaultAsync(t => t.Name.ToLower() == name.ToLower());
    }

    public async Task<IEnumerable<Tag>> GetByNamesAsync(IEnumerable<string> names)
    {
        var lowerNames = names.Select(n => n.ToLower()).ToList();
        return await _dbSet
            .Where(t => !t.IsDeleted && lowerNames.Contains(t.Name.ToLower()))
            .ToListAsync();
    }

    public async Task<IEnumerable<Tag>> GetPopularTagsAsync(int limit = 20)
    {
        return await _dbSet
            .Where(t => !t.IsDeleted)
            .Include(t => t.AccountListings)
            .OrderByDescending(t => t.AccountListings.Count)
            .Take(limit)
            .ToListAsync();
    }
}