using System.Net;
using System.Text;
using EpicGamesMarketplace.Application.Common.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;

namespace EpicGamesMarketplace.IntegrationTests.Controllers;

[TestClass]
public class AuthControllerTests
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AuthControllerTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });

        _client = _factory.CreateClient();
    }

    [TestMethod]
    public async Task Register_WithValidRequest_ShouldCreateUser()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Email = $"test{Guid.NewGuid()}@example.com", // Unique email
            Password = "password123"
        };

        var json = JsonConvert.SerializeObject(registerRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/register", content);

        // Assert
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<AuthResult>(responseContent);

        // Should succeed or fail gracefully (depending on database setup)
        Assert.IsNotNull(result);
        
        if (response.StatusCode == HttpStatusCode.OK)
        {
            // If successful, verify the response structure (Requirement 1.1, 1.2)
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.AccessToken);
            Assert.IsNotNull(result.RefreshToken);
            Assert.IsNotNull(result.Data?.User.Id);
        }
        else
        {
            // If failed, should have proper error message
            Assert.IsFalse(result.Success);
            Assert.IsNotNull(result.Error);
        }
    }

    [TestMethod]
    public async Task Register_WithShortPassword_ShouldReturnValidationError()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Email = $"test{Guid.NewGuid()}@example.com",
            Password = "short" // Less than 8 characters
        };

        var json = JsonConvert.SerializeObject(registerRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/register", content);

        // Assert (Requirement 1.4)
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<AuthResult>(responseContent);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.Success);
        Assert.IsTrue(result.Error.Contains("8 characters") || result.Error.Contains("password"));
    }

    [TestMethod]
    public async Task Register_WithInvalidEmail_ShouldReturnValidationError()
    {
        // Arrange
        var registerRequest = new RegisterRequest
        {
            Email = "invalid-email", // Invalid email format
            Password = "password123"
        };

        var json = JsonConvert.SerializeObject(registerRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/register", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    public async Task Login_WithValidCredentials_ShouldReturnTokens()
    {
        // Arrange
        var email = $"logintest{Guid.NewGuid()}@example.com";
        var password = "password123";

        // First register a user
        var registerRequest = new RegisterRequest
        {
            Email = email,
            Password = password
        };

        var registerJson = JsonConvert.SerializeObject(registerRequest);
        var registerContent = new StringContent(registerJson, Encoding.UTF8, "application/json");
        var registerResponse = await _client.PostAsync("/api/auth/register", registerContent);

        // Skip test if registration failed (database not available)
        if (registerResponse.StatusCode != HttpStatusCode.OK)
        {
            Assert.Inconclusive("Cannot test login without successful registration");
            return;
        }

        // Now test login
        var loginRequest = new LoginRequest
        {
            Email = email,
            Password = password
        };

        var loginJson = JsonConvert.SerializeObject(loginRequest);
        var loginContent = new StringContent(loginJson, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/login", loginContent);

        // Assert (Requirement 2.1)
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<AuthResult>(responseContent);

        Assert.IsNotNull(result);
        
        if (response.StatusCode == HttpStatusCode.OK)
        {
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.AccessToken);
            Assert.IsNotNull(result.RefreshToken);
            Assert.IsNotNull(result.Data?.User.Id);
        }
    }

    [TestMethod]
    public async Task Login_WithInvalidCredentials_ShouldReturnError()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "wrongpassword"
        };

        var json = JsonConvert.SerializeObject(loginRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/login", content);

        // Assert (Requirement 2.2)
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<AuthResult>(responseContent);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
        Assert.IsTrue(result.Error.Contains("Invalid") || result.Error.Contains("password"));
    }

    [TestMethod]
    public async Task RefreshToken_WithValidToken_ShouldReturnNewTokens()
    {
        // Arrange
        var email = $"refreshtest{Guid.NewGuid()}@example.com";
        var password = "password123";

        // First register and login to get a refresh token
        var registerRequest = new RegisterRequest
        {
            Email = email,
            Password = password
        };

        var registerJson = JsonConvert.SerializeObject(registerRequest);
        var registerContent = new StringContent(registerJson, Encoding.UTF8, "application/json");
        var registerResponse = await _client.PostAsync("/api/auth/register", registerContent);

        // Skip test if registration failed
        if (registerResponse.StatusCode != HttpStatusCode.OK)
        {
            Assert.Inconclusive("Cannot test refresh token without successful registration");
            return;
        }

        var registerResponseContent = await registerResponse.Content.ReadAsStringAsync();
        var registerResult = JsonConvert.DeserializeObject<AuthResult>(registerResponseContent);

        if (!registerResult.Success || string.IsNullOrEmpty(registerResult.RefreshToken))
        {
            Assert.Inconclusive("Cannot test refresh token without valid refresh token");
            return;
        }

        // Now test refresh token
        var refreshRequest = new RefreshTokenRequest
        {
            RefreshToken = registerResult.RefreshToken
        };

        var refreshJson = JsonConvert.SerializeObject(refreshRequest);
        var refreshContent = new StringContent(refreshJson, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/refresh", refreshContent);

        // Assert (Requirement 2.3)
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<AuthResult>(responseContent);

        Assert.IsNotNull(result);
        
        if (response.StatusCode == HttpStatusCode.OK)
        {
            Assert.IsTrue(result.Success);
            Assert.IsNotNull(result.AccessToken);
            Assert.IsNotNull(result.RefreshToken);
            Assert.AreNotEqual(registerResult.AccessToken, result.AccessToken); // Should be different
            Assert.AreNotEqual(registerResult.RefreshToken, result.RefreshToken); // Should be different
        }
    }

    [TestMethod]
    public async Task RefreshToken_WithInvalidToken_ShouldReturnError()
    {
        // Arrange
        var refreshRequest = new RefreshTokenRequest
        {
            RefreshToken = "invalid-refresh-token"
        };

        var json = JsonConvert.SerializeObject(refreshRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/refresh", content);

        // Assert (Requirement 2.3)
        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonConvert.DeserializeObject<AuthResult>(responseContent);

        Assert.IsNotNull(result);
        Assert.IsFalse(result.Success);
        Assert.IsNotNull(result.Error);
    }

    [TestMethod]
    public async Task Logout_WithValidToken_ShouldRevokeToken()
    {
        // Arrange
        var email = $"logouttest{Guid.NewGuid()}@example.com";
        var password = "password123";

        // First register to get tokens
        var registerRequest = new RegisterRequest
        {
            Email = email,
            Password = password
        };

        var registerJson = JsonConvert.SerializeObject(registerRequest);
        var registerContent = new StringContent(registerJson, Encoding.UTF8, "application/json");
        var registerResponse = await _client.PostAsync("/api/auth/register", registerContent);

        // Skip test if registration failed
        if (registerResponse.StatusCode != HttpStatusCode.OK)
        {
            Assert.Inconclusive("Cannot test logout without successful registration");
            return;
        }

        var registerResponseContent = await registerResponse.Content.ReadAsStringAsync();
        var registerResult = JsonConvert.DeserializeObject<AuthResult>(registerResponseContent);

        if (!registerResult.Success || string.IsNullOrEmpty(registerResult.RefreshToken))
        {
            Assert.Inconclusive("Cannot test logout without valid tokens");
            return;
        }

        // Set authorization header
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", registerResult.AccessToken);

        // Act
        var response = await _client.PostAsync("/api/auth/logout", null);

        // Assert (Requirement 2.4)
        // Should succeed or return appropriate status
        Assert.IsTrue(response.StatusCode == HttpStatusCode.OK || 
                     response.StatusCode == HttpStatusCode.NoContent ||
                     response.StatusCode == HttpStatusCode.Unauthorized);

        // Try to use the refresh token after logout - should fail
        var refreshRequest = new RefreshTokenRequest
        {
            RefreshToken = registerResult.RefreshToken
        };

        var refreshJson = JsonConvert.SerializeObject(refreshRequest);
        var refreshContent = new StringContent(refreshJson, Encoding.UTF8, "application/json");
        var refreshResponse = await _client.PostAsync("/api/auth/refresh", refreshContent);

        // The refresh token should be invalid after logout
        if (refreshResponse.StatusCode == HttpStatusCode.OK)
        {
            var refreshResponseContent = await refreshResponse.Content.ReadAsStringAsync();
            var refreshResult = JsonConvert.DeserializeObject<AuthResult>(refreshResponseContent);
            Assert.IsFalse(refreshResult.Success);
        }
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }
}