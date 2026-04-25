using FluentValidation;
using G_P2026.Core.Features.Sessions.Commands.Models;

namespace G_P2026.Core.Features.Sessions.Commands.Validations
{
    public class CompleteSessionValidation : AbstractValidator<CompleteSessionModel>
    {
        public CompleteSessionValidation()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0).WithMessage("Session ID must be greater than 0.");

            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("Mentor ID is required.");
        }
    }
}
