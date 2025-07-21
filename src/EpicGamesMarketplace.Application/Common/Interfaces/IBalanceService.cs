using EpicGamesMarketplace.Application.Common.Models;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IBalanceService
{
    Task<BalanceResult> DepositAsync(Guid userId, DepositRequest request);
    Task<BalanceResult> DeductForPurchaseAsync(Guid userId, decimal amount, Guid purchaseId, string description);
    Task<BalanceResult> AddFromSaleAsync(Guid userId, decimal amount, Guid purchaseId, string description);
    Task<BalanceResult> AddCommissionAsync(Guid userId, decimal amount, Guid purchaseId, string description);
    Task<BalanceResult> RefundAsync(Guid userId, decimal amount, Guid purchaseId, string description);
    Task<bool> HasSufficientBalanceAsync(Guid userId, decimal amount);
    Task<decimal> GetBalanceAsync(Guid userId);
    Task<List<TransactionHistoryDto>> GetTransactionHistoryAsync(Guid userId, int page = 1, int pageSize = 20);
    Task<TransactionHistoryDto?> GetTransactionByIdAsync(Guid transactionId);
}