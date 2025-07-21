using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Application.Common.Models;

public class AccountListingDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public AccountCategory Category { get; set; }
    public AccountStatus Status { get; set; }
    public bool IsNegotiable { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Seller information
    public Guid SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    
    // Account data
    public EpicAccountDataDto? EpicData { get; set; }
    public FortniteAccountDataDto? FortniteData { get; set; }
    
    // Media and metadata
    public List<string> Screenshots { get; set; } = new List<string>();
    public List<string> Tags { get; set; } = new List<string>();
    
    // Referral tracking
    public string? PromoCode { get; set; }
}