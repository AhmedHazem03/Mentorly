using FluentValidation;
using G_P2026.Core.Features.Reviews.Commands.Models;

namespace G_P2026.Core.Features.Reviews.Commands.Validations
{
    public class UpdateReviewValidation : AbstractValidator<UpdateReviewModel>
    {
        public UpdateReviewValidation()
        {
            RuleFor(x => x.ReviewId)
                .GreaterThan(0).WithMessage("ReviewId must be greater than 0.");

            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.")
                .When(x => x.Rating.HasValue);

            RuleFor(x => x.Comment)
                .MaximumLength(1000).WithMessage("Comment must not exceed 1000 characters.")
                .When(x => x.Comment != null);
        }
    }
}
