using FluentValidation;
using G_P2026.Core.Features.Sessions.Queries.Models;

namespace G_P2026.Core.Features.Sessions.Queries.Validations
{
    public class GetSessionByIdValidation : AbstractValidator<GetSessionByIdModel>
    {
        public GetSessionByIdValidation()
        {
            RuleFor(x => x.SessionId)
                .GreaterThan(0).WithMessage("Session ID must be greater than 0.");
        }
    }
}
