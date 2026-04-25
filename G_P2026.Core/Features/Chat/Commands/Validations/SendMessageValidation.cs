using FluentValidation;
using G_P2026.Core.Features.Chat.Commands.Models;

namespace G_P2026.Core.Features.Chat.Commands.Validations
{
    public class SendMessageValidation : AbstractValidator<SendMessageModel>
    {
        public SendMessageValidation()
        {
            RuleFor(x => x.ConversationId)
                .GreaterThan(0).WithMessage("ConversationId is required.");

            RuleFor(x => x.SenderId)
                .NotEmpty().WithMessage("SenderId is required.");

            RuleFor(x => x.MessageType)
                .Must(t => t == "Text" || t == "File" || t == "Image")
                .WithMessage("MessageType must be Text, File, or Image.");

            // Text messages must have content
            When(x => x.MessageType == "Text", () =>
            {
                RuleFor(x => x.Content)
                    .NotEmpty().WithMessage("Content is required for text messages.")
                    .MaximumLength(5000).WithMessage("Message content cannot exceed 5000 characters.");
            });

            // File/Image messages must have an attachment URL
            When(x => x.MessageType != "Text", () =>
            {
                RuleFor(x => x.AttachmentUrl)
                    .NotEmpty().WithMessage("AttachmentUrl is required for file/image messages.");
            });
        }
    }
}
