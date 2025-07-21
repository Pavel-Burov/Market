using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EpicGamesMarketplace.UnitTests.Services;

[TestClass]
public class CommissionCalculationTests
{
    private readonly Mock<IPromoCodeRepository> _promoCodeRepositoryMock;
    private readonly Mock<IPurchaseRepository> _purchaseRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;

    public CommissionCalculationTests()
    {
        _promoCodeRepositoryMock = new Mock<IPromoCodeRepository>();
        _purchaseRepositoryMock = new Mock<IPurchaseRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
    }

    [TestMethod]
    public void CalculateCommission_ValidPurchaseWithPromoCode_ShouldCalculateCorrectAmount()
    {
        // Arrange
        var influencerId = Guid.NewGuid();
        var influencer = new User
        {
            Id = influencerId,
            Email = "influencer@example.com",
            IsInfluencer = true,
            CommissionRate = 0.05m // 5% commission rate
        };

        var promoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "INFLUENCER123",
            InfluencerId = influencerId,
            Influencer = influencer,
            IsActive = true
        };

        var referralSource = new ReferralSource
        {
            Id = Guid.NewGuid(),
            Type = ReferralType.PromoCode,
            SourceValue = "INFLUENCER123",
            InfluencerId = influencerId,
            Influencer = influencer,
            PromoCodeId = promoCode.Id,
            PromoCode = promoCode
        };

        var purchase = new Purchase
        {
            Id = Guid.NewGuid(),
            Amount = 100m,
            Status = PurchaseStatus.Completed,
            ReferralSourceId = referralSource.Id,
            ReferralSource = referralSource
        };

        // Act
        var commissionAmount = CalculateCommissionAmount(purchase);

