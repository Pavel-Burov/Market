using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Entities;

public class Purchase : BaseEntity
{
    public decimal Amount { get; set; }
    public decimal Price { get; set; }
    public PurchaseStatus Status { get; set; } = PurchaseStatus.Pending;
    public DateTime? CompletedAt { get; set; }
    
    // Buyer relationship
    public Guid BuyerId { get; set; }
    public virtual User Buyer { get; set; } = null!;
    
    // Seller relationship
    public Guid SellerId { get; set; }
    public virtual User Seller { get; set; } = null!;
    
    // Account listing relationship
    public Guid AccountListingId { get; set; }
    public virtual AccountListing AccountListing { get; set; } = null!;
    

    
    // Commission tracking
    public decimal? CommissionAmount { get; set; }
    public bool CommissionPaid { get; set; } = false;
    public DateTime? CommissionPaidAt { get; set; }
    
    // Additional transaction details
    public string? TransactionId { get; set; }
    public string? PaymentMethod { get; set; }
    public string? Notes { get; set; }
}