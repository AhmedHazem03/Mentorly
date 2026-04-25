using FluentValidation;
using G_P2026.Core.Features.Tracks.Commands.Models;

namespace G_P2026.Core.Features.Tracks.Commands.Validations
{
    public class AddMentorToTrackValidation : AbstractValidator<AddMentorToTrackModel>
    {
        public AddMentorToTrackValidation()
        {
            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("Track ID must be greater than 0");

            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("Mentor ID is required");
        }
    }
}
