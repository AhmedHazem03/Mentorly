using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Sessions;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Queries.Models
{
    public class GetSessionByIdModel : IRequest<Response<SessionDto>>
    {
        public int SessionId { get; set; }
        public string UserId { get; set; } = null!;  // From JWT — for IDOR prevention
    }
}
