using FluentValidation;
using G_P2026.Core.Features.Reviews.Queries.Models;

namespace G_P2026.Core.Features.Reviews.Queries.Validations
{
    public class GetMentorReviewsValidation : AbstractValidator<GetMentorReviewsModel>
    {
        public GetMentorReviewsValidation()
        {
            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("MentorId is required.");

            RuleFor(x => x.PageNumber)
                .GreaterThan(0).WithMessage("PageNumber must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50).WithMessage("PageSize must be between 1 and 50.");
        }
    }
}
