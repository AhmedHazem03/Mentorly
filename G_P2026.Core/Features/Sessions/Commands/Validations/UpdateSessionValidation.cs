using FluentValidation;
using G_P2026.Core.Features.Sessions.Commands.Models;

namespace G_P2026.Core.Features.Sessions.Commands.Validations
{
    public class UpdateSessionValidation : AbstractValidator<UpdateSessionModel>
    {
        public UpdateSessionValidation()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0).WithMessage("Session ID must be greater than 0.");

            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("Mentor ID is required.");

            RuleFor(x => x.SessionType)
                .MaximumLength(20).WithMessage("Session type must not exceed 20 characters.")
                .When(x => x.SessionType != null);
        }
    }
}
