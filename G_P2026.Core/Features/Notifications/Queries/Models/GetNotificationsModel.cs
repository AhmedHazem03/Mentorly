using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Notifications.Queries.Models
{
    public class GetNotificationsModel : IRequest<Response<List<G_P2026.Data.DTOs.Chat.NotificationDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        /// <summary>Set by the Controller from JWT claims.</summary>
        public string UserId { get; set; } = null!;
    }
}
