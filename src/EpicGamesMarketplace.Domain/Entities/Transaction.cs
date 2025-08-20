using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Entities;

public class Transaction : BaseEntity
{
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    
    // Related entities
    public Guid? PurchaseId { get; set; }
    public virtual Purchase? Purchase { get; set; }
    public Guid? RelatedEntityId { get; set; }
    
    // Payment details
    public string? PaymentMethod { get; set; }
    public string? PaymentReference { get; set; }
    public DateTime? ProcessedAt { get; set; }
    
    // Navigation property
    public virtual User User { get; set; } = null!;
}