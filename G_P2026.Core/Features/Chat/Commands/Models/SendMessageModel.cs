using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Chat.Commands.Models
{
    public class SendMessageModel : IRequest<Response<G_P2026.Data.DTOs.Chat.MessageDto>>
    {
        public int ConversationId { get; set; }
        public string? Content { get; set; }
        public string MessageType { get; set; } = "Text";
        public string? AttachmentUrl { get; set; }
        public string? AttachmentName { get; set; }
        public Guid? ClientMessageId { get; set; }
        /// <summary>Set by the Controller from JWT claims — NOT sent by client.</summary>
        public string? SenderId { get; set; }
    }
}
