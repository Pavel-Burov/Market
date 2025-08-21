using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EpicGamesMarketplace.UnitTests.Services;

[TestClass]
public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<Domain.Common.IRefreshTokenRepository> _refreshTokenRepositoryMock;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly Mock<IApplicationDbContext> _contextMock;
    private readonly Mock<IOptions<JwtSettings>> _jwtSettingsMock;
    private readonly Mock<DbSet<UserProfile>> _userProfilesDbSetMock;
    private readonly AuthService _authService;
    private readonly JwtSettings _jwtSettings;

    public AuthServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _refreshTokenRepositoryMock = new Mock<Domain.Common.IRefreshTokenRepository>();
        _jwtServiceMock = new Mock<IJwtService>();
        _contextMock = new Mock<IApplicationDbContext>();
        _jwtSettingsMock = new Mock<IOptions<JwtSettings>>();
        _userProfilesDbSetMock = new Mock<DbSet<UserProfile>>();

        _jwtSettings = new JwtSettings
        {
            SecretKey = "test-secret-key-that-is-long-enough-for-hmac-sha256",
            Issuer = "test-issuer",
            Audience = "test-audience",
            AccessTokenExpirationMinutes = 15,
            RefreshTokenExpirationDays = 7
        };

        _jwtSettingsMock.Setup(x => x.Value).Returns(_jwtSettings);
        _contextMock.Setup(c => c.UserProfiles).Returns(_userProfilesDbSetMock.Object);

        _authService = new AuthService(
            _userRepositoryMock.Object,
            _refreshTokenRepositoryMock.Object,
            _jwtServiceMock.Object,
            _jwtSettingsMock.Object,
            _contextMock.Object);
    }

    [TestMethod]
    public async Task RegisterAsync_ValidRequest_ShouldCreateUserWithBuyerRole()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        _userRepositoryMock.Setup(r => r.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User user) => user);

        _jwtServiceMock.Setup(j => j.GenerateAccessToken(It.IsAny<User>()))
            .Returns("access-token");

        _jwtServiceMock.Setup(j => j.GenerateRefreshToken())
            .Returns("refresh-token");

        _refreshTokenRepositoryMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>()))
            .ReturnsAsync((RefreshToken token) => token);

        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual("access-token", result.AccessToken);
        Assert.AreEqual("refresh-token", result.RefreshToken);
        Assert.IsNotNull(result.Data?.User.Id);

        // Verify user was created with correct properties (Requirements 1.1, 1.2, 7.1)
        _userRepositoryMock.Verify(r => r.AddAsync(It.Is<User>(u => 
            u.Email == request.Email &&
            u.Role == UserRole.Buyer &&
            u.Balance == 0m &&
            u.IsInfluencer == false &&
            u.CommissionRate == 0m)), Times.Once);

        _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>()), Times.Once);
    }

    [TestMethod]
    public async Task RegisterAsync_ExistingEmail_ShouldReturnError()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "existing@example.com",
            Password = "password123"
        };

        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = "existing-hash"
        };

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync(existingUser);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert (Requirement 1.3)
        Assert.IsFalse(result.Success);
        Assert.AreEqual("User with this email already exists", result.Error);

        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task RegisterAsync_ShortPassword_ShouldReturnError()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Password = "short" // Less than 8 characters
        };

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert (Requirement 1.4)
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Password must be at least 8 characters long", result.Error);

        _userRepositoryMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task LoginAsync_ValidCredentials_ShouldReturnTokens()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "password123"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Buyer
        };

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        _jwtServiceMock.Setup(j => j.GenerateAccessToken(user))
            .Returns("access-token");

        _jwtServiceMock.Setup(j => j.GenerateRefreshToken())
            .Returns("refresh-token");

        _refreshTokenRepositoryMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>()))
            .ReturnsAsync((RefreshToken token) => token);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert (Requirement 2.1)
        Assert.IsTrue(result.Success);
        Assert.AreEqual("access-token", result.AccessToken);
        Assert.AreEqual("refresh-token", result.RefreshToken);
        Assert.AreEqual(user.Id, result.Data?.User.Id);

        _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>()), Times.Once);
    }

    [TestMethod]
    public async Task LoginAsync_InvalidEmail_ShouldReturnError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "password123"
        };

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert (Requirement 2.2)
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Invalid email or password", result.Error);

        _jwtServiceMock.Verify(j => j.GenerateAccessToken(It.IsAny<User>()), Times.Never);
        _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>()), Times.Never);
    }

    [TestMethod]
    public async Task LoginAsync_InvalidPassword_ShouldReturnError()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "wrongpassword"
        };

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("correctpassword"),
            Role = UserRole.Buyer
        };

        _userRepositoryMock.Setup(r => r.GetByEmailAsync(request.Email))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert (Requirement 2.2)
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Invalid email or password", result.Error);

        _jwtServiceMock.Verify(j => j.GenerateAccessToken(It.IsAny<User>()), Times.Never);
        _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>()), Times.Never);
    }

    [TestMethod]
    public async Task RefreshTokenAsync_ValidToken_ShouldReturnNewTokens()
    {
        // Arrange
        var refreshToken = "valid-refresh-token";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer
        };

        var tokenEntity = new RefreshToken
        {
            Token = refreshToken,
            UserId = user.Id,
            User = user,
            ExpiresAt = DateTime.UtcNow.AddDays(1),
            IsRevoked = false
        };

        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync(refreshToken))
            .ReturnsAsync(tokenEntity);

        _jwtServiceMock.Setup(j => j.GenerateAccessToken(user))
            .Returns("new-access-token");

        _jwtServiceMock.Setup(j => j.GenerateRefreshToken())
            .Returns("new-refresh-token");

        _refreshTokenRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<RefreshToken>()))
            .Returns(Task.CompletedTask);

        _refreshTokenRepositoryMock.Setup(r => r.AddAsync(It.IsAny<RefreshToken>()))
            .ReturnsAsync((RefreshToken token) => token);

        // Act
        var result = await _authService.RefreshTokenAsync(refreshToken);

        // Assert (Requirement 2.3)
        Assert.IsTrue(result.Success);
        Assert.AreEqual("new-access-token", result.AccessToken);
        Assert.AreEqual("new-refresh-token", result.RefreshToken);
        Assert.AreEqual(user.Id, result.Data?.User.Id);

        // Verify old token was revoked
        _refreshTokenRepositoryMock.Verify(r => r.UpdateAsync(It.Is<RefreshToken>(t => 
            t.IsRevoked == true && t.RevokedAt.HasValue)), Times.Once);

        // Verify new token was created
        _refreshTokenRepositoryMock.Verify(r => r.AddAsync(It.IsAny<RefreshToken>()), Times.Once);
    }

    [TestMethod]
    public async Task RefreshTokenAsync_ExpiredToken_ShouldReturnError()
    {
        // Arrange
        var refreshToken = "expired-refresh-token";
        var tokenEntity = new RefreshToken
        {
            Token = refreshToken,
            UserId = Guid.NewGuid(),
            ExpiresAt = DateTime.UtcNow.AddDays(-1), // Expired
            IsRevoked = false
        };

        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync(refreshToken))
            .ReturnsAsync(tokenEntity);

        // Act
        var result = await _authService.RefreshTokenAsync(refreshToken);

        // Assert (Requirement 2.3)
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Invalid or expired refresh token", result.Error);

        _jwtServiceMock.Verify(j => j.GenerateAccessToken(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task RefreshTokenAsync_RevokedToken_ShouldReturnError()
    {
        // Arrange
        var refreshToken = "revoked-refresh-token";
        var tokenEntity = new RefreshToken
        {
            Token = refreshToken,
            UserId = Guid.NewGuid(),
            ExpiresAt = DateTime.UtcNow.AddDays(1),
            IsRevoked = true // Already revoked
        };

        _refreshTokenRepositoryMock.Setup(r => r.GetByTokenAsync(refreshToken))
            .ReturnsAsync(tokenEntity);

        // Act
        var result = await _authService.RefreshTokenAsync(refreshToken);

        // Assert (Requirement 2.3)
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Invalid or expired refresh token", result.Error);

        _jwtServiceMock.Verify(j => j.GenerateAccessToken(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task RevokeTokenAsync_ValidToken_ShouldRevokeToken()
    {
        // Arrange
        var refreshToken = "token-to-revoke";

        _refreshTokenRepositoryMock.Setup(r => r.RevokeTokenAsync(refreshToken))
            .Returns(Task.CompletedTask);

        // Act
        await _authService.RevokeTokenAsync(refreshToken);

        // Assert (Requirement 2.4)
        _refreshTokenRepositoryMock.Verify(r => r.RevokeTokenAsync(refreshToken), Times.Once);
    }

    [TestMethod]
    public async Task ResetPasswordAsync_ValidToken_ShouldUpdatePassword()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new ResetPasswordRequest
        {
            Token = "valid-reset-token",
            Email = "test@example.com",
            NewPassword = "newpassword123"
        };

        var user = new User
        {
            Id = userId,
            Email = request.Email,
            PasswordHash = "old-hash"
        };

        _jwtServiceMock.Setup(j => j.ValidatePasswordResetToken(request.Token, out userId))
            .Returns(true);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>()))
            .Returns(Task.CompletedTask);

        _refreshTokenRepositoryMock.Setup(r => r.RevokeAllUserTokensAsync(userId))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.ResetPasswordAsync(request);

        // Assert
        Assert.IsTrue(result.Success);

        // Verify password was updated
        _userRepositoryMock.Verify(r => r.UpdateAsync(It.Is<User>(u => 
            u.PasswordHash != "old-hash")), Times.Once);

        // Verify all refresh tokens were revoked for security
        _refreshTokenRepositoryMock.Verify(r => r.RevokeAllUserTokensAsync(userId), Times.Once);
    }

    [TestMethod]
    public async Task ResetPasswordAsync_ShortPassword_ShouldReturnError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new ResetPasswordRequest
        {
            Token = "valid-reset-token",
            Email = "test@example.com",
            NewPassword = "short" // Less than 8 characters
        };

        var user = new User
        {
            Id = userId,
            Email = request.Email,
            PasswordHash = "old-hash"
        };

        _jwtServiceMock.Setup(j => j.ValidatePasswordResetToken(request.Token, out userId))
            .Returns(true);

        _userRepositoryMock.Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(user);

        // Act
        var result = await _authService.ResetPasswordAsync(request);

        // Assert (Requirement 1.4)
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Password must be at least 8 characters long", result.Error);

        _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
    }
}