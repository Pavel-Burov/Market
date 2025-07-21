using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Services;

public class BalanceService : IBalanceService
{
    private readonly IApplicationDbContext _context;
    private readonly IUserRepository _userRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public BalanceService(
        IApplicationDbContext context,
        IUserRepository userRepository,
        ITransactionRepository transactionRepository,
        IUnitOfWork unitOfWork)
    {
        _context = context;
        _userRepository = userRepository;
        _transactionRepository = transactionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BalanceResult> DepositAsync(Guid userId, DepositRequest request)
    {
        if (request.Amount <= 0)
        {
            return new BalanceResult
            {
                Success = false,
                Error = "Deposit amount must be greater than zero"
            };
        }

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new BalanceResult
                {
                    Success = false,
                    Error = "User not found"
                };
            }

            var balanceBefore = user.Balance;
            user.Balance += request.Amount;
            var balanceAfter = user.Balance;

            await _userRepository.UpdateAsync(user);

            // Create transaction record
            var transaction = new Transaction
            {
                UserId = userId,
                Amount = request.Amount,
                Type = TransactionType.Deposit,
                Status = TransactionStatus.Completed,
                Description = request.Description ?? "Balance deposit",
                Reference = Guid.NewGuid().ToString(),
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                PaymentMethod = request.PaymentMethod,
                PaymentReference = request.PaymentReference,
                ProcessedAt = DateTime.UtcNow
            };

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.CommitTransactionAsync();

            return new BalanceResult
            {
                Success = true,
                NewBalance = balanceAfter,
                TransactionId = transaction.Id
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new BalanceResult
            {
                Success = false,
                Error = "Failed to process deposit"
            };
        }
    }

    public async Task<BalanceResult> DeductForPurchaseAsync(Guid userId, decimal amount, Guid purchaseId, string description)
    {
        if (amount <= 0)
        {
            return new BalanceResult
            {
                Success = false,
                Error = "Amount must be greater than zero"
            };
        }

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new BalanceResult
                {
                    Success = false,
                    Error = "User not found"
                };
            }

            // Check sufficient balance (requirement 7.4)
            if (user.Balance < amount)
            {
                return new BalanceResult
                {
                    Success = false,
                    Error = "Insufficient balance"
                };
            }

            var balanceBefore = user.Balance;
            user.Balance -= amount;
            var balanceAfter = user.Balance;

            await _userRepository.UpdateAsync(user);

            // Create transaction record
            var transaction = new Transaction
            {
                UserId = userId,
                Amount = -amount, // Negative for deduction
                Type = TransactionType.Purchase,
                Status = TransactionStatus.Completed,
                Description = description,
                Reference = $"PURCHASE-{purchaseId}",
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                PurchaseId = purchaseId,
                ProcessedAt = DateTime.UtcNow
            };

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.CommitTransactionAsync();

