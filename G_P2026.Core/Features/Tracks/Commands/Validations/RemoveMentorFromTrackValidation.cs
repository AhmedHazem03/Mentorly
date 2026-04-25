using FluentValidation;
using G_P2026.Core.Features.Tracks.Commands.Models;

namespace G_P2026.Core.Features.Tracks.Commands.Validations
{
    public class RemoveMentorFromTrackValidation : AbstractValidator<RemoveMentorFromTrackModel>
    {
        public RemoveMentorFromTrackValidation()
        {
            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("Track ID must be greater than 0");

            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("Mentor ID is required");
        }
    }
}
