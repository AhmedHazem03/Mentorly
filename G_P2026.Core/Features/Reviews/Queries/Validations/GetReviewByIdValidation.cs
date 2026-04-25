using FluentValidation;
using G_P2026.Core.Features.Reviews.Queries.Models;

namespace G_P2026.Core.Features.Reviews.Queries.Validations
{
    public class GetReviewByIdValidation : AbstractValidator<GetReviewByIdModel>
    {
        public GetReviewByIdValidation()
        {
            RuleFor(x => x.ReviewId)
                .GreaterThan(0).WithMessage("ReviewId must be greater than 0.");
        }
    }
}
