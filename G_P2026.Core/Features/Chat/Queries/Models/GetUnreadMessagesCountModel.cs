using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Chat.Queries.Models
{
    public class GetUnreadMessagesCountModel : IRequest<Response<int>>
    {
        /// <summary>Set by the Controller from JWT claims — NOT sent by client.</summary>
        public string? UserId { get; set; }
    }
}