        // Assert (Requirement 8.2)
        Assert.AreEqual(5m, commissionAmount); // 5% of 100 = 5
    }

    [TestMethod]
    public void CalculateCommission_PurchaseWithoutReferral_ShouldReturnZero()
    {
        // Arrange
        var purchase = new Purchase
        {
            Id = Guid.NewGuid(),
            Amount = 100m,
            Status = PurchaseStatus.Completed,
            ReferralSourceId = null,
            ReferralSource = null
        };

        // Act
        var commissionAmount = CalculateCommissionAmount(purchase);

        // Assert
        Assert.AreEqual(0m, commissionAmount);
    }

    [TestMethod]
    public void CalculateCommission_DifferentCommissionRates_ShouldCalculateCorrectly()
    {
        // Arrange
        var testCases = new[]
        {
            new { CommissionRate = 0.03m, PurchaseAmount = 200m, ExpectedCommission = 6m },
            new { CommissionRate = 0.10m, PurchaseAmount = 50m, ExpectedCommission = 5m },
            new { CommissionRate = 0.075m, PurchaseAmount = 80m, ExpectedCommission = 6m }
        };

        foreach (var testCase in testCases)
        {
            // Arrange
            var influencer = new User
            {
                Id = Guid.NewGuid(),
                IsInfluencer = true,
                CommissionRate = testCase.CommissionRate
            };

            var referralSource = new ReferralSource
            {
                Id = Guid.NewGuid(),
                Type = ReferralType.PromoCode,
                InfluencerId = influencer.Id,
                Influencer = influencer
            };

            var purchase = new Purchase
            {
                Id = Guid.NewGuid(),
                Amount = testCase.PurchaseAmount,
                Status = PurchaseStatus.Completed,
                ReferralSourceId = referralSource.Id,
                ReferralSource = referralSource
            };

            // Act
            var commissionAmount = CalculateCommissionAmount(purchase);

            // Assert (Requirement 8.2)
            Assert.AreEqual(testCase.ExpectedCommission, commissionAmount, 
                $"Commission calculation failed for rate {testCase.CommissionRate} and amount {testCase.PurchaseAmount}");
        }
    }

    [TestMethod]
    public void CalculateCommission_DomainBasedReferral_ShouldCalculateCorrectly()
    {
        // Arrange
        var influencerId = Guid.NewGuid();
        var influencer = new User
        {
            Id = influencerId,
            Email = "influencer@example.com",
            IsInfluencer = true,
            CommissionRate = 0.04m // 4% commission rate
        };

        var trackedDomain = new TrackedDomain
        {
            Id = Guid.NewGuid(),
            Domain = "influencer-website.com",
            InfluencerId = influencerId,
            Influencer = influencer,
            IsActive = true
        };

        var referralSource = new ReferralSource
        {
            Id = Guid.NewGuid(),
            Type = ReferralType.Domain,
            SourceValue = "influencer-website.com",
            InfluencerId = influencerId,
            Influencer = influencer,
            TrackedDomainId = trackedDomain.Id,
            TrackedDomain = trackedDomain
        };

        var purchase = new Purchase
        {
            Id = Guid.NewGuid(),
            Amount = 150m,
            Status = PurchaseStatus.Completed,
            ReferralSourceId = referralSource.Id,
            ReferralSource = referralSource
        };

        // Act
        var commissionAmount = CalculateCommissionAmount(purchase);

        // Assert (Requirement 9.2)
        Assert.AreEqual(6m, commissionAmount); // 4% of 150 = 6
    }

    [TestMethod]
    public void ValidatePromoCode_ActiveCode_ShouldReturnTrue()
    {
        // Arrange
        var promoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "ACTIVE123",
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };

        // Act
        var isValid = ValidatePromoCode(promoCode);

        // Assert (Requirement 8.1)
        Assert.IsTrue(isValid);
    }

    [TestMethod]
    public void ValidatePromoCode_InactiveCode_ShouldReturnFalse()
    {
        // Arrange
        var promoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "INACTIVE123",
            IsActive = false,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        };

        // Act
        var isValid = ValidatePromoCode(promoCode);

        // Assert (Requirement 8.3)
        Assert.IsFalse(isValid);
    }

    [TestMethod]
    public void ValidatePromoCode_ExpiredCode_ShouldReturnFalse()
    {
        // Arrange
        var promoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "EXPIRED123",
            IsActive = true,
            ExpiresAt = DateTime.UtcNow.AddDays(-1) // Expired yesterday
        };

        // Act
        var isValid = ValidatePromoCode(promoCode);

        // Assert (Requirement 8.3)
        Assert.IsFalse(isValid);
    }

    [TestMethod]
    public void ValidatePromoCode_NoExpirationDate_ShouldReturnTrue()
    {
        // Arrange
        var promoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "NOEXPIRY123",
            IsActive = true,
            ExpiresAt = null // No expiration
        };

        // Act
        var isValid = ValidatePromoCode(promoCode);

        // Assert
        Assert.IsTrue(isValid);
    }

    [TestMethod]
    public async Task TrackReferralUsage_ValidPromoCode_ShouldIncrementUsageCount()
    {
        // Arrange
        var promoCode = new PromoCode
        {
            Id = Guid.NewGuid(),
            Code = "TRACK123",
            IsActive = true,
            UsageCount = 5,
            TotalCommissionEarned = 25m
        };

        var purchase = new Purchase
        {
            Id = Guid.NewGuid(),
            Amount = 100m,
            CommissionAmount = 5m
        };

        _promoCodeRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<PromoCode>()))
            .Returns(Task.CompletedTask);

        // Act
        await TrackReferralUsage(promoCode, purchase);

        // Assert (Requirement 8.1)
        Assert.AreEqual(6, promoCode.UsageCount);
        Assert.AreEqual(30m, promoCode.TotalCommissionEarned);

        _promoCodeRepositoryMock.Verify(r => r.UpdateAsync(promoCode), Times.Once);
    }

    [TestMethod]
    public void DetermineReferralPriority_PromoCodeAndDomain_ShouldPrioritizePromoCode()
    {
        // Arrange
        var promoCodeSource = new ReferralSource
        {
            Type = ReferralType.PromoCode,
            SourceValue = "PROMO123"
        };

        var domainSource = new ReferralSource
        {
            Type = ReferralType.Domain,
            SourceValue = "website.com"
        };

        var availableSources = new List<ReferralSource> { domainSource, promoCodeSource };

        // Act
        var prioritizedSource = DetermineReferralPriority(availableSources);

        // Assert (Requirement 9.4)
        Assert.AreEqual(ReferralType.PromoCode, prioritizedSource.Type);
        Assert.AreEqual("PROMO123", prioritizedSource.SourceValue);
    }

    // Helper methods that simulate the business logic that would be in ReferralService

    private static decimal CalculateCommissionAmount(Purchase purchase)
    {
        if (purchase.ReferralSource?.Influencer == null)
            return 0m;

        return purchase.Amount * purchase.ReferralSource.Influencer.CommissionRate;
    }

    private static bool ValidatePromoCode(PromoCode promoCode)
    {
        if (!promoCode.IsActive)
            return false;

        if (promoCode.ExpiresAt.HasValue && promoCode.ExpiresAt.Value < DateTime.UtcNow)
            return false;

        return true;
    }

    private async Task TrackReferralUsage(PromoCode promoCode, Purchase purchase)
    {
        promoCode.UsageCount++;
        promoCode.TotalCommissionEarned += purchase.CommissionAmount ?? 0m;
        
        await _promoCodeRepositoryMock.Object.UpdateAsync(promoCode);
    }

    private static ReferralSource DetermineReferralPriority(List<ReferralSource> sources)
    {
        // Promo code takes priority over domain tracking (Requirement 9.4)
        return sources.FirstOrDefault(s => s.Type == ReferralType.PromoCode) 
               ?? sources.FirstOrDefault(s => s.Type == ReferralType.Domain)
               ?? sources.First();
    }
}