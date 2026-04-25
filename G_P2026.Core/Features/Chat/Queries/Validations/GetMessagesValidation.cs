using FluentValidation;
using G_P2026.Core.Features.Chat.Queries.Models;

namespace G_P2026.Core.Features.Chat.Queries.Validations
{
    public class GetMessagesValidation : AbstractValidator<GetMessagesModel>
    {
        public GetMessagesValidation()
        {
            RuleFor(x => x.ConversationId)
                .GreaterThan(0).WithMessage("ConversationId must be greater than 0.");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required.");

            RuleFor(x => x.Take)
                .GreaterThan(0).WithMessage("Take must be greater than 0.")
                .LessThanOrEqualTo(100).WithMessage("Take cannot exceed 100 messages per request.");

            When(x => x.BeforeMessageId.HasValue, () =>
            {
                RuleFor(x => x.BeforeMessageId!.Value)
                    .GreaterThan(0).WithMessage("BeforeMessageId must be greater than 0.");
            });
        }
    }
}
