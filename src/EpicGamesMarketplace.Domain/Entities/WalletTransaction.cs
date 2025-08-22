using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Entities;

/// <summary>
/// Improved wallet transaction entity with better structure and performance
/// </summary>
public class WalletTransaction : BaseEntity
{
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    public string Description { get; set; } = string.Empty;
    public string? Reference { get; set; }
    
    // Balance tracking for better audit trail
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    
    // Payment details
    public string? PaymentMethod { get; set; }
    public string? PaymentReference { get; set; }
    
    // Related purchase (if applicable)
    public Guid? PurchaseId { get; set; }
    public virtual Purchase? Purchase { get; set; }
    
    // Processing timestamps
    public DateTime? ProcessedAt { get; set; }
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    
    // Helper methods
    public bool IsCompleted => Status == TransactionStatus.Completed;
    public bool IsPending => Status == TransactionStatus.Pending;
    public bool IsFailed => Status == TransactionStatus.Failed;
    
    public string GetFormattedAmount()
    {
        var sign = Amount >= 0 ? "+" : "";
        return $"{sign}${Amount:N2}";
    }
    
    public string GetStatusBadgeClass()
    {
        return Status switch
        {
            TransactionStatus.Completed => "success",
            TransactionStatus.Pending => "warning", 
            TransactionStatus.Failed => "danger",
            TransactionStatus.Cancelled => "secondary",
            _ => "light"
        };
    }
}

