using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace EpicGamesMarketplace.IntegrationTests;

/// <summary>
/// Tests to verify User API responses match documentation format
/// </summary>
public class UserApiResponseTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public UserApiResponseTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    private async Task<string> GetAuthTokenAsync()
    {
        // Register and login to get auth token
        var registerRequest = new
        {
            email = $"usertest{Guid.NewGuid()}@example.com",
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
    public async Task GetProfile_ShouldReturnCorrectFormat()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/user/profile");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation - direct profile object
        root.TryGetProperty("id", out var id).Should().BeTrue();
        root.TryGetProperty("email", out var email).Should().BeTrue();
        root.TryGetProperty("role", out var role).Should().BeTrue();
        root.TryGetProperty("isEmailVerified", out var isEmailVerified).Should().BeTrue();
        root.TryGetProperty("createdAt", out var createdAt).Should().BeTrue();
        
        id.TryGetGuid(out _).Should().BeTrue();
        email.GetString().Should().NotBeNullOrEmpty();
        role.GetString().Should().NotBeNullOrEmpty();
        isEmailVerified.ValueKind.Should().BeOneOf(JsonValueKind.True, JsonValueKind.False);
        createdAt.TryGetDateTime(out _).Should().BeTrue();
        
        // Should NOT have success/data wrapper for profile endpoint
        root.TryGetProperty("success", out _).Should().BeFalse();
        root.TryGetProperty("data", out _).Should().BeFalse();
    }

    [Fact]
    public async Task UpdateProfile_ShouldReturnCorrectFormat()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var updateRequest = new
        {
            firstName = "John",
            lastName = "Doe",
            phoneNumber = "+1234567890"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/api/user/profile", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("success", out var success).Should().BeTrue();
        root.TryGetProperty("message", out var message).Should().BeTrue();
        root.TryGetProperty("data", out var data).Should().BeTrue();
        
        success.GetBoolean().Should().BeTrue();
        message.GetString().Should().Be("Profile updated successfully");
        
        // Verify data contains updated profile
        data.TryGetProperty("id", out var id).Should().BeTrue();
        data.TryGetProperty("email", out var email).Should().BeTrue();
        
        id.TryGetGuid(out _).Should().BeTrue();
        email.GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetCurrentUser_ShouldReturnCorrectFormat()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/user/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("success", out var success).Should().BeTrue();
        root.TryGetProperty("data", out var data).Should().BeTrue();
        
        success.GetBoolean().Should().BeTrue();
        
        // Verify data structure
        data.TryGetProperty("id", out var id).Should().BeTrue();
        data.TryGetProperty("email", out var email).Should().BeTrue();
        data.TryGetProperty("role", out var role).Should().BeTrue();
        data.TryGetProperty("balance", out var balance).Should().BeTrue();
        data.TryGetProperty("isInfluencer", out var isInfluencer).Should().BeTrue();
        data.TryGetProperty("commissionRate", out var commissionRate).Should().BeTrue();
        data.TryGetProperty("createdAt", out var createdAt).Should().BeTrue();
        
        id.TryGetGuid(out _).Should().BeTrue();
        email.GetString().Should().NotBeNullOrEmpty();
        role.GetString().Should().NotBeNullOrEmpty();
        balance.ValueKind.Should().Be(JsonValueKind.Number);
        isInfluencer.ValueKind.Should().BeOneOf(JsonValueKind.True, JsonValueKind.False);
        commissionRate.ValueKind.Should().Be(JsonValueKind.Number);
        createdAt.TryGetDateTime(out _).Should().BeTrue();
    }

    [Fact]
    public async Task ChangePassword_ShouldReturnCorrectFormat()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var changePasswordRequest = new
        {
            currentPassword = "SecurePassword123!",
            newPassword = "NewSecurePassword123!",
            confirmNewPassword = "NewSecurePassword123!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/user/change-password", changePasswordRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(content);
        var root = jsonDoc.RootElement;

        // Verify response format matches documentation
        root.TryGetProperty("success", out var success).Should().BeTrue();
        root.TryGetProperty("message", out var message).Should().BeTrue();
        
        success.GetBoolean().Should().BeTrue();
        message.GetString().Should().Be("Password changed successfully");
    }
}
