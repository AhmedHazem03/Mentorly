using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Notifications.Commands.Models
{
    public class MarkNotificationReadModel : IRequest<Response<bool>>
    {
        public int NotificationId { get; set; }
        /// <summary>Set by the Controller from JWT claims.</summary>
        public string UserId { get; set; } = null!;
    }
}
