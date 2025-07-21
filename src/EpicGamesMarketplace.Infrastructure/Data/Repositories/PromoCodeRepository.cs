using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Data.Repositories;

public class PromoCodeRepository : BaseRepository<PromoCode>, IPromoCodeRepository
{
    public PromoCodeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<PromoCode?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted)
            .Include(pc => pc.Influencer)
            .FirstOrDefaultAsync(pc => pc.Code.ToLower() == code.ToLower());
    }

    public async Task<bool> CodeExistsAsync(string code)
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted)
            .AnyAsync(pc => pc.Code.ToLower() == code.ToLower());
    }

    public async Task<IEnumerable<PromoCode>> GetByInfluencerAsync(Guid influencerId)
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted && pc.InfluencerId == influencerId)
            .Include(pc => pc.Influencer)
            .OrderByDescending(pc => pc.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<PromoCode>> GetActiveAsync()
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted && 
                        pc.IsActive && 
                        (pc.ExpiresAt == null || pc.ExpiresAt > DateTime.UtcNow))
            .Include(pc => pc.Influencer)
            .OrderByDescending(pc => pc.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<PromoCode>> GetExpiredAsync()
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted && 
                        (!pc.IsActive || (pc.ExpiresAt != null && pc.ExpiresAt <= DateTime.UtcNow)))
            .Include(pc => pc.Influencer)
            .OrderByDescending(pc => pc.CreatedAt)
            .ToListAsync();
    }

    public async Task<PromoCode?> GetWithInfluencerAsync(Guid promoCodeId)
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted)
            .Include(pc => pc.Influencer)
            .FirstOrDefaultAsync(pc => pc.Id == promoCodeId);
    }

    public async Task<bool> IsValidAsync(string code)
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted)
            .AnyAsync(pc => pc.Code.ToLower() == code.ToLower() && 
                           pc.IsActive && 
                           (pc.ExpiresAt == null || pc.ExpiresAt > DateTime.UtcNow));
    }

    public override async Task<PromoCode?> GetByIdAsync(Guid id)
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted)
            .FirstOrDefaultAsync(pc => pc.Id == id);
    }

    public override async Task<IEnumerable<PromoCode>> GetAllAsync()
    {
        return await _dbSet
            .Where(pc => !pc.IsDeleted)
            .Include(pc => pc.Influencer)
            .OrderByDescending(pc => pc.CreatedAt)
            .ToListAsync();
    }
}