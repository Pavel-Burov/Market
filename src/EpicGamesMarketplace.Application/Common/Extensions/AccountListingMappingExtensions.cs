using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Entities;

namespace EpicGamesMarketplace.Application.Common.Extensions;

/// <summary>
/// Расширения для маппинга AccountListing в плоскую структуру DTO
/// </summary>
public static class AccountListingMappingExtensions
{
    /// <summary>
    /// Преобразует AccountListing в плоскую структуру FlatAccountListingDto без паролей
    /// </summary>
    public static FlatAccountListingDto ToFlatDto(this AccountListing accountListing)
    {
        return ToFlatDtoInternal(accountListing);
    }

    /// <summary>
    /// Преобразует AccountListingDto в плоскую структуру FlatAccountListingDto без паролей
    /// </summary>
    public static FlatAccountListingDto ToFlatDto(this AccountListingDto accountListingDto)
    {
        var dto = new FlatAccountListingDto
        {
            // Базовые данные листинга
            Id = accountListingDto.Id,
            SellerId = accountListingDto.Seller?.Id ?? Guid.Empty,
            Title = accountListingDto.Title,
            Description = accountListingDto.Description,
            Price = accountListingDto.Price.Amount, // Извлекаем Amount из MoneyDto
            Currency = "USD", // Фиксированная валюта USD
            Category = accountListingDto.Category,
            Status = accountListingDto.Status,
            IsNegotiable = accountListingDto.IsNegotiable,
            IsFeatured = accountListingDto.IsFeatured,
            
            // Данные аккаунта (без паролей)
            TotalValue = accountListingDto.Price.Amount, // Используем цену как total value
            IsVerified = accountListingDto.Metadata?.VerificationStatus == "verified",
            ProcessingStatus = accountListingDto.Metadata?.VerificationStatus ?? "pending",
            
            // Даты
            CreatedAt = accountListingDto.CreatedAt,
            UpdatedAt = accountListingDto.UpdatedAt
        };

        // Данные Fortnite (если есть)
        if (accountListingDto.AccountData?.Fortnite != null)
        {
            var fortnite = accountListingDto.AccountData.Fortnite;
            dto.FortniteValue = fortnite.Value?.Amount ?? 0;
            dto.TotalItems = fortnite.TotalItems;
            dto.TypeCounts = fortnite.ItemCounts ?? new Dictionary<string, int>();
            dto.Items = fortnite.Items ?? new List<FortniteItemDto>();
            
            // Извлекаем counts из ItemCounts если доступно
            dto.OutfitCount = fortnite.ItemCounts?.GetValueOrDefault("outfit", 0) ?? 0;
            dto.BackpackCount = fortnite.ItemCounts?.GetValueOrDefault("backpack", 0) ?? 0;
            dto.PickaxeCount = fortnite.ItemCounts?.GetValueOrDefault("pickaxe", 0) ?? 0;
            dto.GliderCount = fortnite.ItemCounts?.GetValueOrDefault("glider", 0) ?? 0;
            dto.WrapCount = fortnite.ItemCounts?.GetValueOrDefault("wrap", 0) ?? 0;
            dto.EmoteCount = fortnite.ItemCounts?.GetValueOrDefault("emote", 0) ?? 0;
        }

        // Данные Epic Games (если есть)
        if (accountListingDto.AccountData?.EpicGames != null)
        {
            var epic = accountListingDto.AccountData.EpicGames;
            dto.EpicGamesValue = epic.Value?.Amount ?? 0;
            dto.TotalGames = epic.TotalGames;
            dto.Games = epic.Games?.Select(g => g.Title).ToList() ?? new List<string>();
            dto.EpicGamesTitles = epic.Games?.Select(g => g.Title).ToList() ?? new List<string>();
        }

        // Screenshots и Tags берем из соответствующих полей DTO
        dto.Screenshots = accountListingDto.Media?.Screenshots?.Select(s => s.Url).ToList() ?? new List<string>();
        dto.Tags = accountListingDto.Metadata?.Tags?.ToList() ?? new List<string>();

        return dto;
    }

