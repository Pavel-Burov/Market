using EpicGamesMarketplace.Application.Common.Models;
using FluentValidation;

namespace EpicGamesMarketplace.Application.Common.Validators;

public class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequest>
{
    public RefreshTokenRequestValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage("Refresh token is required");
    }
}