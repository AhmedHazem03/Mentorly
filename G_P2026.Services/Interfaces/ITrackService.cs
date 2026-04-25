using G_P2026.Data.DTOs.Tracks;

namespace G_P2026.Services.Interfaces
{
    public interface ITrackService
    {
        Task<List<TrackSummaryDto>> GetAllTracksAsync(string? type, bool? isActive);
        Task<TrackDto?> GetTrackByIdAsync(int trackId);
        Task<List<TrackMentorDto>> GetTrackMentorsAsync(int trackId);
        Task<TrackDto> CreateTrackAsync(CreateTrackDto dto);
        Task<TrackDto?> UpdateTrackAsync(UpdateTrackDto dto);
        Task<bool> SoftDeleteTrackAsync(int trackId);
        Task<bool> AddMentorToTrackAsync(int trackId, string mentorId);
        Task<bool> RemoveMentorFromTrackAsync(int trackId, string mentorId);
    }
}
