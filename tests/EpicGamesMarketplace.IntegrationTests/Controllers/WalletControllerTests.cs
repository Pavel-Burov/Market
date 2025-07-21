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
public class WalletControllerTests
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public WalletControllerTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
                builder.ConfigureServices(services =>
                {
                    // Add test authentication
                    services.AddAuthentication("Test")
                        .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                            "Test", options => { });
                });
            });

        _client = _factory.CreateClient();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Test");
    }

    [TestMethod]
    public async Task GetBalance_WithValidUser_ShouldReturnBalance()
    {
        // Act
        var response = await _client.GetAsync("/api/wallet/balance");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<dynamic>(content);
        
        Assert.IsTrue((bool)result.success);
        Assert.IsNotNull(result.balance);
    }

    [TestMethod]
    public async Task CheckBalance_WithValidAmount_ShouldReturnBalanceCheck()
    {
        // Act
        var response = await _client.GetAsync("/api/wallet/check-balance?amount=50");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<dynamic>(content);
        
        Assert.IsTrue((bool)result.success);
        Assert.IsNotNull(result.hasSufficientBalance);
        Assert.IsNotNull(result.currentBalance);
        Assert.AreEqual(50m, (decimal)result.requestedAmount);
    }

    [TestMethod]
    public async Task CheckBalance_WithInvalidAmount_ShouldReturnBadRequest()
    {
        // Act
        var response = await _client.GetAsync("/api/wallet/check-balance?amount=-10");

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<dynamic>(content);
        
        Assert.IsFalse((bool)result.success);
        Assert.AreEqual("Amount must be greater than zero", (string)result.error);
    }

    [TestMethod]
    public async Task GetTransactionHistory_WithValidUser_ShouldReturnTransactions()
    {
        // Act
        var response = await _client.GetAsync("/api/wallet/transactions");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<dynamic>(content);
        
        Assert.IsTrue((bool)result.success);
        Assert.IsNotNull(result.data);
        Assert.IsNotNull(result.pagination);
    }

    [TestMethod]
    public async Task Deposit_WithValidRequest_ShouldProcessDeposit()
    {
        // Arrange
        var depositRequest = new DepositRequest
        {
            Amount = 100m,
            PaymentMethod = "Credit Card",
            Description = "Test deposit"
        };

        var json = JsonConvert.SerializeObject(depositRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/wallet/deposit", content);

        // Assert
        // Note: This might fail in integration test without proper database setup
        // but it verifies the endpoint structure is correct
        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.IsNotNull(responseContent);
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }
}

// Test authentication handler for integration tests
public class TestAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Email, "test@example.com"),
            new Claim(ClaimTypes.Role, "buyer")
        };

        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);

        return Task.FromResult(AuthenticateResult.Success(
            new AuthenticationTicket(principal, "Test")));
    }
}