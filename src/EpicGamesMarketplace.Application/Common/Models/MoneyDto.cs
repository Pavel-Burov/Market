using System.Text.Json.Serialization;

namespace EpicGamesMarketplace.Application.Common.Models;

/// <summary>
/// Унифицированная модель для денежных сумм
/// </summary>
public class MoneyDto
{
    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }
    
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";
    
    [JsonPropertyName("formatted")]
    public string Formatted => Currency switch
    {
        "USD" => $"${Amount:N2}",
        "RUB" => $"{Amount:N0} ₽",
        "EUR" => $"€{Amount:N2}",
        _ => $"{Amount:N2} {Currency}"
    };
    
    [JsonPropertyName("exchange_rates")]
    public Dictionary<string, decimal>? ExchangeRates { get; set; }
    
    public MoneyDto() { }
    
    public MoneyDto(decimal amount, string currency = "USD")
    {
        Amount = amount;
        Currency = currency;
    }
    
    /// <summary>
    /// Добавляет курсы валют для конвертации
    /// </summary>
    public void AddExchangeRate(string toCurrency, decimal rate)
    {
        ExchangeRates ??= new Dictionary<string, decimal>();
        ExchangeRates[toCurrency] = rate;
    }
    
    /// <summary>
    /// Возвращает эквивалент в указанной валюте
    /// </summary>
    public MoneyDto ConvertTo(string toCurrency)
    {
        if (Currency == toCurrency) return this;
        
        if (ExchangeRates?.ContainsKey(toCurrency) == true)
        {
            return new MoneyDto(Amount * ExchangeRates[toCurrency], toCurrency);
        }
        
        return this; // Возвращаем исходную сумму, если нет курса
    }
}

