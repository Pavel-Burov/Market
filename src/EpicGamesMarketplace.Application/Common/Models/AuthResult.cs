using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Расширенный результат аутентификации
/// </summary>
public class AuthResult : ApiResponse<AuthDataDto>
{
    [JsonPropertyName("error")]
    public string? Error { get; set; }
    
    [JsonPropertyName("access_token")]
    public string? AccessToken { get; set; }
    
    [JsonPropertyName("refresh_token")]
    public string? RefreshToken { get; set; }
    
    [JsonPropertyName("expires_at")]
    public DateTime? ExpiresAt { get; set; }
}

/// <summary>
/// Данные аутентифицированного пользователя
/// </summary>
public class AuthDataDto
{
    [JsonPropertyName("user")]
    public AuthUserDto User { get; set; } = new();
    
    [JsonPropertyName("permissions")]
    public List<string> Permissions { get; set; } = new();
    
    [JsonPropertyName("session_info")]
    public SessionInfoDto SessionInfo { get; set; } = new();
}

/// <summary>
/// Информация о пользователе для аутентификации
/// </summary>
public class AuthUserDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
    
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;
    
    [JsonPropertyName("is_verified")]
    public bool IsVerified { get; set; }
    
    [JsonPropertyName("profile")]
    public UserProfileDto? Profile { get; set; }
    
    [JsonPropertyName("preferences")]
    public UserPreferencesDto Preferences { get; set; } = new();
}

/// <summary>
/// Информация о сессии
/// </summary>
public class SessionInfoDto
{
    [JsonPropertyName("login_time")]
    public DateTime LoginTime { get; set; } = DateTime.UtcNow;
    
    [JsonPropertyName("last_activity")]
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;
    
    [JsonPropertyName("device_info")]
    public string? DeviceInfo { get; set; }
    
    [JsonPropertyName("ip_address")]
    public string? IpAddress { get; set; }
    
    [JsonPropertyName("location")]
    public string? Location { get; set; }
}

/// <summary>
/// Предпочтения пользователя
/// </summary>
public class UserPreferencesDto
{
    [JsonPropertyName("language")]
    public string Language { get; set; } = "en";
    
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";
    
    [JsonPropertyName("theme")]
    public string Theme { get; set; } = "light";
    
    [JsonPropertyName("notifications")]
    public NotificationPreferencesDto Notifications { get; set; } = new();
}

/// <summary>
/// Настройки уведомлений
/// </summary>
public class NotificationPreferencesDto
{
    [JsonPropertyName("email_notifications")]
    public bool EmailNotifications { get; set; } = true;
    
    [JsonPropertyName("push_notifications")]
    public bool PushNotifications { get; set; } = true;
    
    [JsonPropertyName("marketing_emails")]
    public bool MarketingEmails { get; set; } = false;
    
    [JsonPropertyName("price_alerts")]
    public bool PriceAlerts { get; set; } = true;
}