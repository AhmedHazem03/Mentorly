using FluentValidation;
using G_P2026.Core.Features.Reviews.Commands.Models;

namespace G_P2026.Core.Features.Reviews.Commands.Validations
{
    public class CreateReviewValidation : AbstractValidator<CreateReviewModel>
    {
        public CreateReviewValidation()
        {
            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("MentorId is required.");

            RuleFor(x => x.Rating)
                .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");

            RuleFor(x => x.Comment)
                .MaximumLength(1000).WithMessage("Comment must not exceed 1000 characters.")
                .When(x => x.Comment != null);
        }
    }
}
