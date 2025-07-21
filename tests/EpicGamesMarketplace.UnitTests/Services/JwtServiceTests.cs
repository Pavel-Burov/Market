using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EpicGamesMarketplace.UnitTests.Services;

[TestClass]
public class JwtServiceTests
{
    private readonly Mock<IOptions<JwtSettings>> _jwtSettingsMock;
    private readonly JwtService _jwtService;
    private readonly JwtSettings _jwtSettings;
    private readonly JwtSecurityTokenHandler _tokenHandler;

    public JwtServiceTests()
    {
        _jwtSettingsMock = new Mock<IOptions<JwtSettings>>();
        _tokenHandler = new JwtSecurityTokenHandler();

        _jwtSettings = new JwtSettings
        {
            SecretKey = "test-secret-key-that-is-long-enough-for-hmac-sha256-algorithm",
            Issuer = "test-issuer",
            Audience = "test-audience",
            AccessTokenExpirationMinutes = 15,
            RefreshTokenExpirationDays = 7
        };

        _jwtSettingsMock.Setup(x => x.Value).Returns(_jwtSettings);

        _jwtService = new JwtService(_jwtSettingsMock.Object);
    }

    [TestMethod]
    public void GenerateAccessToken_ValidUser_ShouldReturnValidToken()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer,
            Balance = 100m,
            IsInfluencer = false
        };

        // Act
        var token = _jwtService.GenerateAccessToken(user);

        // Assert
        Assert.IsNotNull(token);
        Assert.IsTrue(token.Length > 0);

        // Verify token structure
        var jsonToken = _tokenHandler.ReadJwtToken(token);
        Assert.AreEqual(_jwtSettings.Issuer, jsonToken.Issuer);
        Assert.AreEqual(_jwtSettings.Audience, jsonToken.Audiences.First());

        // Verify claims
        var userIdClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        Assert.IsNotNull(userIdClaim);
        Assert.AreEqual(user.Id.ToString(), userIdClaim.Value);

        var emailClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email);
        Assert.IsNotNull(emailClaim);
        Assert.AreEqual(user.Email, emailClaim.Value);

        var roleClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        Assert.IsNotNull(roleClaim);
        Assert.AreEqual(user.Role.ToString(), roleClaim.Value);

        var influencerClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "IsInfluencer");
        Assert.IsNotNull(influencerClaim);
        Assert.AreEqual(user.IsInfluencer.ToString(), influencerClaim.Value);

        var balanceClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "Balance");
        Assert.IsNotNull(balanceClaim);
        Assert.AreEqual(user.Balance.ToString(), balanceClaim.Value);
    }

    [TestMethod]
    public void GenerateRefreshToken_ShouldReturnUniqueTokens()
    {
        // Act
        var token1 = _jwtService.GenerateRefreshToken();
        var token2 = _jwtService.GenerateRefreshToken();

        // Assert
        Assert.IsNotNull(token1);
        Assert.IsNotNull(token2);
        Assert.AreNotEqual(token1, token2);
        Assert.IsTrue(token1.Length > 0);
        Assert.IsTrue(token2.Length > 0);
    }

    [TestMethod]
    public void ValidateToken_ValidToken_ShouldReturnTrue()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer,
            Balance = 100m,
            IsInfluencer = false
        };

        var token = _jwtService.GenerateAccessToken(user);

        // Act
        var isValid = _jwtService.ValidateToken(token);

        // Assert
        Assert.IsTrue(isValid);
    }

    [TestMethod]
    public void ValidateToken_InvalidToken_ShouldReturnFalse()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var isValid = _jwtService.ValidateToken(invalidToken);

        // Assert
        Assert.IsFalse(isValid);
    }

    [TestMethod]
    public void ValidateToken_ExpiredToken_ShouldReturnFalse()
    {
        // Arrange - Create a token with very short expiration
        var shortExpirationSettings = new JwtSettings
        {
            SecretKey = _jwtSettings.SecretKey,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            AccessTokenExpirationMinutes = -1 // Expired immediately
        };

        var shortExpirationMock = new Mock<IOptions<JwtSettings>>();
        shortExpirationMock.Setup(x => x.Value).Returns(shortExpirationSettings);
        var shortExpirationService = new JwtService(shortExpirationMock.Object);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer,
            Balance = 100m,
            IsInfluencer = false
        };

        var expiredToken = shortExpirationService.GenerateAccessToken(user);

        // Act
        var isValid = _jwtService.ValidateToken(expiredToken);

        // Assert
        Assert.IsFalse(isValid);
    }

    [TestMethod]
    public void GetUserIdFromToken_ValidToken_ShouldReturnUserId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@example.com",
            Role = UserRole.Buyer,
            Balance = 100m,
            IsInfluencer = false
        };

        var token = _jwtService.GenerateAccessToken(user);

        // Act
        var extractedUserId = _jwtService.GetUserIdFromToken(token);

        // Assert
        Assert.IsNotNull(extractedUserId);
        Assert.AreEqual(userId, extractedUserId.Value);
    }

    [TestMethod]
    public void GetUserIdFromToken_InvalidToken_ShouldReturnNull()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var extractedUserId = _jwtService.GetUserIdFromToken(invalidToken);

        // Assert
        Assert.IsNull(extractedUserId);
    }

    [TestMethod]
    public void GetEmailFromToken_ValidToken_ShouldReturnEmail()
    {
        // Arrange
        var email = "test@example.com";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Role = UserRole.Buyer,
            Balance = 100m,
            IsInfluencer = false
        };

        var token = _jwtService.GenerateAccessToken(user);

        // Act
        var extractedEmail = _jwtService.GetEmailFromToken(token);

        // Assert
        Assert.IsNotNull(extractedEmail);
        Assert.AreEqual(email, extractedEmail);
    }

    [TestMethod]
    public void GetRoleFromToken_ValidToken_ShouldReturnRole()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Seller,
            Balance = 100m,
            IsInfluencer = true
        };

        var token = _jwtService.GenerateAccessToken(user);

        // Act
        var extractedRole = _jwtService.GetRoleFromToken(token);

        // Assert
        Assert.IsNotNull(extractedRole);
        Assert.AreEqual("Seller", extractedRole);
    }

    [TestMethod]
    public void IsTokenExpired_ValidToken_ShouldReturnFalse()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer,
            Balance = 100m,
            IsInfluencer = false
        };

        var token = _jwtService.GenerateAccessToken(user);

        // Act
        var isExpired = _jwtService.IsTokenExpired(token);

        // Assert
        Assert.IsFalse(isExpired);
    }

    [TestMethod]
    public void IsTokenExpired_ExpiredToken_ShouldReturnTrue()
    {
        // Arrange - Create a token with very short expiration
        var shortExpirationSettings = new JwtSettings
        {
            SecretKey = _jwtSettings.SecretKey,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            AccessTokenExpirationMinutes = -1 // Expired immediately
        };

        var shortExpirationMock = new Mock<IOptions<JwtSettings>>();
        shortExpirationMock.Setup(x => x.Value).Returns(shortExpirationSettings);
        var shortExpirationService = new JwtService(shortExpirationMock.Object);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer,
            Balance = 100m,
            IsInfluencer = false
        };

        var expiredToken = shortExpirationService.GenerateAccessToken(user);

        // Act
        var isExpired = _jwtService.IsTokenExpired(expiredToken);

        // Assert
        Assert.IsTrue(isExpired);
    }

    [TestMethod]
    public void GeneratePasswordResetToken_ValidUser_ShouldReturnValidToken()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer
        };

        // Act
        var token = _jwtService.GeneratePasswordResetToken(user);

        // Assert
        Assert.IsNotNull(token);
        Assert.IsTrue(token.Length > 0);

        // Verify token structure
        var jsonToken = _tokenHandler.ReadJwtToken(token);
        Assert.AreEqual(_jwtSettings.Issuer, jsonToken.Issuer);

        // Verify claims
        var userIdClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        Assert.IsNotNull(userIdClaim);
        Assert.AreEqual(user.Id.ToString(), userIdClaim.Value);

        var tokenTypeClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "TokenType");
        Assert.IsNotNull(tokenTypeClaim);
        Assert.AreEqual("PasswordReset", tokenTypeClaim.Value);
    }

    [TestMethod]
    public void ValidatePasswordResetToken_ValidToken_ShouldReturnTrueAndUserId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@example.com",
            Role = UserRole.Buyer
        };

        var token = _jwtService.GeneratePasswordResetToken(user);

        // Act
        var isValid = _jwtService.ValidatePasswordResetToken(token, out var extractedUserId);

        // Assert
        Assert.IsTrue(isValid);
        Assert.AreEqual(userId, extractedUserId);
    }

    [TestMethod]
    public void ValidatePasswordResetToken_InvalidToken_ShouldReturnFalse()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var isValid = _jwtService.ValidatePasswordResetToken(invalidToken, out var userId);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual(Guid.Empty, userId);
    }

    [TestMethod]
    public void ValidatePasswordResetToken_WrongTokenType_ShouldReturnFalse()
    {
        // Arrange - Use regular access token instead of password reset token
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer,
            Balance = 100m,
            IsInfluencer = false
        };

        var accessToken = _jwtService.GenerateAccessToken(user);

        // Act
        var isValid = _jwtService.ValidatePasswordResetToken(accessToken, out var userId);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual(Guid.Empty, userId);
    }

    [TestMethod]
    public void GenerateEmailVerificationToken_ValidUser_ShouldReturnValidToken()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer
        };

        // Act
        var token = _jwtService.GenerateEmailVerificationToken(user);

        // Assert
        Assert.IsNotNull(token);
        Assert.IsTrue(token.Length > 0);

        // Verify token structure
        var jsonToken = _tokenHandler.ReadJwtToken(token);
        Assert.AreEqual(_jwtSettings.Issuer, jsonToken.Issuer);

        // Verify claims
        var tokenTypeClaim = jsonToken.Claims.FirstOrDefault(c => c.Type == "TokenType");
        Assert.IsNotNull(tokenTypeClaim);
        Assert.AreEqual("EmailVerification", tokenTypeClaim.Value);
    }

    [TestMethod]
    public void ValidateEmailVerificationToken_ValidToken_ShouldReturnTrueAndUserId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@example.com",
            Role = UserRole.Buyer
        };

        var token = _jwtService.GenerateEmailVerificationToken(user);

        // Act
        var isValid = _jwtService.ValidateEmailVerificationToken(token, out var extractedUserId);

        // Assert
        Assert.IsTrue(isValid);
        Assert.AreEqual(userId, extractedUserId);
    }

    [TestMethod]
    public void ValidateEmailVerificationToken_WrongTokenType_ShouldReturnFalse()
    {
        // Arrange - Use password reset token instead of email verification token
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Role = UserRole.Buyer
        };

        var passwordResetToken = _jwtService.GeneratePasswordResetToken(user);

        // Act
        var isValid = _jwtService.ValidateEmailVerificationToken(passwordResetToken, out var userId);

        // Assert
        Assert.IsFalse(isValid);
        Assert.AreEqual(Guid.Empty, userId);
    }
}