    /// <summary>
    /// Внутренний метод для преобразования AccountListing
    /// </summary>
    private static FlatAccountListingDto ToFlatDtoInternal(AccountListing accountListing)
    {
        var dto = new FlatAccountListingDto
        {
            // Базовые данные листинга
            Id = accountListing.Id,
            SellerId = accountListing.SellerId,
            Title = accountListing.Title,
            Description = accountListing.Description,
            Price = accountListing.Price,
            Currency = "USD", // Фиксированная валюта USD
            Category = accountListing.Category.ToString(),
            Status = accountListing.Status.ToString(),
            IsNegotiable = accountListing.IsNegotiable,
            IsFeatured = accountListing.IsFeatured,
            
            // Данные аккаунта (без паролей)
            AccountId = accountListing.AccountId,
            Email = accountListing.AccountEmail, // Показываем email но не пароли
            TotalValue = accountListing.TotalValue,
            IsVerified = accountListing.IsVerified,
            ProcessingStatus = accountListing.ProcessingStatus,
            
            // Даты
            CreatedAt = accountListing.CreatedAt,
            UpdatedAt = accountListing.UpdatedAt,
            VerifiedAt = accountListing.VerifiedAt,
            ProcessedAt = accountListing.ProcessedAt,
            SoldAt = accountListing.SoldAt
        };

        // Данные Fortnite (если есть)
        if (accountListing.FortniteData != null)
        {
            dto.FortniteValue = accountListing.FortniteData.FortniteValue;
            dto.OutfitCount = accountListing.FortniteData.OutfitCount;
            dto.BackpackCount = accountListing.FortniteData.BackpackCount;
            dto.PickaxeCount = accountListing.FortniteData.PickaxeCount;
            dto.GliderCount = accountListing.FortniteData.GliderCount;
            dto.WrapCount = accountListing.FortniteData.WrapCount;
            dto.EmoteCount = accountListing.FortniteData.EmoteCount;
            dto.TotalItems = accountListing.FortniteData.TotalItems;
            dto.TypeCounts = accountListing.FortniteData.TypeCounts ?? new Dictionary<string, int>();
            
            // Преобразуем Items в DTO
            if (accountListing.FortniteData.Items != null)
            {
                dto.Items = accountListing.FortniteData.Items.Select(item => new FortniteItemDto
                {
                    Id = item.Id.ToString(),
                    Name = item.Name,
                    Rarity = item.Rarity,
                    Type = item.Type,
                    IconUrl = item.IconUrl,
                    Description = item.Description
                }).ToList();
            }
        }

        // Данные Epic Games (если есть)
        if (accountListing.EpicData != null)
        {
            dto.EpicGamesValue = accountListing.EpicData.TotalValue; // Используем TotalValue вместо EpicGamesValue
            dto.TotalGames = accountListing.EpicData.TotalGames;
            dto.Games = accountListing.EpicData.Games?.ToList() ?? new List<string>();
            dto.EpicGamesTitles = accountListing.EpicData.EpicGamesTitles?.ToList() ?? new List<string>();
        }

        // Screenshots (если есть)
        if (accountListing.Screenshots != null)
        {
            dto.Screenshots = accountListing.Screenshots.OrderBy(s => s.Order).Select(s => s.Url).ToList();
        }

        // Tags (если есть)
        if (accountListing.Tags != null)
        {
            dto.Tags = accountListing.Tags.Select(t => t.Name).ToList();
        }

        return dto;
    }

    /// <summary>
    /// Преобразует список AccountListing в пагинированный ответ с плоской структурой
    /// </summary>
    public static FlatPaginatedResponseDto ToFlatPaginatedDto(
        this IEnumerable<AccountListing> accountListings,
        int totalCount,
        int page,
        int pageSize)
    {
        var items = accountListings.Select(a => a.ToFlatDto()).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new FlatPaginatedResponseDto
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            HasNextPage = page < totalPages,
            HasPreviousPage = page > 1
        };
    }

    /// <summary>
    /// Преобразует список AccountListingDto в пагинированный ответ с плоской структурой
    /// </summary>
    public static FlatPaginatedResponseDto ToFlatPaginatedDto(
        this IEnumerable<AccountListingDto> accountListingDtos,
        int totalCount,
        int page,
        int pageSize)
    {
        var items = accountListingDtos.Select(a => a.ToFlatDto()).ToList();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new FlatPaginatedResponseDto
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            HasNextPage = page < totalPages,
            HasPreviousPage = page > 1
        };
    }
}
