namespace EpicGamesMarketplace.Application.Common.Models;

public class FortniteAccountDataDto
{
    public decimal FortniteValue { get; set; }
    public int TotalItems { get; set; }
    public int OutfitCount { get; set; }
    public int BackpackCount { get; set; }
    public int PickaxeCount { get; set; }
    public int GliderCount { get; set; }
    public int WrapCount { get; set; }
    public int EmoteCount { get; set; }
    public Dictionary<string, int> TypeCounts { get; set; } = new Dictionary<string, int>();
    public List<FortniteItemDto> Items { get; set; } = new List<FortniteItemDto>();
}