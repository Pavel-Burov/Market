using BCrypt.Net;
using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EpicGamesMarketplace.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly Domain.Common.IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtService _jwtService;
    private readonly JwtSettings _jwtSettings;
    private readonly IApplicationDbContext _context;

    public AuthService(
        IUserRepository userRepository,
        Domain.Common.IRefreshTokenRepository refreshTokenRepository,
        IJwtService jwtService,
        IOptions<JwtSettings> jwtSettings,
        IApplicationDbContext context)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _jwtService = jwtService;
        _jwtSettings = jwtSettings.Value;
        _context = context;
    }

    public async Task<AuthResult> LoginAsync(LoginRequest request)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Invalid email or password"
                };
            }

            // Verify password
            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Invalid email or password"
                };
            }

            // Generate tokens
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Save refresh token to database
            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            return new AuthResult
            {
                Success = true,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                Data = new AuthDataDto
                {
                    User = new AuthUserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        Role = user.Role.ToString()
                    },
                    Permissions = new List<string>(), // TODO: Add real permissions
                    SessionInfo = new SessionInfoDto
                    {
                        LoginTime = DateTime.UtcNow,
                        IpAddress = "", // TODO: Get from request
                        DeviceInfo = ""  // TODO: Get from request
                    }
                }
            };
        }
        catch (Exception ex)
        {
            return new AuthResult
            {
                Success = false,
                Error = "An error occurred during login"
            };
        }
    }

    public async Task<AuthResult> RegisterAsync(RegisterRequest request)
    {
        try
        {
            // Check if user already exists
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "User with this email already exists"
                };
            }

            // Validate password length (requirement 1.4)
            if (request.Password.Length < 8)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Password must be at least 8 characters long"
                };
            }

            // Create new user
            var user = new User
            {
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = UserRole.Buyer, // Default role as per requirement 1.2
                Balance = 0m, // Default balance as per requirement 7.1
                IsInfluencer = false,
                CommissionRate = 0m
            };

            await _userRepository.AddAsync(user);

            // Create default user profile
            var profile = new UserProfile
            {
                UserId = user.Id,
                EmailVerified = false,
                PhoneVerified = false
            };
            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync();

            // Generate tokens
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Save refresh token to database
            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            return new AuthResult
            {
                Success = true,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                Data = new AuthDataDto
                {
                    User = new AuthUserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        Role = user.Role.ToString()
                    },
                    Permissions = new List<string>(), // TODO: Add real permissions
                    SessionInfo = new SessionInfoDto
                    {
                        LoginTime = DateTime.UtcNow,
                        IpAddress = "", // TODO: Get from request
                        DeviceInfo = ""  // TODO: Get from request
                    }
                }
            };
        }
        catch (Exception ex)
        {
            return new AuthResult
            {
                Success = false,
                Error = "An error occurred during registration"
            };
        }
    }

    public async Task<AuthResult> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            // Find refresh token in database
            var tokenEntity = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
            if (tokenEntity == null || tokenEntity.IsRevoked || tokenEntity.ExpiresAt < DateTime.UtcNow)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Invalid or expired refresh token"
                };
            }

            // Get user
            var user = tokenEntity.User;
            if (user == null)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "User not found"
                };
            }

            // Generate new tokens
            var newAccessToken = _jwtService.GenerateAccessToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            // Revoke old refresh token
            tokenEntity.IsRevoked = true;
            tokenEntity.RevokedAt = DateTime.UtcNow;
            await _refreshTokenRepository.UpdateAsync(tokenEntity);

            // Create new refresh token
            var newRefreshTokenEntity = new RefreshToken
            {
                Token = newRefreshToken,
                UserId = user.Id,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays)
            };

            await _refreshTokenRepository.AddAsync(newRefreshTokenEntity);

            return new AuthResult
            {
                Success = true,
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
                Data = new AuthDataDto
                {
                    User = new AuthUserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        Role = user.Role.ToString()
                    },
                    Permissions = new List<string>(), // TODO: Add real permissions
                    SessionInfo = new SessionInfoDto
                    {
                        LoginTime = DateTime.UtcNow,
                        IpAddress = "", // TODO: Get from request
                        DeviceInfo = ""  // TODO: Get from request
                    }
                }
            };
        }
        catch (Exception ex)
        {
            return new AuthResult
            {
                Success = false,
                Error = "An error occurred during token refresh"
            };
        }
    }

    public async Task RevokeTokenAsync(string refreshToken)
    {
        try
        {
            await _refreshTokenRepository.RevokeTokenAsync(refreshToken);
        }
        catch (Exception ex)
        {
            // Log error but don't throw - revoke should be idempotent
        }
    }

    public async Task<AuthResult> ForgotPasswordAsync(ForgotPasswordRequest request)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailAsync(request.Email);
            if (user == null)
            {
                // Return success even if user doesn't exist for security reasons
                return new AuthResult
                {
                    Success = true
                };
            }

            // Generate password reset token
            var resetToken = _jwtService.GeneratePasswordResetToken(user);

            // In a real implementation, you would send an email here
            // For now, we'll just return success
            // TODO: Implement email service and send password reset email

            return new AuthResult
            {
                Success = true
            };
        }
        catch (Exception ex)
        {
            return new AuthResult
            {
                Success = false,
                Error = "An error occurred while processing password reset request"
            };
        }
    }

    public async Task<AuthResult> ResetPasswordAsync(ResetPasswordRequest request)
    {
        try
        {
            // Validate the reset token
            if (!_jwtService.ValidatePasswordResetToken(request.Token, out var userId))
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Invalid or expired reset token"
                };
            }

            // Find user
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.Email != request.Email)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Invalid reset request"
                };
            }

            // Validate new password
            if (request.NewPassword.Length < 8)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Password must be at least 8 characters long"
                };
            }

            // Update password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            await _userRepository.UpdateAsync(user);

            // Revoke all existing refresh tokens for security
            await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id);

            return new AuthResult
            {
                Success = true
            };
        }
        catch (Exception ex)
        {
            return new AuthResult
            {
                Success = false,
                Error = "An error occurred while resetting password"
            };
        }
    }

    public async Task<AuthResult> VerifyEmailAsync(VerifyEmailRequest request)
    {
        try
        {
            // Validate the verification token
            if (!_jwtService.ValidateEmailVerificationToken(request.Token, out var userId))
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Invalid or expired verification token"
                };
            }

            // Find user
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || user.Email != request.Email)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Invalid verification request"
                };
            }

            // Update user profile to mark email as verified
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile != null)
            {
                profile.EmailVerified = true;
                await _context.SaveChangesAsync();
            }

            return new AuthResult
            {
                Success = true
            };
        }
        catch (Exception ex)
        {
            return new AuthResult
            {
                Success = false,
                Error = "An error occurred while verifying email"
            };
        }
    }

    public async Task<AuthResult> ResendEmailVerificationAsync(string email)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailAsync(email);
            if (user == null)
            {
                // Return success even if user doesn't exist for security reasons
                return new AuthResult
                {
                    Success = true
                };
            }

            // Check if email is already verified
            var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.UserId == user.Id);
            if (profile?.EmailVerified == true)
            {
                return new AuthResult
                {
                    Success = false,
                    Error = "Email is already verified"
                };
            }

            // Generate email verification token
            var verificationToken = _jwtService.GenerateEmailVerificationToken(user);

            // In a real implementation, you would send an email here
            // For now, we'll just return success
            // TODO: Implement email service and send verification email

            return new AuthResult
            {
                Success = true
            };
        }
        catch (Exception ex)
        {
            return new AuthResult
            {
                Success = false,
                Error = "An error occurred while resending verification email"
            };
        }
    }
}