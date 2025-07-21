using System;

namespace EpicGamesMarketplace.Application.Common.Exceptions;

public class InsufficientBalanceException : Exception
{
    public decimal RequiredAmount { get; }
    public decimal AvailableAmount { get; }

    public InsufficientBalanceException(decimal requiredAmount, decimal availableAmount)
        : base($"Insufficient balance. Required: {requiredAmount:C}, Available: {availableAmount:C}")
    {
        RequiredAmount = requiredAmount;
        AvailableAmount = availableAmount;
    }

    public InsufficientBalanceException(string message)
        : base(message)
    {
    }

    public InsufficientBalanceException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}