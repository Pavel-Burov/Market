using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Enums;
using FluentValidation;

namespace EpicGamesMarketplace.Application.Common.Validators;

public class SearchRequestValidator : AbstractValidator<SearchRequest>
{
    private static readonly string[] ValidSortFields = { "CreatedAt", "Price", "Title", "UpdatedAt" };
    private static readonly string[] ValidSortOrders = { "asc", "desc" };

    public SearchRequestValidator()
    {
        RuleFor(x => x.Query)
            .MaximumLength(200)
            .When(x => !string.IsNullOrEmpty(x.Query))
            .WithMessage("Search query must not exceed 200 characters");

        RuleFor(x => x.Category)
            .Must(BeValidCategory)
            .When(x => x.Category.HasValue)
            .WithMessage("Invalid category");

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinPrice.HasValue)
            .WithMessage("Minimum price must be greater than or equal to 0");

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxPrice.HasValue)
            .WithMessage("Maximum price must be greater than or equal to 0")
            .GreaterThanOrEqualTo(x => x.MinPrice)
            .When(x => x.MaxPrice.HasValue && x.MinPrice.HasValue)
            .WithMessage("Maximum price must be greater than or equal to minimum price");

        RuleFor(x => x.Status)
            .Must(BeValidStatus)
            .When(x => x.Status.HasValue)
            .WithMessage("Invalid status");

        RuleFor(x => x.SortBy)
            .Must(BeValidSortField)
            .When(x => !string.IsNullOrEmpty(x.SortBy))
            .WithMessage($"Sort field must be one of: {string.Join(", ", ValidSortFields)}");

        RuleFor(x => x.SortOrder)
            .Must(BeValidSortOrder)
            .When(x => !string.IsNullOrEmpty(x.SortOrder))
            .WithMessage($"Sort order must be one of: {string.Join(", ", ValidSortOrders)}");

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100");
    }

    private static bool BeValidCategory(AccountCategory? category)
    {
        return category.HasValue && Enum.IsDefined(typeof(AccountCategory), category.Value);
    }

    private static bool BeValidStatus(AccountStatus? status)
    {
        return status.HasValue && Enum.IsDefined(typeof(AccountStatus), status.Value);
    }

    private static bool BeValidSortField(string? sortBy)
    {
        return string.IsNullOrEmpty(sortBy) || ValidSortFields.Contains(sortBy, StringComparer.OrdinalIgnoreCase);
    }

    private static bool BeValidSortOrder(string? sortOrder)
    {
        return string.IsNullOrEmpty(sortOrder) || ValidSortOrders.Contains(sortOrder, StringComparer.OrdinalIgnoreCase);
    }
}