using System.ComponentModel.DataAnnotations;

namespace EpicGamesMarketplace.Application.Common.Models;

public class ForgotPasswordRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}