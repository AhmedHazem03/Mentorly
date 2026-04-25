using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Chat.Commands.Models
{
    public class MarkMessagesReadModel : IRequest<Response<bool>>
    {
        public int ConversationId { get; set; }
        /// <summary>Set by the Controller or Hub from JWT claims — NOT sent by client.</summary>
        public string? UserId { get; set; }
    }
}
