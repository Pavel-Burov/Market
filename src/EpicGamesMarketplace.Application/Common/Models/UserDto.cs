namespace EpicGamesMarketplace.Application.Common.Models;

public class UserDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public bool IsInfluencer { get; set; }
    public decimal CommissionRate { get; set; }
    public DateTime CreatedAt { get; set; }
    public UserProfileDto? Profile { get; set; }
}