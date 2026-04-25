using FluentValidation;
using G_P2026.Core.Features.Tracks.Commands.Models;

namespace G_P2026.Core.Features.Tracks.Commands.Validations
{
    public class DeleteTrackValidation : AbstractValidator<DeleteTrackModel>
    {
        public DeleteTrackValidation()
        {
            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("Track ID must be greater than 0");
        }
    }
}
