using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Tracks;
using MediatR;

namespace G_P2026.Core.Features.Tracks.Queries.Models
{
    public class GetAllTracksModel : IRequest<Response<List<TrackSummaryDto>>>
    {
        public string? Type { get; set; }
        public bool? IsActive { get; set; }
    }
}
