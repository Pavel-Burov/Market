namespace EpicGamesMarketplace.Application.Common.Models;

public class AuthResult
{
    public bool Success { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public string? Error { get; set; }
    public Guid? UserId { get; set; }
}