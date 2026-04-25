using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Chat.Commands.Models
{
    public class CreateConversationModel : IRequest<Response<G_P2026.Data.DTOs.Chat.ConversationDto>>
    {
        public string OtherUserId { get; set; } = null!;
        public int? SessionId { get; set; }
        /// <summary>Set by the Controller from JWT claims — NOT sent by client.</summary>
        public string? CurrentUserId { get; set; }
    }
}
