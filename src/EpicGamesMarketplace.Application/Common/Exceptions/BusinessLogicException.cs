using System;

namespace EpicGamesMarketplace.Application.Common.Exceptions;

public class BusinessLogicException : Exception
{
    public string ErrorCode { get; }

    public BusinessLogicException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    public BusinessLogicException(string errorCode, string message, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}