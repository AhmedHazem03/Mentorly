using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Notifications.Queries.Models
{
    public class GetUnreadCountModel : IRequest<Response<int>>
    {
        /// <summary>Set by the Controller from JWT claims.</summary>
        public string UserId { get; set; } = null!;
    }
}
