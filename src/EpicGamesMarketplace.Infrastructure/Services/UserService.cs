using BCrypt.Net;
using EpicGamesMarketplace.Application.Common.Interfaces;
using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Common;
using EpicGamesMarketplace.Domain.Entities;
using EpicGamesMarketplace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EpicGamesMarketplace.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IApplicationDbContext _context;

    public UserService(IUserRepository userRepository, IApplicationDbContext context)
    {
        _userRepository = userRepository;
        _context = context;
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return null;

        return MapToUserDto(user);
    }

    public async Task<UserDto?> GetUserByEmailAsync(string email)
    {
        var user = await _context.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
            return null;

        return MapToUserDto(user);
    }

    public async Task<UserProfileDto?> GetUserProfileAsync(Guid userId)
    {
        var profile = await _context.UserProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (profile == null)
            return null;

        return MapToUserProfileDto(profile);
    }

    public async Task<UserProfileDto> UpdateUserProfileAsync(Guid userId, UpdateUserProfileRequest request)
    {
        var user = await _context.Users
            .Include(u => u.Profile)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new ArgumentException("User not found");

        // Create profile if it doesn't exist
        if (user.Profile == null)
        {
            user.Profile = new UserProfile
            {
                UserId = userId
            };
            _context.UserProfiles.Add(user.Profile);
        }

        // Update profile properties
        user.Profile.FirstName = request.FirstName;
        user.Profile.LastName = request.LastName;
        user.Profile.DisplayName = request.DisplayName;
        user.Profile.PhoneNumber = request.PhoneNumber;
        user.Profile.Country = request.Country;
        user.Profile.City = request.City;
        user.Profile.AvatarUrl = request.AvatarUrl;
        user.Profile.DateOfBirth = request.DateOfBirth;

        await _context.SaveChangesAsync();

        return MapToUserProfileDto(user.Profile);
    }

    public async Task<bool> UpdateUserBalanceAsync(Guid userId, decimal amount)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return false;

        user.Balance += amount;
        
        // Prevent negative balance
        if (user.Balance < 0)
            return false;

        await _userRepository.UpdateAsync(user);
        return true;
    }

    public async Task<decimal> GetUserBalanceAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        return user?.Balance ?? 0m;
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return false;

        // Verify current password
        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
            return false;

        // Validate new password length (requirement 1.4)
        if (request.NewPassword.Length < 8)
            return false;

        // Update password
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        await _userRepository.UpdateAsync(user);

        return true;
    }

    public async Task<bool> UpdateUserRoleAsync(Guid userId, string role)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return false;

        if (!Enum.TryParse<UserRole>(role, true, out var userRole))
            return false;

        user.Role = userRole;
        await _userRepository.UpdateAsync(user);

        return true;
    }

    private static UserDto MapToUserDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role.ToString(),
            Balance = user.Balance,
            IsInfluencer = user.IsInfluencer,
            CommissionRate = user.CommissionRate,
            CreatedAt = user.CreatedAt,
            Profile = user.Profile != null ? MapToUserProfileDto(user.Profile) : null
        };
    }

    private static UserProfileDto MapToUserProfileDto(UserProfile profile)
    {
        return new UserProfileDto
        {
            Id = profile.Id,
            UserId = profile.UserId,
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            DisplayName = profile.DisplayName,
            PhoneNumber = profile.PhoneNumber,
            Country = profile.Country,
            City = profile.City,
            AvatarUrl = profile.AvatarUrl,
            DateOfBirth = profile.DateOfBirth,
            EmailVerified = profile.EmailVerified,
            PhoneVerified = profile.PhoneVerified
        };
    }
}