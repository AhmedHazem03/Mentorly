using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Tracks;
using MediatR;

namespace G_P2026.Core.Features.Tracks.Queries.Models
{
    public class GetTrackMentorsModel : IRequest<Response<List<TrackMentorDto>>>
    {
        public int TrackId { get; set; }
    }
}
