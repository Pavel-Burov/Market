using EpicGamesMarketplace.Application.Common.Models;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IAuthService
{
    Task<AuthResult> LoginAsync(LoginRequest request);
    Task<AuthResult> RegisterAsync(RegisterRequest request);
    Task<AuthResult> RefreshTokenAsync(string refreshToken);
    Task RevokeTokenAsync(string refreshToken);
    Task<AuthResult> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<AuthResult> ResetPasswordAsync(ResetPasswordRequest request);
    Task<AuthResult> VerifyEmailAsync(VerifyEmailRequest request);
    Task<AuthResult> ResendEmailVerificationAsync(string email);
}