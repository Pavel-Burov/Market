using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Common;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<IEnumerable<User>> GetByRoleAsync(UserRole role);
    Task<IEnumerable<User>> GetInfluencersAsync();
    Task<User?> GetWithPromoCodesAsync(Guid userId);
    Task<User?> GetWithTrackedDomainsAsync(Guid userId);
}