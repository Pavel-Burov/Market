namespace EpicGamesMarketplace.Application.Common.Models;

public class PurchaseResponse
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public Guid? PurchaseId { get; set; }
    public Guid? TransactionId { get; set; }
    public string Message { get; set; } = string.Empty;
    public AccountCredentials? AccountDetails { get; set; }
}

public class AccountCredentials
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? EmailPassword { get; set; }
}
