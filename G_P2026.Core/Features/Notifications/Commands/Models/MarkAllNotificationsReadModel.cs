using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Notifications.Commands.Models
{
    public class MarkAllNotificationsReadModel : IRequest<Response<bool>>
    {
        /// <summary>Set by the Controller from JWT claims.</summary>
        public string UserId { get; set; } = null!;
    }
}
