using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Sessions;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Commands.Models
{
    public class CreateSessionModel : IRequest<Response<SessionDto>>
    {
        public string MentorId { get; set; } = null!;
        /// <summary>Set by the Controller from JWT claims — NOT from request body.</summary>
        public string StudentId { get; set; } = null!;
        public int? TrackId { get; set; }
        public DateTime ScheduledTime { get; set; }
        public string? SessionType { get; set; }    // "Online" / "Offline"
        public string? StudentMessage { get; set; }
    }
}
