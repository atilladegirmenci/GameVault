
using FluentValidation;
using GameDBWebApi.DTOs.Game;

namespace GameDBWebApi.DTOs.Validators
{
    public class UpsertGameStatusDtoValidator : AbstractValidator<UpsertGameStatusDto>
    {
        public UpsertGameStatusDtoValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum()
                .WithMessage("Invalid game status.");
        }
    }
}
