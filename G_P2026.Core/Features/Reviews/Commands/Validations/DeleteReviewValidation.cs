using FluentValidation;
using G_P2026.Core.Features.Reviews.Commands.Models;

namespace G_P2026.Core.Features.Reviews.Commands.Validations
{
    public class DeleteReviewValidation : AbstractValidator<DeleteReviewModel>
    {
        public DeleteReviewValidation()
        {
            RuleFor(x => x.ReviewId)
                .GreaterThan(0).WithMessage("ReviewId must be greater than 0.");

            RuleFor(x => x.StudentId)
                .NotEmpty().WithMessage("StudentId is required.");
        }
    }
}
