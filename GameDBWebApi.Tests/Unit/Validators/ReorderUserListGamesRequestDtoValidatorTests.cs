using FluentAssertions;
using GameDBWebApi.DTOs.List;
using GameDBWebApi.DTOs.Validators;

namespace GameDBWebApi.Tests.Unit.Validators;

public class ReorderUserListGamesRequestDtoValidatorTests
{
    private readonly ReorderUserListGamesRequestDtoValidator _validator = new();

    [Fact]
    public void Validate_PositiveGameIds_IsValid()
    {
        var result = _validator.Validate(new ReorderUserListGamesRequestDto { GameIds = [3, 8] });

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_NonPositiveGameId_IsInvalid(int gameId)
    {
        var result = _validator.Validate(new ReorderUserListGamesRequestDto { GameIds = [gameId] });

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(error => error.PropertyName == "GameIds[0]");
    }

    [Fact]
    public void Validate_NullGameIds_IsInvalid()
    {
        var result = _validator.Validate(new ReorderUserListGamesRequestDto { GameIds = null! });

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error => error.PropertyName == nameof(ReorderUserListGamesRequestDto.GameIds));
    }
}
