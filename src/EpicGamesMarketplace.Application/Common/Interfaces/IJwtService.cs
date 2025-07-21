using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    bool ValidateToken(string token);
    Guid? GetUserIdFromToken(string token);
    string? GetEmailFromToken(string token);
    string? GetRoleFromToken(string token);
    bool IsTokenExpired(string token);
    
    // Password reset and email verification tokens
    string GeneratePasswordResetToken(User user);
    bool ValidatePasswordResetToken(string token, out Guid userId);
    string GenerateEmailVerificationToken(User user);
    bool ValidateEmailVerificationToken(string token, out Guid userId);
}