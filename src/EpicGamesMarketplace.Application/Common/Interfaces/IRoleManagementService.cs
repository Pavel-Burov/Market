using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Application.Common.Interfaces;

public interface IRoleManagementService
{
    Task<bool> AssignRoleAsync(Guid userId, UserRole role);
    Task<bool> RemoveRoleAsync(Guid userId);
    Task<UserRole?> GetUserRoleAsync(Guid userId);
    Task<bool> HasRoleAsync(Guid userId, UserRole role);
    Task<bool> SetInfluencerStatusAsync(Guid userId, bool isInfluencer, decimal commissionRate = 0m);
    Task<List<User>> GetUsersByRoleAsync(UserRole role);
    Task<bool> CanUserAccessResourceAsync(Guid userId, string resource);
}