namespace EpicGamesMarketplace.Application.Common.Models;

public class CreateAccountListingResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? ListingId { get; set; }
    public string? ListingUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Error { get; set; }
}