using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using EpicGamesMarketplace.Application.Common.Exceptions;

namespace EpicGamesMarketplace.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred. Request: {Method} {Path}", 
                context.Request.Method, context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        var errorResponse = CreateErrorResponse(exception);
        response.StatusCode = GetStatusCode(exception);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        var jsonResponse = JsonSerializer.Serialize(errorResponse, jsonOptions);
        await response.WriteAsync(jsonResponse);
    }

    private static object CreateErrorResponse(Exception exception)
    {
        return exception switch
        {
            ValidationException validationEx => new
            {
                Success = false,
                Error = "Validation failed",
                Message = validationEx.Message,
                Errors = validationEx.Errors
            },
            NotFoundException notFoundEx => new
            {
                Success = false,
                Error = "Resource not found",
                Message = notFoundEx.Message
            },
            Application.Common.Exceptions.UnauthorizedAccessException unauthorizedEx => new
            {
                Success = false,
                Error = "Unauthorized access",
                Message = unauthorizedEx.Message
            },
            InvalidApiKeyException apiKeyEx => new
            {
                Success = false,
                Error = "Invalid API key",
                Message = apiKeyEx.Message
            },
            InsufficientBalanceException balanceEx => new
            {
                Success = false,
                Error = "Insufficient balance",
                Message = balanceEx.Message,
                RequiredAmount = balanceEx.RequiredAmount,
                AvailableAmount = balanceEx.AvailableAmount
            },
            BusinessLogicException businessEx => new
            {
                Success = false,
                Error = businessEx.ErrorCode,
                Message = businessEx.Message
            },
            _ => new
            {
                Success = false,
                Error = "Internal server error",
                Message = "An unexpected error occurred. Please try again later."
            }
        };
    }

    private static int GetStatusCode(Exception exception)
    {
        return exception switch
        {
            ValidationException => (int)HttpStatusCode.BadRequest,
            NotFoundException => (int)HttpStatusCode.NotFound,
            Application.Common.Exceptions.UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            InvalidApiKeyException => (int)HttpStatusCode.Unauthorized,
            InsufficientBalanceException => (int)HttpStatusCode.PaymentRequired,
            BusinessLogicException => (int)HttpStatusCode.BadRequest,
            _ => (int)HttpStatusCode.InternalServerError
        };
    }
}