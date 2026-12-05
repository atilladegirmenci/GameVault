using FluentValidation;
using GameDBWebApi.DTOs.Game;

namespace GameDBWebApi.DTOs.Validators;

public sealed class GameCatalogFilterValidator : AbstractValidator<GameCatalogFilter>
{
    public GameCatalogFilterValidator()
    {
        RuleForEach(filter => filter.GenreIds)
            .GreaterThan(0)
            .WithMessage("Genre IDs must be positive integers.");
        RuleForEach(filter => filter.ThemeIds)
            .GreaterThan(0)
            .WithMessage("Theme IDs must be positive integers.");
        RuleForEach(filter => filter.PlatformIds)
            .GreaterThan(0)
            .WithMessage("Platform IDs must be positive integers.");
    }
}
