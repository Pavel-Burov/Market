using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Унифицированный ответ API для всех эндпоинтов
/// </summary>
/// <typeparam name="T">Тип данных</typeparam>
public class ApiResponse<T>
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }
    
    [JsonPropertyName("data")]
    public T? Data { get; set; }
    
    [JsonPropertyName("message")]
    public string? Message { get; set; }
    
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    [JsonPropertyName("version")]
    public string Version { get; set; } = "v1";
}

/// <summary>
/// Унифицированный ответ API для ошибок
/// </summary>
public class ApiErrorResponse : ApiResponse<object>
{
    [JsonPropertyName("error")]
    public ApiError Error { get; set; } = new();
    
    public ApiErrorResponse()
    {
        Success = false;
    }
}

/// <summary>
/// Детали ошибки API
/// </summary>
public class ApiError
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "UNKNOWN_ERROR";
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = "An unexpected error occurred.";
    
    [JsonPropertyName("details")]
    public List<ApiErrorDetail>? Details { get; set; }
    
    [JsonPropertyName("traceId")]
    public string? TraceId { get; set; }
}

/// <summary>
/// Детали конкретной ошибки валидации
/// </summary>
public class ApiErrorDetail
{
    [JsonPropertyName("field")]
    public string Field { get; set; } = string.Empty;
    
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
    
    [JsonPropertyName("code")]
    public string? Code { get; set; }
}

