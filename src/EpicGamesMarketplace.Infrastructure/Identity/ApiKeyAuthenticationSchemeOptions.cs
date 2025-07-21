using Microsoft.AspNetCore.Authentication;

namespace EpicGamesMarketplace.Infrastructure.Identity;

public class ApiKeyAuthenticationSchemeOptions : AuthenticationSchemeOptions
{
    public const string DefaultScheme = "ApiKey";
    public string ApiKeyHeaderName { get; set; } = "X-API-Key";
}