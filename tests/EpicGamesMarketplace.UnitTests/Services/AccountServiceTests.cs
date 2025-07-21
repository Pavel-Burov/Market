using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Services;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EpicGamesMarketplace.UnitTests.Services;

[TestClass]
public class AccountServiceTests
{
    private readonly Mock<IAccountListingRepository> _accountListingRepositoryMock;
    private readonly Mock<IPromoCodeRepository> _promoCodeRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ITagRepository> _tagRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ILogger<AccountService>> _loggerMock;
    private readonly AccountService _accountService;

    public AccountServiceTests()
    {
        _accountListingRepositoryMock = new Mock<IAccountListingRepository>();
        _promoCodeRepositoryMock = new Mock<IPromoCodeRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _tagRepositoryMock = new Mock<ITagRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<AccountService>>();

        _accountService = new AccountService(
            _accountListingRepositoryMock.Object,
            _promoCodeRepositoryMock.Object,
            _userRepositoryMock.Object,
            _tagRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object);
    }

    [TestMethod]
    public async Task CreateListingAsync_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var seller = new User
        {
            Id = sellerId,
            Email = "seller@test.com",
            Role = UserRole.Seller
        };

        var request = new CreateAccountListingRequest
        {
            SellerId = sellerId,
            Title = "Test Account",
            Description = "Test Description",
            Email = "account@test.com",
            Password = "password123",
            Price = 100m,
            CategoryId = (int)AccountCategory.Fortnite,
            AccountId = "test-account-id"
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(sellerId))
            .ReturnsAsync(seller);

