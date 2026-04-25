using FluentValidation;
using G_P2026.Core.Features.Sessions.Commands.Models;

namespace G_P2026.Core.Features.Sessions.Commands.Validations
{
    public class CancelSessionValidation : AbstractValidator<CancelSessionModel>
    {
        public CancelSessionValidation()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0).WithMessage("Session ID must be greater than 0.");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required.");
        }
    }
}
