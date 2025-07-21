using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;

namespace EpicGamesMarketplace.Infrastructure.Identity;

public class RoleManagementService : IRoleManagementService
{
    private readonly IUserRepository _userRepository;

    public RoleManagementService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> AssignRoleAsync(Guid userId, UserRole role)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.Role = role;
            await _userRepository.UpdateAsync(user);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> RemoveRoleAsync(Guid userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            // Reset to default buyer role
            user.Role = UserRole.Buyer;
            await _userRepository.UpdateAsync(user);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<UserRole?> GetUserRoleAsync(Guid userId)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            return user?.Role;
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> HasRoleAsync(Guid userId, UserRole role)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            return user?.Role == role;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> SetInfluencerStatusAsync(Guid userId, bool isInfluencer, decimal commissionRate = 0m)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            user.IsInfluencer = isInfluencer;
            user.CommissionRate = isInfluencer ? commissionRate : 0m;
            
            await _userRepository.UpdateAsync(user);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<User>> GetUsersByRoleAsync(UserRole role)
    {
        try
        {
            // This would need to be implemented in the UserRepository
            // For now, we'll return an empty list as a placeholder
            return new List<User>();
        }
        catch
        {
            return new List<User>();
        }
    }

    public async Task<bool> CanUserAccessResourceAsync(Guid userId, string resource)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            // Define resource access rules based on roles
            return resource.ToLower() switch
            {
                "admin" => user.Role == UserRole.Admin,
                "seller" => user.Role == UserRole.Seller || user.Role == UserRole.Admin,
                "buyer" => user.Role == UserRole.Buyer || user.Role == UserRole.Seller || user.Role == UserRole.Admin,
                "influencer" => user.IsInfluencer,
                _ => false
            };
        }
        catch
        {
            return false;
        }
    }
}