        _accountListingRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AccountListing>()))
            .ReturnsAsync((AccountListing listing) => listing);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _accountService.CreateListingAsync(request);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.ListingId);
        Assert.AreEqual("Account listing created successfully", result.Message);
        Assert.AreEqual("Pending", result.Status);

        _accountListingRepositoryMock.Verify(r => r.AddAsync(It.IsAny<AccountListing>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [TestMethod]
    public async Task SearchWithPaginationAsync_ValidRequest_ReturnsPagedResults()
    {
        // Arrange
        var listings = new List<AccountListing>
        {
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Account 1",
                Price = 100m,
                Status = AccountStatus.Active,
                SellerId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Account 2",
                Price = 150m,
                Status = AccountStatus.Active,
                SellerId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow.AddHours(-1),
                UpdatedAt = DateTime.UtcNow.AddHours(-1)
            }
        };

        var searchRequest = new SearchRequest
        {
            Query = "account",
            Page = 1,
            PageSize = 10,
            SortBy = "Price",
            SortOrder = "asc"
        };

        _accountListingRepositoryMock.Setup(r => r.SearchWithPaginationAsync(
            searchRequest.Query,
            searchRequest.Category,
            searchRequest.MinPrice,
            searchRequest.MaxPrice,
            searchRequest.Status,
            searchRequest.IsFeatured,
            searchRequest.SortBy,
            searchRequest.SortOrder,
            searchRequest.Page,
            searchRequest.PageSize))
            .ReturnsAsync((listings, 25)); // 25 total results

        // Act
        var result = await _accountService.SearchWithPaginationAsync(searchRequest);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Items.Count());
        Assert.AreEqual(25, result.TotalCount);
        Assert.AreEqual(1, result.Page);
        Assert.AreEqual(10, result.PageSize);
        Assert.AreEqual(3, result.TotalPages); // 25 / 10 = 3 pages
        Assert.IsTrue(result.HasNextPage);
        Assert.IsFalse(result.HasPreviousPage);

        _accountListingRepositoryMock.Verify(r => r.SearchWithPaginationAsync(
            It.IsAny<string>(),
            It.IsAny<AccountCategory?>(),
            It.IsAny<decimal?>(),
            It.IsAny<decimal?>(),
            It.IsAny<AccountStatus?>(),
            It.IsAny<bool?>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<int>()), Times.Once);
    }

    [TestMethod]
    public async Task SearchByCategoryAsync_ValidQuery_ReturnsFilteredResults()
    {
        // Arrange
        var query = "rare skins";
        var category = AccountCategory.Fortnite;
        var listings = new List<AccountListing>
        {
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Fortnite Account with Rare Skins",
                Category = AccountCategory.Fortnite,
                Status = AccountStatus.Active,
                SellerId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        };

        _accountListingRepositoryMock.Setup(r => r.SearchByCategoryAsync(query, category))
            .ReturnsAsync(listings);

        // Act
        var result = await _accountService.SearchByCategoryAsync(query, category);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count());
        Assert.AreEqual("Fortnite Account with Rare Skins", result.First().Title);
        Assert.AreEqual(AccountCategory.Fortnite, result.First().Category);

        _accountListingRepositoryMock.Verify(r => r.SearchByCategoryAsync(query, category), Times.Once);
    }

    [TestMethod]
    public async Task GetFeaturedAsync_ReturnsOnlyFeaturedListings()
    {
        // Arrange
        var listings = new List<AccountListing>
        {
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Featured Account 1",
                IsFeatured = true,
                Status = AccountStatus.Active,
                SellerId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = "Featured Account 2",
                IsFeatured = true,
                Status = AccountStatus.Active,
                SellerId = Guid.NewGuid(),
                CreatedAt = DateTime.UtcNow.AddHours(-1),
                UpdatedAt = DateTime.UtcNow.AddHours(-1)
            }
        };

        _accountListingRepositoryMock.Setup(r => r.GetFeaturedAsync())
            .ReturnsAsync(listings);

        // Act
        var result = await _accountService.GetFeaturedAsync();

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(2, result.Count());
        Assert.IsTrue(result.All(r => r.IsFeatured));

        _accountListingRepositoryMock.Verify(r => r.GetFeaturedAsync(), Times.Once);
    }

    [TestMethod]
    public async Task CreateListingAsync_WithValidPromoCode_ShouldLinkPromoCodeAndIncrementUsage()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var influencerId = Guid.NewGuid();
        var seller = new User
        {
            Id = sellerId,
            Email = "seller@test.com",
            Role = UserRole.Seller
        };

        var promoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "INFLUENCER123",
            InfluencerId = influencerId,
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            UsageCount = 5
        };

        var request = new CreateAccountListingRequest
        {
            SellerId = sellerId,
            Title = "Test Account with Promo",
            Description = "Test Description",
            Email = "account@test.com",
            Password = "password123",
            Price = 100m,
            CategoryId = (int)AccountCategory.Fortnite,
            AccountId = "test-account-id",
            PromoCode = "INFLUENCER123"
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(sellerId))
            .ReturnsAsync(seller);

        _promoCodeRepositoryMock.Setup(r => r.GetByCodeAsync("INFLUENCER123"))
            .ReturnsAsync(promoCode);

        _accountListingRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AccountListing>()))
            .ReturnsAsync((AccountListing listing) => listing);

        _promoCodeRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<PromoCode>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _accountService.CreateListingAsync(request);

        // Assert (Requirements 5.1, 8.1)
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.ListingId);

        // Verify promo code was linked
        _accountListingRepositoryMock.Verify(r => r.AddAsync(It.Is<AccountListing>(al => 
            al.PromoCodeId == promoCode.Id)), Times.Once);

        // Verify promo code usage count was incremented
        Assert.AreEqual(6, promoCode.UsageCount);
        _promoCodeRepositoryMock.Verify(r => r.UpdateAsync(promoCode), Times.Once);
    }

    [TestMethod]
    public async Task CreateListingAsync_WithInvalidPromoCode_ShouldContinueWithoutPromoCode()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var seller = new User
        {
            Id = sellerId,
            Email = "seller@test.com",
            Role = UserRole.Seller
        };

        var request = new CreateAccountListingRequest
        {
            SellerId = sellerId,
            Title = "Test Account",
            Description = "Test Description",
            Email = "account@test.com",
            Password = "password123",
            Price = 100m,
            CategoryId = (int)AccountCategory.Fortnite,
            AccountId = "test-account-id",
            PromoCode = "INVALID123"
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(sellerId))
            .ReturnsAsync(seller);

        _promoCodeRepositoryMock.Setup(r => r.GetByCodeAsync("INVALID123"))
            .ReturnsAsync((PromoCode?)null);

        _accountListingRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AccountListing>()))
            .ReturnsAsync((AccountListing listing) => listing);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _accountService.CreateListingAsync(request);

        // Assert (Requirement 8.3)
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.ListingId);

        // Verify listing was created without promo code
        _accountListingRepositoryMock.Verify(r => r.AddAsync(It.Is<AccountListing>(al => 
            al.PromoCodeId == null)), Times.Once);

        // Verify promo code was not updated
        _promoCodeRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<PromoCode>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateListingAsync_WithExpiredPromoCode_ShouldContinueWithoutPromoCode()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var seller = new User
        {
            Id = sellerId,
            Email = "seller@test.com",
            Role = UserRole.Seller
        };

        var expiredPromoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "EXPIRED123",
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddDays(-1), // Expired yesterday
            UsageCount = 3
        };

        var request = new CreateAccountListingRequest
        {
            SellerId = sellerId,
            Title = "Test Account",
            Description = "Test Description",
            Email = "account@test.com",
            Password = "password123",
            Price = 100m,
            CategoryId = (int)AccountCategory.Fortnite,
            AccountId = "test-account-id",
            PromoCode = "EXPIRED123"
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(sellerId))
            .ReturnsAsync(seller);

        _promoCodeRepositoryMock.Setup(r => r.GetByCodeAsync("EXPIRED123"))
            .ReturnsAsync(expiredPromoCode);

        _accountListingRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AccountListing>()))
            .ReturnsAsync((AccountListing listing) => listing);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _accountService.CreateListingAsync(request);

        // Assert (Requirement 8.3)
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.ListingId);

        // Verify listing was created without promo code
        _accountListingRepositoryMock.Verify(r => r.AddAsync(It.Is<AccountListing>(al => 
            al.PromoCodeId == null)), Times.Once);

        // Verify promo code usage count was not incremented
        Assert.AreEqual(3, expiredPromoCode.UsageCount);
        _promoCodeRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<PromoCode>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateListingAsync_WithInactivePromoCode_ShouldContinueWithoutPromoCode()
    {
        // Arrange
        var sellerId = Guid.NewGuid();
        var seller = new User
        {
            Id = sellerId,
            Email = "seller@test.com",
            Role = UserRole.Seller
        };

        var inactivePromoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "INACTIVE123",
            IsActive = false, // Inactive
            ExpiresAt = DateTime.UtcNow.AddDays(30),
            UsageCount = 2
        };

        var request = new CreateAccountListingRequest
        {
            SellerId = sellerId,
            Title = "Test Account",
            Description = "Test Description",
            Email = "account@test.com",
            Password = "password123",
            Price = 100m,
            CategoryId = (int)AccountCategory.Fortnite,
            AccountId = "test-account-id",
            PromoCode = "INACTIVE123"
        };

        _userRepositoryMock.Setup(r => r.GetByIdAsync(sellerId))
            .ReturnsAsync(seller);

        _promoCodeRepositoryMock.Setup(r => r.GetByCodeAsync("INACTIVE123"))
            .ReturnsAsync(inactivePromoCode);

        _accountListingRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AccountListing>()))
            .ReturnsAsync((AccountListing listing) => listing);

        _unitOfWorkMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _accountService.CreateListingAsync(request);

        // Assert (Requirement 8.3)
        Assert.IsTrue(result.Success);
        Assert.IsNotNull(result.ListingId);

        // Verify listing was created without promo code
        _accountListingRepositoryMock.Verify(r => r.AddAsync(It.Is<AccountListing>(al => 
            al.PromoCodeId == null)), Times.Once);

        // Verify promo code usage count was not incremented
        Assert.AreEqual(2, inactivePromoCode.UsageCount);
        _promoCodeRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<PromoCode>()), Times.Never);
    }
}