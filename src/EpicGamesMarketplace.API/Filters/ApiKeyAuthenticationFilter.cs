using EpicGamesMarketplace.Application.Common.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EpicGamesMarketplace.API.Filters;

/// <summary>
/// Action filter for API key authentication
/// </summary>
public class ApiKeyAuthenticationFilter : IAsyncActionFilter
{
    private const string ApiKeyHeaderName = "X-API-Key";
    private readonly IApiKeyService _apiKeyService;

    public ApiKeyAuthenticationFilter(IApiKeyService apiKeyService)
    {
        _apiKeyService = apiKeyService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Check if API key is provided in headers
        if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKeyHeaderValues))
        {
            context.Result = new UnauthorizedObjectResult(new 
            { 
                success = false, 
                error = "API key is required",
                status = "unauthorized"
            });
            return;
        }

        var providedApiKey = apiKeyHeaderValues.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(providedApiKey))
        {
            context.Result = new UnauthorizedObjectResult(new 
            { 
                success = false, 
                error = "API key is required",
                status = "unauthorized"
            });
            return;
        }

        // Validate API key
        var isValidApiKey = await _apiKeyService.ValidateApiKeyAsync(providedApiKey);
        if (!isValidApiKey)
        {
            context.Result = new UnauthorizedObjectResult(new 
            { 
                success = false, 
                error = "Invalid API key",
                status = "unauthorized"
            });
            return;
        }

        // API key is valid, continue with the action
        await next();
    }
}