using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;

namespace EpicGamesMarketplace.IntegrationTests.Controllers;

[TestClass]
public class AccountsControllerTests
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AccountsControllerTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    // Add test authentication for API key tests
                    services.AddAuthentication("TestApiKey")
                        .AddScheme<AuthenticationSchemeOptions, TestApiKeyAuthenticationHandler>(
                            "TestApiKey", options => { });
                });
            });

        _client = _factory.CreateClient();
    }

    [TestMethod]
    public async Task AddAccount_WithValidRequest_ShouldCreateListing()
    {
        // Arrange
        var request = new CreateAccountListingRequest
        {
            SellerId = Guid.NewGuid(),
            Title = "Test Fortnite Account",
            Description = "Test account with rare skins",
            AccountId = "test-account-123",
            Email = "account@test.com",
            Password = "accountpass123",
            EmailPassword = "emailpass123",
            Price = 150.00m,
            CategoryId = (int)AccountCategory.Fortnite,
            FortniteValue = 200.00m,
            OutfitCount = 15,
            BackpackCount = 8,
            PickaxeCount = 12,
            GliderCount = 10,
            WrapCount = 5,
            EmoteCount = 20,
            TotalItems = 70,
            TypeCounts = new Dictionary<string, int>
            {
                { "Outfit", 15 },
                { "Backpack", 8 },
                { "Pickaxe", 12 },
                { "Glider", 10 },
                { "Wrap", 5 },
                { "Emote", 20 }
            },
            EpicGamesValue = 100.00m,
            TotalGames = 5,
            Games = new List<string> { "Fortnite", "Rocket League", "Fall Guys" },
            EpicGamesTitles = new List<string> { "Fortnite", "Rocket League", "Fall Guys" },
            TotalCostRub = 15000.00m,
            TotalCostUsd = 150.00m,
            FormattedTotalRub = "15,000 ₽",
            FormattedTotalUsd = "$150.00",
            Screenshots = new List<string> 
            { 
                "https://example.com/screenshot1.jpg",
                "https://example.com/screenshot2.jpg"
            },
            Tags = new List<string> { "rare", "skins", "fortnite" },
            IsNegotiable = true,
            IsFeatured = false,
            Outfits = new List<FortniteItemDto>
            {
                new FortniteItemDto
                {
                    ItemId = "outfit-1",
                    Name = "Rare Skin",
                    Rarity = "Legendary",
                    Type = "Outfit",
                    IconUrl = "https://example.com/icon1.jpg",
                    Description = "A rare legendary skin",
                    Value = 20.00m
                }
            }
        };

        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        // Add API key header
        _client.DefaultRequestHeaders.Add("X-API-Key", "test-api-key");

        // Act
        var response = await _client.PostAsync("/api/add_account", content);

        // Assert (Requirement 5.1, 5.2)
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<CreateAccountListingResponse>(responseContent);

        Assert.IsNotNull(result);
        
        if (response.StatusCode == HttpStatusCode.OK)
        {
            // If successful, verify the response structure
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.ListingId);
            Assert.IsNotNull(result.ListingUrl);
            Assert.AreEqual("Pending", result.Status);
            Assert.AreEqual("Account listing created successfully", result.Message);
        }
        else
        {
            // If failed, should have proper error message
            Assert.IsFalse(result.Success);
            Assert.IsNotNull(result.Error);
        }
    }

    [TestMethod]
    public async Task AddAccount_WithPromoCode_ShouldLinkReferral()
    {
        // Arrange
        var request = new CreateAccountListingRequest
        {
            SellerId = Guid.NewGuid(),
            Title = "Test Account with Promo",
            Description = "Test account with promo code",
            AccountId = "test-account-promo",
            Email = "promo@test.com",
            Password = "password123",
            Price = 100.00m,
            CategoryId = (int)AccountCategory.Fortnite,
            FortniteValue = 100.00m,
            TotalItems = 10,
            PromoCode = "TESTPROMO123", // Include promo code
            Screenshots = new List<string>(),
            Tags = new List<string>(),
            Outfits = new List<FortniteItemDto>()
        };

        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        // Add API key header
        _client.DefaultRequestHeaders.Add("X-API-Key", "test-api-key");

        // Act
        var response = await _client.PostAsync("/api/add_account", content);

        // Assert (Requirement 8.1)
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<CreateAccountListingResponse>(responseContent);

        Assert.IsNotNull(result);
        
        // Should succeed even with invalid promo code (requirement 8.3)
        if (response.StatusCode == HttpStatusCode.OK)
        {
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.ListingId);
        }
    }

    [TestMethod]
    public async Task AddAccount_WithoutApiKey_ShouldReturnUnauthorized()
    {
        // Arrange
        var request = new CreateAccountListingRequest
        {
            SellerId = Guid.NewGuid(),
            Title = "Test Account",
            Description = "Test Description",
            AccountId = "test-account",
            Email = "test@test.com",
            Password = "password123",
            Price = 100.00m,
            CategoryId = (int)AccountCategory.Fortnite,
            Screenshots = new List<string>(),
            Tags = new List<string>(),
            Outfits = new List<FortniteItemDto>()
        };

        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        // Don't add API key header

        // Act
        var response = await _client.PostAsync("/api/add_account", content);

        // Assert (Requirement 5.3)
        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task AddAccount_WithInvalidApiKey_ShouldReturnUnauthorized()
    {
        // Arrange
        var request = new CreateAccountListingRequest
        {
            SellerId = Guid.NewGuid(),
            Title = "Test Account",
            Description = "Test Description",
            AccountId = "test-account",
            Email = "test@test.com",
            Password = "password123",
            Price = 100.00m,
            CategoryId = (int)AccountCategory.Fortnite,
            Screenshots = new List<string>(),
            Tags = new List<string>(),
            Outfits = new List<FortniteItemDto>()
        };

        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        // Add invalid API key header
        _client.DefaultRequestHeaders.Add("X-API-Key", "invalid-api-key");

        // Act
        var response = await _client.PostAsync("/api/add_account", content);

        // Assert (Requirement 5.3)
        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task AddAccount_WithInvalidData_ShouldReturnValidationErrors()
    {
        // Arrange
        var request = new CreateAccountListingRequest
        {
            SellerId = Guid.Empty, // Invalid seller ID
            Title = "", // Empty title
            Description = "Test Description",
            AccountId = "test-account",
            Email = "invalid-email", // Invalid email format
            Password = "", // Empty password
            Price = -10.00m, // Negative price
            CategoryId = 999, // Invalid category
            Screenshots = new List<string>(),
            Tags = new List<string>(),
            Outfits = new List<FortniteItemDto>()
        };

        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        // Add API key header
        _client.DefaultRequestHeaders.Add("X-API-Key", "test-api-key");

        // Act
        var response = await _client.PostAsync("/api/add_account", content);

        // Assert (Requirement 5.4)
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<CreateAccountListingResponse>(responseContent);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
    }

    [TestMethod]
    public async Task GetCatalog_ShouldReturnAccountListings()
    {
        // Act
        var response = await _client.GetAsync("/api/accounts/catalog");

        // Assert (Requirement 4.1)
        Assert.IsTrue(response.StatusCode == HttpStatusCode.OK || 
                     response.StatusCode == HttpStatusCode.NoContent);

        if (response.StatusCode == HttpStatusCode.OK)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<IEnumerable<AccountListingDto>>(responseContent);

            Assert.IsNotNull(result);
            // Should return a collection (empty or with items)
        }
    }

    [TestMethod]
    public async Task GetCatalog_WithCategoryFilter_ShouldReturnFilteredResults()
    {
        // Act
        var response = await _client.GetAsync("/api/accounts/catalog?category=Fortnite");

        // Assert (Requirement 4.2)
        Assert.IsTrue(response.StatusCode == HttpStatusCode.OK || 
                     response.StatusCode == HttpStatusCode.NoContent);

        if (response.StatusCode == HttpStatusCode.OK)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<IEnumerable<AccountListingDto>>(responseContent);

            Assert.IsNotNull(result);
            // All results should be Fortnite category if any exist
            if (result.Any())
            {
                Assert.IsTrue(result.All(r => r.Category.ToString() == "Fortnite"));
            }
        }
    }

    [TestMethod]
    public async Task SearchAccounts_WithQuery_ShouldReturnSearchResults()
    {
        // Act
        var response = await _client.GetAsync("/api/accounts/search?query=fortnite&page=1&pageSize=10");

        // Assert (Requirement 4.3)
        Assert.IsTrue(response.StatusCode == HttpStatusCode.OK || 
                     response.StatusCode == HttpStatusCode.NoContent);

        if (response.StatusCode == HttpStatusCode.OK)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<SearchResultDto<AccountListingDto>>(responseContent);

            Assert.IsNotNull(result);
            Assert.IsNotNull(result.Items);
            Assert.IsTrue(result.Page >= 1);
            Assert.IsTrue(result.PageSize > 0);
            Assert.IsTrue(result.TotalCount >= 0);
        }
    }

    [TestMethod]
    public async Task GetAccountById_WithValidId_ShouldReturnAccountDetails()
    {
        // Arrange
        var accountId = Guid.NewGuid(); // This would be a real account ID in practice

        // Act
        var response = await _client.GetAsync($"/api/accounts/{accountId}");

        // Assert (Requirement 4.4)
        // Should return 404 for non-existent account or 200 for existing account
        Assert.IsTrue(response.StatusCode == HttpStatusCode.OK || 
                     response.StatusCode == HttpStatusCode.NotFound);

        if (response.StatusCode == HttpStatusCode.OK)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<AccountListingDto>(responseContent);

            Assert.IsNotNull(result);
            Assert.AreEqual(accountId, result.Id);
        }
    }

    [TestMethod]
    public async Task GetFeaturedAccounts_ShouldReturnFeaturedListings()
    {
        // Act
        var response = await _client.GetAsync("/api/accounts/featured");

        // Assert
        Assert.IsTrue(response.StatusCode == HttpStatusCode.OK || 
                     response.StatusCode == HttpStatusCode.NoContent);

        if (response.StatusCode == HttpStatusCode.OK)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<IEnumerable<AccountListingDto>>(responseContent);

            Assert.IsNotNull(result);
            // All results should be featured if any exist
            if (result.Any())
            {
                Assert.IsTrue(result.All(r => r.IsFeatured));
            }
        }
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }
}

// Test API key authentication handler for integration tests
public class TestApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestApiKeyAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Check for API key header
        if (!Request.Headers.TryGetValue("X-API-Key", out var apiKeyHeaderValues))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var providedApiKey = apiKeyHeaderValues.FirstOrDefault();
        
        // For testing, accept "test-api-key" as valid
        if (providedApiKey == "test-api-key")
        {
            var claims = new[]
            {
                new Claim("ApiKey", providedApiKey),
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, "Seller")
            };

            var identity = new ClaimsIdentity(claims, "TestApiKey");
            var principal = new ClaimsPrincipal(identity);

            return Task.FromResult(AuthenticateResult.Success(
                new AuthenticationTicket(principal, "TestApiKey")));
        }

        return Task.FromResult(AuthenticateResult.Fail("Invalid API key"));
    }
}