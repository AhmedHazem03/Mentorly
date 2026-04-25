using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Tracks.Commands.Models
{
    public class RemoveMentorFromTrackModel : IRequest<Response<bool>>
    {
        public int TrackId { get; set; }
        public string MentorId { get; set; } = null!;
    }
}
