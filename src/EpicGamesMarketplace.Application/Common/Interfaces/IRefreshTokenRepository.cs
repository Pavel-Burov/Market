using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetByUserIdAsync(Guid userId);
    Task RevokeAllUserTokensAsync(Guid userId);
    Task RevokeTokenAsync(string token);
    Task CleanupExpiredTokensAsync();
}