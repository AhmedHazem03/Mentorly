using FluentValidation;
using G_P2026.Core.Features.Tracks.Queries.Models;

namespace G_P2026.Core.Features.Tracks.Queries.Validations
{
    public class GetTrackByIdValidation : AbstractValidator<GetTrackByIdModel>
    {
        public GetTrackByIdValidation()
        {
            RuleFor(x => x.TrackId)
                .GreaterThan(0).WithMessage("Track ID must be greater than 0");
        }
    }
}
