namespace EpicGamesMarketplace.Application.Common.Models;

public class EpicAccountDataDto
{
    public string AccountId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal TotalValue { get; set; }
    public int TotalGames { get; set; }
    public List<string> Games { get; set; } = new List<string>();
    public List<string> EpicGamesTitles { get; set; } = new List<string>();
    public decimal TotalCostRub { get; set; }
    public decimal TotalCostUsd { get; set; }
    public string FormattedTotalRub { get; set; } = string.Empty;
    public string FormattedTotalUsd { get; set; } = string.Empty;
}