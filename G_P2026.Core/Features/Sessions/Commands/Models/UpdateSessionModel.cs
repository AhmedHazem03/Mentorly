using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Sessions;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Commands.Models
{
    public class UpdateSessionModel : IRequest<Response<SessionDto>>
    {
        public int SessionId { get; set; }
        /// <summary>Set by the Controller from JWT claims — to verify ownership.</summary>
        public string MentorId { get; set; } = null!;
        public string? SessionType { get; set; }
        public string? MentorNotes { get; set; }
        public string? MeetingLink { get; set; }
        public DateTime? ScheduledTime { get; set; }
    }
}
