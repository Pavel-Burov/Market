using System.ComponentModel.DataAnnotations;

namespace EpicGamesMarketplace.Application.Common.Models;

public class PurchaseRequest
{
    [Required]
    [AllowedValues("wallet", "card")]
    public string PaymentMethod { get; set; } = "wallet";
    
    public string? PaymentDetails { get; set; }
}
