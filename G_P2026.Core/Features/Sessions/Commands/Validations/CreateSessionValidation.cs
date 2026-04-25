using FluentValidation;
using G_P2026.Core.Features.Sessions.Commands.Models;

namespace G_P2026.Core.Features.Sessions.Commands.Validations
{
    public class CreateSessionValidation : AbstractValidator<CreateSessionModel>
    {
        public CreateSessionValidation()
        {
            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("Mentor ID is required.");

            RuleFor(x => x.ScheduledTime)
                .GreaterThan(DateTime.UtcNow).WithMessage("Scheduled time must be in the future.");

            RuleFor(x => x.SessionType)
                .MaximumLength(20).WithMessage("Session type must not exceed 20 characters.")
                .When(x => x.SessionType != null);
        }
    }
}
