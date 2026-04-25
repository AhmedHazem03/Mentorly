using FluentValidation;
using G_P2026.Core.Features.Tracks.Commands.Models;

namespace G_P2026.Core.Features.Tracks.Commands.Validations
{
    public class UpdateTrackValidation : AbstractValidator<UpdateTrackModel>
    {
        public UpdateTrackValidation()
        {
            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("Track ID must be greater than 0");

            RuleFor(x => x.Name)
                .MaximumLength(100).WithMessage("Track name must not exceed 100 characters")
                .When(x => x.Name != null);

            RuleFor(x => x.Type)
                .MaximumLength(20).WithMessage("Track type must not exceed 20 characters")
                .When(x => x.Type != null);
        }
    }
}
