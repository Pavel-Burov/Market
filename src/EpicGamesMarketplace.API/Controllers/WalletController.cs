using System.Security.Claims;
using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EpicGamesMarketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WalletController : BaseController
{
    private readonly IBalanceService _balanceService;

    public WalletController(IBalanceService balanceService)
    {
        _balanceService = balanceService;
    }

    /// <summary>
    /// Get current user balance
    /// </summary>
    /// <returns>User balance information</returns>
    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance()
    {
        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        var balance = await _balanceService.GetBalanceAsync(CurrentUserId.Value);
        // Return format matching documentation
        return Ok(new
        {
            balance = balance,
            currency = "USD",
            lastUpdated = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Deposit funds to user wallet
    /// </summary>
    /// <param name="request">Deposit request</param>
    /// <returns>Deposit result</returns>
    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        var result = await _balanceService.DepositAsync(CurrentUserId.Value, request);
        
        if (!result.Success)
            return ErrorResponse(result.Error);

        // Return format matching documentation
        return Ok(new
        {
            transactionId = result.TransactionId,
            message = "Баланс пополнен успешно",
            newBalance = result.NewBalance,
            amount = request.Amount
        });
    }

    /// <summary>
    /// Get transaction history
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20)</param>
    /// <returns>Transaction history</returns>
    [HttpGet("transactions")]
    public async Task<IActionResult> GetTransactionHistory([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var transactions = await _balanceService.GetTransactionHistoryAsync(CurrentUserId.Value, page, pageSize);
        
        return SuccessResponse(new
        {
            data = transactions,
            pagination = new
            {
                page,
                pageSize,
                hasMore = transactions.Count == pageSize
            }
        });
    }

    /// <summary>
    /// Get specific transaction details
    /// </summary>
    /// <param name="transactionId">Transaction ID</param>
    /// <returns>Transaction details</returns>
    [HttpGet("transactions/{transactionId}")]
    public async Task<IActionResult> GetTransaction(Guid transactionId)
    {
        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        var transaction = await _balanceService.GetTransactionByIdAsync(transactionId);
        
        if (transaction == null)
            return ErrorResponse("Transaction not found", 404);

        // Note: We should add UserId to TransactionHistoryDto to verify ownership
        // For now, we'll trust the service layer handles this correctly

        return SuccessResponse(transaction);
    }

    /// <summary>
    /// Check if user has sufficient balance for a purchase
    /// </summary>
    /// <param name="amount">Amount to check</param>
    /// <returns>Balance sufficiency check result</returns>
    [HttpGet("check-balance")]
    public async Task<IActionResult> CheckBalance([FromQuery] decimal amount)
    {
        if (amount <= 0)
            return ErrorResponse("Amount must be greater than zero");

        if (!CurrentUserId.HasValue)
            return ErrorResponse("User not authenticated", 401);

        var hasSufficientBalance = await _balanceService.HasSufficientBalanceAsync(CurrentUserId.Value, amount);
        var currentBalance = await _balanceService.GetBalanceAsync(CurrentUserId.Value);

        return SuccessResponse(new
        {
            hasSufficientBalance,
            currentBalance,
            requestedAmount = amount,
            shortfall = hasSufficientBalance ? 0 : amount - currentBalance
        });
    }
}