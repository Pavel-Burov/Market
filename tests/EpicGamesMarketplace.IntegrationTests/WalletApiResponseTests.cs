using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace EpicGamesMarketplace.IntegrationTests;

/// <summary>
/// Tests to verify Wallet API responses match documentation format
/// </summary>
public class WalletApiResponseTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public WalletApiResponseTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    private async Task<string> GetAuthTokenAsync()
    {
        // Register and login to get auth token
        var registerRequest = new
        {
            email = $"wallettest{Guid.NewGuid()}@example.com",
            password = "SecurePassword123!",
            confirmPassword = "SecurePassword123!"
        };
        
        await _client.PostAsJsonAsync("/api/auth/register", registerRequest);
        
        var loginRequest = new
        {
            email = registerRequest.email,
            password = registerRequest.password
        };
        
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var loginContent = await loginResponse.Content.ReadAsStringAsync();
        var loginDoc = JsonDocument.Parse(loginContent);
        
        return loginDoc.RootElement.GetProperty("accessToken").GetString()!;
    }

    [Fact]
    public async Task GetBalance_ShouldReturnCorrectFormat()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/wallet/balance");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("balance", out var balance).Should().BeTrue();
        root.TryGetProperty("currency", out var currency).Should().BeTrue();
        root.TryGetProperty("lastUpdated", out var lastUpdated).Should().BeTrue();
        
        balance.ValueKind.Should().Be(JsonValueKind.Number);
        currency.GetString().Should().Be("USD");
        lastUpdated.TryGetDateTime(out _).Should().BeTrue();
        
        // Should NOT have success/data wrapper for this endpoint
        root.TryGetProperty("success", out _).Should().BeFalse();
        root.TryGetProperty("data", out _).Should().BeFalse();
    }

    [Fact]
    public async Task Deposit_ShouldReturnCorrectFormat()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var depositRequest = new
        {
            amount = 100.00m,
            paymentMethod = "credit_card",
            paymentDetails = new
            {
                cardNumber = "4111111111111111",
                expiryMonth = "12",
                expiryYear = "2025",
                cvv = "123",
                cardholderName = "John Doe"
            }
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/wallet/deposit", depositRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("transactionId", out var transactionId).Should().BeTrue();
        root.TryGetProperty("message", out var message).Should().BeTrue();
        root.TryGetProperty("newBalance", out var newBalance).Should().BeTrue();
        root.TryGetProperty("amount", out var amount).Should().BeTrue();
        
        transactionId.TryGetGuid(out _).Should().BeTrue();
        message.GetString().Should().Be("Баланс пополнен успешно");
        newBalance.ValueKind.Should().Be(JsonValueKind.Number);
        amount.GetDecimal().Should().Be(100.00m);
    }

    [Fact]
    public async Task GetUserBalance_ShouldReturnCorrectFormat()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/user/balance");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("success", out var success).Should().BeTrue();
        root.TryGetProperty("data", out var data).Should().BeTrue();
        
        success.GetBoolean().Should().BeTrue();
        
        data.TryGetProperty("balance", out var balance).Should().BeTrue();
        data.TryGetProperty("currency", out var currency).Should().BeTrue();
        data.TryGetProperty("lastUpdated", out var lastUpdated).Should().BeTrue();
        
        balance.ValueKind.Should().Be(JsonValueKind.Number);
        currency.GetString().Should().Be("USD");
        lastUpdated.TryGetDateTime(out _).Should().BeTrue();
    }
}
