using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Domain.Common;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetByUserIdAsync(Guid userId);
    Task RevokeAllUserTokensAsync(Guid userId);
    Task RevokeTokenAsync(string token);
    Task CleanupExpiredTokensAsync();
}