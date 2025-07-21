using EpicGamesMarketplace.Application.Common.Models;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetUserByIdAsync(Guid userId);
    Task<UserDto?> GetUserByEmailAsync(string email);
    Task<UserProfileDto?> GetUserProfileAsync(Guid userId);
    Task<UserProfileDto> UpdateUserProfileAsync(Guid userId, UpdateUserProfileRequest request);
    Task<bool> UpdateUserBalanceAsync(Guid userId, decimal amount);
    Task<decimal> GetUserBalanceAsync(Guid userId);
    Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);
    Task<bool> UpdateUserRoleAsync(Guid userId, string role);
}