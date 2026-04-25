using FluentValidation;
using G_P2026.Core.Features.Chat.Commands.Models;

namespace G_P2026.Core.Features.Chat.Commands.Validations
{
    public class CreateConversationValidation : AbstractValidator<CreateConversationModel>
    {
        public CreateConversationValidation()
        {
            RuleFor(x => x.OtherUserId)
                .NotEmpty().WithMessage("OtherUserId is required.");

            RuleFor(x => x.CurrentUserId)
                .NotEmpty().WithMessage("CurrentUserId is required.")
                .NotEqual(x => x.OtherUserId).WithMessage("Cannot start a conversation with yourself.");
        }
    }
}
