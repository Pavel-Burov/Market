using EpicGamesMarketplace.Application.Common.Models;
using EpicGamesMarketplace.Domain.Enums;
using FluentValidation;

namespace EpicGamesMarketplace.Application.Common.Validators;

public class CreateAccountListingValidator : AbstractValidator<CreateAccountListingRequest>
{
    public CreateAccountListingValidator()
    {
        RuleFor(x => x.SellerId)
            .NotEmpty()
            .WithMessage("Seller ID is required");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required")
            .MaximumLength(200)
            .WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Description must not exceed 2000 characters");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Account email is required")
            .EmailAddress()
            .WithMessage("Valid email address is required");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Account password is required")
            .MinimumLength(1)
            .WithMessage("Password cannot be empty");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Price must be greater than 0");

        RuleFor(x => x.CategoryId)
            .Must(BeValidCategory)
            .WithMessage("Invalid category ID");

        RuleFor(x => x.AccountId)
            .NotEmpty()
            .WithMessage("Account ID is required");

        // Validate promo code if provided
        RuleFor(x => x.PromoCode)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.PromoCode))
            .WithMessage("Promo code must not exceed 50 characters");

        // Validate Fortnite data consistency
        RuleFor(x => x)
            .Must(HaveConsistentFortniteData)
            .WithMessage("Fortnite item counts must be consistent with total items");

        // Validate screenshots
        RuleForEach(x => x.Screenshots)
            .Must(BeValidUrl)
            .WithMessage("All screenshots must be valid URLs");

        // Validate tags
        RuleForEach(x => x.Tags)
            .NotEmpty()
            .WithMessage("Tags cannot be empty")
            .MaximumLength(50)
            .WithMessage("Tag names must not exceed 50 characters");
    }

    private static bool BeValidCategory(int categoryId)
    {
        return Enum.IsDefined(typeof(AccountCategory), categoryId);
    }

    private static bool HaveConsistentFortniteData(CreateAccountListingRequest request)
    {
        if (request.TotalItems == 0 && request.FortniteValue == 0)
            return true; // No Fortnite data is valid

        var calculatedTotal = request.OutfitCount + request.BackpackCount + 
                             request.PickaxeCount + request.GliderCount + 
                             request.WrapCount + request.EmoteCount;

        // Allow some flexibility in total items calculation
        return Math.Abs(calculatedTotal - request.TotalItems) <= 10;
    }

    private static bool BeValidUrl(string url)
    {
        if (string.IsNullOrEmpty(url))
            return false;

        return Uri.TryCreate(url, UriKind.Absolute, out var result) &&
               (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }
}