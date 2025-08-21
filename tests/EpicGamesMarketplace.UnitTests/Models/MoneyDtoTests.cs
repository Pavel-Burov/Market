using Microsoft.VisualStudio.TestTools.UnitTesting;
using EpicGamesMarketplace.Application.Common.Models;

namespace EpicGamesMarketplace.UnitTests.Models;

[TestClass]
public class MoneyDtoTests
{
    [TestMethod]
    public void MoneyDto_DefaultConstructor_ShouldSetUSDCurrency()
    {
        // Arrange & Act
        var money = new MoneyDto();
        
        // Assert
        Assert.AreEqual("USD", money.Currency);
        Assert.AreEqual(0m, money.Amount);
    }

    [TestMethod]
    [DataRow(100.50, "USD", "$100.50")]
    [DataRow(1500, "RUB", "1,500 ₽")]
    [DataRow(99.99, "EUR", "€99.99")]
    [DataRow(50, "JPY", "50.00 JPY")]
    public void MoneyDto_Formatted_ShouldFormatCorrectly(double amount, string currency, string expected)
    {
        // Arrange
        var money = new MoneyDto((decimal)amount, currency);
        
        // Act & Assert
        Assert.AreEqual(expected, money.Formatted);
    }

    [TestMethod]
    public void MoneyDto_AddExchangeRate_ShouldAddRate()
    {
        // Arrange
        var money = new MoneyDto(100, "USD");
        
        // Act
        money.AddExchangeRate("RUB", 90);
        
        // Assert
        Assert.IsNotNull(money.ExchangeRates);
        Assert.IsTrue(money.ExchangeRates.ContainsKey("RUB"));
        Assert.AreEqual(90m, money.ExchangeRates["RUB"]);
    }

    [TestMethod]
    public void MoneyDto_ConvertTo_WithValidRate_ShouldConvert()
    {
        // Arrange
        var money = new MoneyDto(100, "USD");
        money.AddExchangeRate("RUB", 90);
        
        // Act
        var converted = money.ConvertTo("RUB");
        
        // Assert
        Assert.AreEqual(9000m, converted.Amount);
        Assert.AreEqual("RUB", converted.Currency);
    }

    [TestMethod]
    public void MoneyDto_ConvertTo_WithoutRate_ShouldReturnSame()
    {
        // Arrange
        var money = new MoneyDto(100, "USD");
        
        // Act
        var converted = money.ConvertTo("EUR");
        
        // Assert
        Assert.AreEqual(money.Amount, converted.Amount);
        Assert.AreEqual(money.Currency, converted.Currency);
    }

    [TestMethod]
    public void MoneyDto_ConvertTo_SameCurrency_ShouldReturnSame()
    {
        // Arrange
        var money = new MoneyDto(100, "USD");
        
        // Act
        var converted = money.ConvertTo("USD");
        
        // Assert
        Assert.AreEqual(money, converted);
    }
}
