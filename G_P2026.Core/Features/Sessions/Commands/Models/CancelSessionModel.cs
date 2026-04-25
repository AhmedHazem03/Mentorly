using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Commands.Models
{
    public class CancelSessionModel : IRequest<Response<bool>>
    {
        public int SessionId { get; set; }
        /// <summary>Set by the Controller from JWT claims — can be Student or Mentor.</summary>
        public string UserId { get; set; } = null!;
    }
}
