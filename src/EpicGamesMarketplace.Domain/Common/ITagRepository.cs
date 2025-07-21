using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Domain.Common;

public interface ITagRepository : IRepository<Tag>
{
    Task<Tag?> GetByNameAsync(string name);
    Task<IEnumerable<Tag>> GetByNamesAsync(IEnumerable<string> names);
    Task<IEnumerable<Tag>> GetPopularTagsAsync(int limit = 20);
}