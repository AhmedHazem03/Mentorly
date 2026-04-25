using FluentValidation;
using G_P2026.Core.Features.Tracks.Commands.Models;

namespace G_P2026.Core.Features.Tracks.Commands.Validations
{
    public class CreateTrackValidation : AbstractValidator<CreateTrackModel>
    {
        public CreateTrackValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Track name is required")
                .MaximumLength(100).WithMessage("Track name must not exceed 100 characters");

            RuleFor(x => x.Type)
                .NotEmpty().WithMessage("Track type is required")
                .MaximumLength(20).WithMessage("Track type must not exceed 20 characters");
        }
    }
}
