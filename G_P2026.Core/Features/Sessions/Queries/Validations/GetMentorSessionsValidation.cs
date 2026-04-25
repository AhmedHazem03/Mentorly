using FluentValidation;
using G_P2026.Core.Features.Sessions.Queries.Models;

namespace G_P2026.Core.Features.Sessions.Queries.Validations
{
    public class GetMentorSessionsValidation : AbstractValidator<GetMentorSessionsModel>
    {
        public GetMentorSessionsValidation()
        {
            RuleFor(x => x.MentorId)
                .NotEmpty().WithMessage("Mentor ID is required.");
        }
    }
}
