using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Domain.Common;

public interface IPromoCodeRepository : IRepository<PromoCode>
{
    Task<PromoCode?> GetByCodeAsync(string code);
    Task<bool> CodeExistsAsync(string code);
    Task<IEnumerable<PromoCode>> GetByInfluencerAsync(Guid influencerId);
    Task<IEnumerable<PromoCode>> GetActiveAsync();
    Task<IEnumerable<PromoCode>> GetExpiredAsync();
    Task<PromoCode?> GetWithInfluencerAsync(Guid promoCodeId);
    Task<bool> IsValidAsync(string code);
}