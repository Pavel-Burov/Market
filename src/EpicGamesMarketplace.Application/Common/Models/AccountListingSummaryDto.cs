namespace EpicGamesMarketplace.Application.Common.Models;

public class AccountListingSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string? SellerEmail { get; set; }
    public List<string> Screenshots { get; set; } = new();
}