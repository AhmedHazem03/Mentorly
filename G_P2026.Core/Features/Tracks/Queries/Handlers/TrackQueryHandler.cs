using G_P2026.Core.Bases;
using G_P2026.Core.Features.Tracks.Queries.Models;
using G_P2026.Data.DTOs.Tracks;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Tracks.Queries.Handlers
{
    public class TrackQueryHandler : ResponseHandler,
        IRequestHandler<GetAllTracksModel, Response<List<TrackSummaryDto>>>,
        IRequestHandler<GetTrackByIdModel, Response<TrackDto>>,
        IRequestHandler<GetTrackMentorsModel, Response<List<TrackMentorDto>>>
    {
        private readonly ITrackService _trackService;

        public TrackQueryHandler(ITrackService trackService)
        {
            _trackService = trackService;
        }

        public async Task<Response<List<TrackSummaryDto>>> Handle(GetAllTracksModel request, CancellationToken cancellationToken)
        {
            var tracks = await _trackService.GetAllTracksAsync(request.Type, request.IsActive);
            if (tracks == null || !tracks.Any())
                return NotFound<List<TrackSummaryDto>>("لم يتم العثور على مسارات.");

            return Success(tracks);
        }

        public async Task<Response<TrackDto>> Handle(GetTrackByIdModel request, CancellationToken cancellationToken)
        {
            var track = await _trackService.GetTrackByIdAsync(request.TrackId);
            if (track == null)
                return NotFound<TrackDto>("المسار غير موجود.");

            return Success(track);
        }

        public async Task<Response<List<TrackMentorDto>>> Handle(GetTrackMentorsModel request, CancellationToken cancellationToken)
        {
            var trackExists = await _trackService.GetTrackByIdAsync(request.TrackId);
            if (trackExists == null)
                return NotFound<List<TrackMentorDto>>("المسار غير موجود.");

            var mentors = await _trackService.GetTrackMentorsAsync(request.TrackId);
            return Success(mentors);
        }
    }
}
