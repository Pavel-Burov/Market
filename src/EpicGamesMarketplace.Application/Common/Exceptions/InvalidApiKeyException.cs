using System;

namespace EpicGamesMarketplace.Application.Common.Exceptions;

public class InvalidApiKeyException : Exception
{
    public InvalidApiKeyException()
        : base("Invalid or missing API key.")
    {
    }

    public InvalidApiKeyException(string message)
        : base(message)
    {
    }

    public InvalidApiKeyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}