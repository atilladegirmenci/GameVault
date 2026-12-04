using FluentAssertions;
using GameDBWebApi.DTOs.Game;
using GameDBWebApi.DTOs.Validators;

namespace GameDBWebApi.Tests.Unit.Validators;

public class GameCatalogFilterValidatorTests
{
    private readonly GameCatalogFilterValidator _validator = new();

    [Fact]
    public void Validate_PositiveIds_IsValid()
    {
        var result = _validator.Validate(new GameCatalogFilter
        {
            GenreIds = [1, 2],
            ThemeIds = [3],
            PlatformIds = [4, 5]
        });

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_NonPositiveIds_AcrossFiltersAreInvalid(int invalidId)
    {
        var result = _validator.Validate(new GameCatalogFilter
        {
            GenreIds = [invalidId],
            ThemeIds = [invalidId],
            PlatformIds = [invalidId]
        });

        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(3);
    }
}