            return new BalanceResult
            {
                Success = true,
                NewBalance = balanceAfter,
                TransactionId = transaction.Id
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new BalanceResult
            {
                Success = false,
                Error = "Failed to process purchase deduction"
            };
        }
    }

    public async Task<BalanceResult> AddFromSaleAsync(Guid userId, decimal amount, Guid purchaseId, string description)
    {
        if (amount <= 0)
        {
            return new BalanceResult
            {
                Success = false,
                Error = "Amount must be greater than zero"
            };
        }

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new BalanceResult
                {
                    Success = false,
                    Error = "User not found"
                };
            }

            var balanceBefore = user.Balance;
            user.Balance += amount;
            var balanceAfter = user.Balance;

            await _userRepository.UpdateAsync(user);

            // Create transaction record
            var transaction = new Transaction
            {
                UserId = userId,
                Amount = amount,
                Type = TransactionType.Sale,
                Status = TransactionStatus.Completed,
                Description = description,
                Reference = $"SALE-{purchaseId}",
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                PurchaseId = purchaseId,
                ProcessedAt = DateTime.UtcNow
            };

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.CommitTransactionAsync();

            return new BalanceResult
            {
                Success = true,
                NewBalance = balanceAfter,
                TransactionId = transaction.Id
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new BalanceResult
            {
                Success = false,
                Error = "Failed to process sale credit"
            };
        }
    }

    public async Task<BalanceResult> AddCommissionAsync(Guid userId, decimal amount, Guid purchaseId, string description)
    {
        if (amount <= 0)
        {
            return new BalanceResult
            {
                Success = false,
                Error = "Amount must be greater than zero"
            };
        }

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new BalanceResult
                {
                    Success = false,
                    Error = "User not found"
                };
            }

            var balanceBefore = user.Balance;
            user.Balance += amount;
            var balanceAfter = user.Balance;

            await _userRepository.UpdateAsync(user);

            // Create transaction record
            var transaction = new Transaction
            {
                UserId = userId,
                Amount = amount,
                Type = TransactionType.Commission,
                Status = TransactionStatus.Completed,
                Description = description,
                Reference = $"COMMISSION-{purchaseId}",
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                PurchaseId = purchaseId,
                ProcessedAt = DateTime.UtcNow
            };

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.CommitTransactionAsync();

            return new BalanceResult
            {
                Success = true,
                NewBalance = balanceAfter,
                TransactionId = transaction.Id
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new BalanceResult
            {
                Success = false,
                Error = "Failed to process commission"
            };
        }
    }

    public async Task<BalanceResult> RefundAsync(Guid userId, decimal amount, Guid purchaseId, string description)
    {
        if (amount <= 0)
        {
            return new BalanceResult
            {
                Success = false,
                Error = "Amount must be greater than zero"
            };
        }

        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return new BalanceResult
                {
                    Success = false,
                    Error = "User not found"
                };
            }

            var balanceBefore = user.Balance;
            user.Balance += amount;
            var balanceAfter = user.Balance;

            await _userRepository.UpdateAsync(user);

            // Create transaction record
            var transaction = new Transaction
            {
                UserId = userId,
                Amount = amount,
                Type = TransactionType.Refund,
                Status = TransactionStatus.Completed,
                Description = description,
                Reference = $"REFUND-{purchaseId}",
                BalanceBefore = balanceBefore,
                BalanceAfter = balanceAfter,
                PurchaseId = purchaseId,
                ProcessedAt = DateTime.UtcNow
            };

            await _transactionRepository.AddAsync(transaction);
            await _unitOfWork.CommitTransactionAsync();

            return new BalanceResult
            {
                Success = true,
                NewBalance = balanceAfter,
                TransactionId = transaction.Id
            };
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            return new BalanceResult
            {
                Success = false,
                Error = "Failed to process refund"
            };
        }
    }

    public async Task<bool> HasSufficientBalanceAsync(Guid userId, decimal amount)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        return user != null && user.Balance >= amount;
    }

    public async Task<decimal> GetBalanceAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        return user?.Balance ?? 0m;
    }

    public async Task<List<TransactionHistoryDto>> GetTransactionHistoryAsync(Guid userId, int page = 1, int pageSize = 20)
    {
        var transactions = await _context.Transactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return transactions.Select(MapToTransactionHistoryDto).ToList();
    }

    public async Task<TransactionHistoryDto?> GetTransactionByIdAsync(Guid transactionId)
    {
        var transaction = await _transactionRepository.GetByIdAsync(transactionId);
        return transaction != null ? MapToTransactionHistoryDto(transaction) : null;
    }

    private static TransactionHistoryDto MapToTransactionHistoryDto(Transaction transaction)
    {
        return new TransactionHistoryDto
        {
            Id = transaction.Id,
            Amount = transaction.Amount,
            Type = transaction.Type.ToString(),
            Status = transaction.Status.ToString(),
            Description = transaction.Description,
            Reference = transaction.Reference,
            BalanceBefore = transaction.BalanceBefore,
            BalanceAfter = transaction.BalanceAfter,
            PaymentMethod = transaction.PaymentMethod,
            PaymentReference = transaction.PaymentReference,
            CreatedAt = transaction.CreatedAt,
            ProcessedAt = transaction.ProcessedAt,
            PurchaseId = transaction.PurchaseId
        };
    }
}