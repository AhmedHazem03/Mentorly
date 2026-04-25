using FluentValidation;
using G_P2026.Core.Features.Tracks.Queries.Models;

namespace G_P2026.Core.Features.Tracks.Queries.Validations
{
    public class GetTrackMentorsValidation : AbstractValidator<GetTrackMentorsModel>
    {
        public GetTrackMentorsValidation()
        {
            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("Track ID must be greater than 0");
        }
    }
}
