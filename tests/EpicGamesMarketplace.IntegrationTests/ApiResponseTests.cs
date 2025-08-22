using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EpicGamesMarketplace.Application.Common.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using FluentAssertions;

namespace EpicGamesMarketplace.IntegrationTests;

/// <summary>
/// Tests to verify API responses match documentation format
/// </summary>
public class ApiResponseTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiResponseTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    [Fact]
    public async Task Register_ShouldReturnCorrectFormat()
    {
        // Arrange
        var request = new
        {
            email = $"test{Guid.NewGuid()}@example.com",
            password = "SecurePassword123!",
            confirmPassword = "SecurePassword123!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("message", out var message).Should().BeTrue();
        root.TryGetProperty("userId", out var userId).Should().BeTrue();
        
        message.GetString().Should().Be("Пользователь зарегистрирован успешно");
        userId.TryGetGuid(out _).Should().BeTrue();
        
        // Should NOT have success/data wrapper
        root.TryGetProperty("success", out _).Should().BeFalse();
        root.TryGetProperty("data", out _).Should().BeFalse();
    }

    [Fact]
    public async Task Login_ShouldReturnCorrectFormat()
    {
        // Arrange - First register a user
        var registerRequest = new
        {
            email = $"logintest{Guid.NewGuid()}@example.com",
            password = "SecurePassword123!",
            confirmPassword = "SecurePassword123!"
        };
        await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        var loginRequest = new
        {
            email = registerRequest.email,
            password = registerRequest.password
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("accessToken", out var accessToken).Should().BeTrue();
        root.TryGetProperty("refreshToken", out var refreshToken).Should().BeTrue();
        root.TryGetProperty("expiresAt", out var expiresAt).Should().BeTrue();
        root.TryGetProperty("user", out var user).Should().BeTrue();
        
        accessToken.GetString().Should().NotBeNullOrEmpty();
        refreshToken.TryGetGuid(out _).Should().BeTrue();
        expiresAt.TryGetDateTime(out _).Should().BeTrue();
        
        // Verify user object structure
        user.TryGetProperty("id", out var id).Should().BeTrue();
        user.TryGetProperty("email", out var email).Should().BeTrue();
        user.TryGetProperty("role", out var role).Should().BeTrue();
        
        id.TryGetGuid(out _).Should().BeTrue();
        email.GetString().Should().Be(registerRequest.email);
        role.GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetCatalog_ShouldReturnCorrectFormat()
    {
        // Act
        var response = await _client.GetAsync("/api/accounts/catalog?page=1&pageSize=5");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("items", out var items).Should().BeTrue();
        root.TryGetProperty("totalCount", out var totalCount).Should().BeTrue();
        root.TryGetProperty("page", out var page).Should().BeTrue();
        root.TryGetProperty("pageSize", out var pageSize).Should().BeTrue();
        root.TryGetProperty("totalPages", out var totalPages).Should().BeTrue();
        root.TryGetProperty("hasNextPage", out var hasNextPage).Should().BeTrue();
        root.TryGetProperty("hasPreviousPage", out var hasPreviousPage).Should().BeTrue();
        
        items.ValueKind.Should().Be(JsonValueKind.Array);
        totalCount.ValueKind.Should().Be(JsonValueKind.Number);
        page.GetInt32().Should().Be(1);
        pageSize.GetInt32().Should().Be(5);
        hasNextPage.ValueKind.Should().BeOneOf(JsonValueKind.True, JsonValueKind.False);
        hasPreviousPage.ValueKind.Should().BeOneOf(JsonValueKind.True, JsonValueKind.False);
        
        // Should NOT have success/data wrapper
        root.TryGetProperty("success", out _).Should().BeFalse();
        root.TryGetProperty("data", out _).Should().BeFalse();
    }

    [Fact]
    public async Task SearchAccounts_ShouldReturnCorrectFormat()
    {
        // Act
        var response = await _client.GetAsync("/api/accounts/search?query=test&page=1&pageSize=5");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify same format as catalog
        root.TryGetProperty("items", out var items).Should().BeTrue();
        root.TryGetProperty("totalCount", out var totalCount).Should().BeTrue();
        root.TryGetProperty("page", out var page).Should().BeTrue();
        root.TryGetProperty("pageSize", out var pageSize).Should().BeTrue();
        root.TryGetProperty("totalPages", out var totalPages).Should().BeTrue();
        root.TryGetProperty("hasNextPage", out var hasNextPage).Should().BeTrue();
        root.TryGetProperty("hasPreviousPage", out var hasPreviousPage).Should().BeTrue();
        
        items.ValueKind.Should().Be(JsonValueKind.Array);
        totalCount.ValueKind.Should().Be(JsonValueKind.Number);
        page.GetInt32().Should().Be(1);
        pageSize.GetInt32().Should().Be(5);
    }

    [Fact]
    public async Task ForgotPassword_ShouldReturnCorrectFormat()
    {
        // Arrange
        var request = new { email = "test@example.com" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/forgot-password", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("success", out var success).Should().BeTrue();
        root.TryGetProperty("message", out var message).Should().BeTrue();
        
        success.GetBoolean().Should().BeTrue();
        message.GetString().Should().Be("Password reset email sent if account exists");
    }

    [Fact]
    public async Task Logout_ShouldReturnCorrectFormat()
    {
        // Arrange
        var request = new { refreshToken = Guid.NewGuid().ToString() };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/logout", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("success", out var success).Should().BeTrue();
        root.TryGetProperty("message", out var message).Should().BeTrue();
        
        success.GetBoolean().Should().BeTrue();
        message.GetString().Should().Be("Logged out successfully");
    }

    [Fact]
    public async Task ValidationError_ShouldReturnCorrectFormat()
    {
        // Arrange - Send invalid registration data
        var request = new
        {
            email = "invalid-email", // Invalid email format
            password = "123", // Too short password
            confirmPassword = "456" // Doesn't match
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify error response format matches documentation
        root.TryGetProperty("error", out var error).Should().BeTrue();
        
        error.TryGetProperty("code", out var code).Should().BeTrue();
        error.TryGetProperty("message", out var message).Should().BeTrue();
        error.TryGetProperty("details", out var details).Should().BeTrue();
        error.TryGetProperty("traceId", out var traceId).Should().BeTrue();
        
        code.GetString().Should().Be("VALIDATION_ERROR");
        message.GetString().Should().Contain("validation errors");
        details.ValueKind.Should().Be(JsonValueKind.Array);
        traceId.GetString().Should().NotBeNullOrEmpty();
        
        // Check details structure
        if (details.GetArrayLength() > 0)
        {
            var firstDetail = details[0];
            firstDetail.TryGetProperty("field", out var field).Should().BeTrue();
            firstDetail.TryGetProperty("message", out var fieldMessage).Should().BeTrue();
            
            field.GetString().Should().NotBeNullOrEmpty();
            fieldMessage.GetString().Should().NotBeNullOrEmpty();
        }
    }
}
