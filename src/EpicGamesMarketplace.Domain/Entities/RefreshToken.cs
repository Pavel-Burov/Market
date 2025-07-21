using EpicGamesMarketplace.Domain.Common;

namespace EpicGamesMarketplace.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; } = false;
    public DateTime? RevokedAt { get; set; }
    
    // Navigation property
    public virtual User User { get; set; } = null!;
}