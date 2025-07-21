using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Domain.Common;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<List<Transaction>> GetByUserIdAsync(Guid userId);
    Task<List<Transaction>> GetByUserIdAndTypeAsync(Guid userId, TransactionType type);
    Task<List<Transaction>> GetByUserIdAndDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate);
    Task<decimal> GetTotalByUserIdAndTypeAsync(Guid userId, TransactionType type);
    Task<Transaction?> GetByReferenceAsync(string reference);
    Task<List<Transaction>> GetPendingTransactionsAsync();
}