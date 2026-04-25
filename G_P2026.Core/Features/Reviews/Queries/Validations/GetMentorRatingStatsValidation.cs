using FluentValidation;
using G_P2026.Core.Features.Reviews.Queries.Models;

namespace G_P2026.Core.Features.Reviews.Queries.Validations
{
    public class GetMentorRatingStatsValidation : AbstractValidator<GetMentorRatingStatsModel>
    {
        public GetMentorRatingStatsValidation()
        {
            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("MentorId is required.");
        }
    }
}
