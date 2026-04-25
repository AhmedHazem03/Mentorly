using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Chat.Queries.Models
{
    public class GetMessagesAfterModel : IRequest<Response<List<G_P2026.Data.DTOs.Chat.MessageDto>>>
    {
        public int ConversationId { get; set; }
        public int AfterMessageId { get; set; }
        public int Take { get; set; } = 100;
        /// <summary>Set by the Controller from JWT claims — NOT sent by client.</summary>
        public string? UserId { get; set; }
    }
}
