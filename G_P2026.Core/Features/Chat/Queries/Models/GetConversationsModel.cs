using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Chat.Queries.Models
{
    public class GetConversationsModel : IRequest<Response<List<G_P2026.Data.DTOs.Chat.ConversationDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        /// <summary>Set by the Controller from JWT claims — NOT sent by client.</summary>
        public string? UserId { get; set; }
    }
}
