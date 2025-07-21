using System.ComponentModel.DataAnnotations;

namespace EpicGamesMarketplace.Application.Common.Models;

public class DepositRequest
{
    [Required]
    [Range(0.01, 10000, ErrorMessage = "Amount must be between $0.01 and $10,000")]
    public decimal Amount { get; set; }
    
    [Required]
    [StringLength(50, ErrorMessage = "Payment method must not exceed 50 characters")]
    public string PaymentMethod { get; set; } = string.Empty;
    
    [StringLength(200, ErrorMessage = "Payment reference must not exceed 200 characters")]
    public string? PaymentReference { get; set; }
    
    [StringLength(500, ErrorMessage = "Description must not exceed 500 characters")]
    public string? Description { get; set; }
}