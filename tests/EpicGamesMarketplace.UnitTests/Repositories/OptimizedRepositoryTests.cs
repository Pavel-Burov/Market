using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using EpicGamesMarketplace.Infrastructure.Data;
using EpicGamesMarketplace.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace EpicGamesMarketplace.UnitTests.Repositories;

[TestClass]
public class OptimizedRepositoryTests
{
    private ApplicationDbContext _context = null!;
    private AccountListingRepository _repository = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new AccountListingRepository(_context);
    }

    [TestMethod]
    public async Task GetByCategoryAsync_ShouldUseOptimizedQuery()
    {
        // Arrange
        var seller = new User
        {
            Id = Guid.NewGuid(),
            Email = "seller@test.com",
            Role = UserRole.Seller,
            Profile = new UserProfile { FirstName = "Test", LastName = "Seller" }
        };

        var listing = new AccountListing
        {
            Id = Guid.NewGuid(),
            Title = "Test Account",
            Description = "Test Description",
            Category = AccountCategory.Fortnite,
            Status = AccountStatus.Active,
            Price = 100m,
            SellerId = seller.Id,
            Seller = seller,
            EpicData = new EpicAccountData
            {
                AccountId = "test123",
                Email = "test@epic.com",
                Password = "password"
            }
        };

        _context.Users.Add(seller);
        _context.AccountListings.Add(listing);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByCategoryAsync(AccountCategory.Fortnite);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count());
        var firstListing = result.First();
        Assert.AreEqual(listing.Id, firstListing.Id);
        Assert.AreEqual(AccountCategory.Fortnite, firstListing.Category);
        Assert.AreEqual(AccountStatus.Active, firstListing.Status);
    }

    [TestMethod]
    public async Task SearchWithPaginationAsync_ShouldReturnPaginatedResults()
    {
        // Arrange
        var seller = new User
        {
            Id = Guid.NewGuid(),
            Email = "seller@test.com",
            Role = UserRole.Seller,
            Profile = new UserProfile { FirstName = "Test", LastName = "Seller" }
        };

        // Create multiple listings for pagination test
        var listings = new List<AccountListing>();
        for (int i = 0; i < 15; i++)
        {
            listings.Add(new AccountListing
            {
                Id = Guid.NewGuid(),
                Title = $"Test Account {i}",
                Description = $"Test Description {i}",
                Category = AccountCategory.Fortnite,
                Status = AccountStatus.Active,
                Price = 100m + i,
                SellerId = seller.Id,
                Seller = seller,
                CreatedAt = DateTime.UtcNow.AddMinutes(-i)
            });
        }

        _context.Users.Add(seller);
        _context.AccountListings.AddRange(listings);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.SearchWithPaginationAsync(
            query: null,
            category: AccountCategory.Fortnite,
            minPrice: null,
            maxPrice: null,
            status: AccountStatus.Active,
            isFeatured: null,
            sortBy: "createdAt",
            sortOrder: "desc",
            page: 1,
            pageSize: 10);

        // Assert
        Assert.AreEqual(15, result.TotalCount);
        Assert.AreEqual(10, result.Items.Count());
        
        // Verify ordering (newest first)
        var itemsList = result.Items.ToList();
        for (int i = 0; i < itemsList.Count - 1; i++)
        {
            Assert.IsTrue(itemsList[i].CreatedAt >= itemsList[i + 1].CreatedAt);
        }
    }

    [TestMethod]
    public async Task SearchAsync_WithEmptyQuery_ShouldReturnAvailableListings()
    {
        // Arrange
        var seller = new User
        {
            Id = Guid.NewGuid(),
            Email = "seller@test.com",
            Role = UserRole.Seller,
            Profile = new UserProfile { FirstName = "Test", LastName = "Seller" }
        };

        var listing = new AccountListing
        {
            Id = Guid.NewGuid(),
            Title = "Fortnite Account with Rare Skins",
            Description = "This account has many rare skins and items",
            Category = AccountCategory.Fortnite,
            Status = AccountStatus.Active,
            Price = 150m,
            SellerId = seller.Id,
            Seller = seller
        };

        _context.Users.Add(seller);
        _context.AccountListings.Add(listing);
        await _context.SaveChangesAsync();

        // Act - Test with empty query which should call GetAvailableAsync
        var result = await _repository.SearchAsync("");

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(1, result.Count());
        var firstListing = result.First();
        Assert.AreEqual(listing.Id, firstListing.Id);
    }

    [TestMethod]
    public async Task GetWithDetailsAsync_ShouldIncludeAllRelatedData()
    {
        // Arrange
        var seller = new User
        {
            Id = Guid.NewGuid(),
            Email = "seller@test.com",
            Role = UserRole.Seller,
            Profile = new UserProfile { FirstName = "Test", LastName = "Seller" }
        };

        var listing = new AccountListing
        {
            Id = Guid.NewGuid(),
            Title = "Detailed Account",
            Description = "Account with all details",
            Category = AccountCategory.Fortnite,
            Status = AccountStatus.Active,
            Price = 200m,
            SellerId = seller.Id,
            Seller = seller,
            EpicData = new EpicAccountData
            {
                AccountId = "detailed123",
                Email = "detailed@epic.com",
                Password = "password"
            },
            FortniteData = new FortniteAccountData
            {
                FortniteValue = 150m,
                TotalItems = 50
            }
        };

        _context.Users.Add(seller);
        _context.AccountListings.Add(listing);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetWithDetailsAsync(listing.Id);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(listing.Id, result.Id);
        Assert.IsNotNull(result.Seller);
        Assert.IsNotNull(result.EpicData);
        Assert.IsNotNull(result.FortniteData);
        Assert.AreEqual("Test", result.Seller.Profile?.FirstName);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _context?.Dispose();
    }
}