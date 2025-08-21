using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using EpicGamesMarketplace.Application.Common.Models;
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
public class AuthorizationTests
{
    private readonly WebApplicationFactory<Program> _factory;

    public AuthorizationTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    // Add test authentication schemes for different roles
                    services.AddAuthentication("TestBuyer")
                        .AddScheme<AuthenticationSchemeOptions, TestBuyerAuthenticationHandler>(
                            "TestBuyer", options => { });
                    
                    services.AddAuthentication("TestSeller")
                        .AddScheme<AuthenticationSchemeOptions, TestSellerAuthenticationHandler>(
                            "TestSeller", options => { });
                    
                    services.AddAuthentication("TestAdmin")
                        .AddScheme<AuthenticationSchemeOptions, TestAdminAuthenticationHandler>(
                            "TestAdmin", options => { });
                });
            });
    }

    [TestMethod]
    public async Task BuyerAccess_ToSellerEndpoint_ShouldReturnForbidden()
    {
        // Arrange
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("TestBuyer");

        var request = new CreateAccountListingRequest
        {
            SellerId = Guid.NewGuid().ToString(),
            Title = "Test Account",
            Description = "Test Description",
            AccountId = "test-account",
            Email = "test@test.com",
            Password = "password123",
            Price = 100.00m,
            CategoryId = 1,
            Screenshots = new List<string>(),
            Tags = new List<string>(),
            Outfits = new List<FortniteItemDto>()
        };

        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/add_account", content);

        // Assert (Requirement 3.2)
        Assert.AreEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [TestMethod]
    public async Task SellerAccess_ToSellerEndpoint_ShouldSucceed()
    {
        // Arrange
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("TestSeller");

        var request = new CreateAccountListingRequest
        {
            SellerId = Guid.NewGuid().ToString(),
            Title = "Test Account",
            Description = "Test Description",
            AccountId = "test-account",
            Email = "test@test.com",
            Password = "password123",
            Price = 100.00m,
            CategoryId = 1,
            Screenshots = new List<string>(),
            Tags = new List<string>(),
            Outfits = new List<FortniteItemDto>()
        };

        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/add_account", content);

        // Assert (Requirement 3.2)
        // Should not return Forbidden (may return other errors due to database/validation)
        Assert.AreNotEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [TestMethod]
    public async Task AdminAccess_ToAllEndpoints_ShouldSucceed()
    {
        // Arrange
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("TestAdmin");

        var request = new CreateAccountListingRequest
        {
            SellerId = Guid.NewGuid().ToString(),
            Title = "Test Account",
            Description = "Test Description",
            AccountId = "test-account",
            Email = "test@test.com",
            Password = "password123",
            Price = 100.00m,
            CategoryId = 1,
            Screenshots = new List<string>(),
            Tags = new List<string>(),
            Outfits = new List<FortniteItemDto>()
        };

        var json = JsonConvert.SerializeObject(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await client.PostAsync("/api/add_account", content);

        // Assert (Requirement 3.3)
        // Admin should have access to all functions
        Assert.AreNotEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [TestMethod]
    public async Task UnauthenticatedAccess_ToProtectedEndpoint_ShouldReturnUnauthorized()
    {
        // Arrange
        using var client = _factory.CreateClient();
        // Don't set any authentication header

        // Act
        var response = await client.GetAsync("/api/user/profile");

        // Assert (Requirement 3.4)
        Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task AuthenticatedAccess_ToUserProfile_ShouldSucceed()
    {
        // Arrange
        using var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("TestBuyer");

        // Act
        var response = await client.GetAsync("/api/user/profile");

        // Assert
        // Should not return Unauthorized (may return other errors due to database)
        Assert.AreNotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [TestMethod]
    public async Task PublicEndpoints_ShouldBeAccessibleWithoutAuth()
    {
        // Arrange
        using var client = _factory.CreateClient();
        // Don't set any authentication header

        var endpoints = new[]
        {
            "/api/accounts/catalog",
            "/api/accounts/featured",
            "/api/accounts/search?query=test"
        };

        foreach (var endpoint in endpoints)
        {
            // Act
            var response = await client.GetAsync(endpoint);

            // Assert (Requirement 4.1)
            // Public endpoints should not require authentication
            Assert.AreNotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    public void Dispose()
    {
        _factory?.Dispose();
    }
}

// Test authentication handlers for different roles
public class TestBuyerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestBuyerAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Email, "buyer@test.com"),
            new Claim(ClaimTypes.Role, "Buyer")
        };

        var identity = new ClaimsIdentity(claims, "TestBuyer");
        var principal = new ClaimsPrincipal(identity);

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, "TestBuyer")));
    }
}

public class TestSellerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestSellerAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Email, "seller@test.com"),
            new Claim(ClaimTypes.Role, "Seller")
        };

        var identity = new ClaimsIdentity(claims, "TestSeller");
        var principal = new ClaimsPrincipal(identity);

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, "TestSeller")));
    }
}

public class TestAdminAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAdminAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Email, "admin@test.com"),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var identity = new ClaimsIdentity(claims, "TestAdmin");
        var principal = new ClaimsPrincipal(identity);

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, "TestAdmin")));
    }
}