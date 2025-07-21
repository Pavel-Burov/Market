using EpicGamesMarketplace.Application.Common.Models;
using FluentValidation;

namespace EpicGamesMarketplace.Application.Common.Validators;

public class DepositRequestValidator : AbstractValidator<DepositRequest>
{
    public DepositRequestValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than 0")
            .LessThanOrEqualTo(10000)
            .WithMessage("Amount must not exceed $10,000");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty()
            .WithMessage("Payment method is required")
            .MaximumLength(50)
            .WithMessage("Payment method must not exceed 50 characters");

        RuleFor(x => x.PaymentReference)
            .MaximumLength(200)
            .When(x => !string.IsNullOrEmpty(x.PaymentReference))
            .WithMessage("Payment reference must not exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Description))
            .WithMessage("Description must not exceed 500 characters");
    }
}