using G_P2026.Data.DTOs.Tracks;
using G_P2026.Data.Entities;
using G_P2026.Infastructure.Context;
using G_P2026.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace G_P2026.Services.Implementations
{
    public class TrackService : ITrackService
    {
        private readonly APP_Identity _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public TrackService(APP_Identity db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ── Reads ──────────────────────────────────────────────────────────

        public async Task<List<TrackSummaryDto>> GetAllTracksAsync(string? type, bool? isActive)
        {
            var query = _db.Tracks.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(type))
                query = query.Where(t => t.Type == type);

            // Default: return only active tracks unless caller explicitly requests inactive
            query = query.Where(t => t.IsActive == (isActive ?? true));

            return await query
                .OrderBy(t => t.Name)
                .Select(t => new TrackSummaryDto
                {
                    TrackId      = t.TrackId,
                    Name         = t.Name,
                    Type         = t.Type,
                    IconUrl      = t.IconUrl,
                    IsActive     = t.IsActive,
                    MentorsCount = t.TrackMentors.Count
                })
                .ToListAsync();
        }

        public async Task<TrackDto?> GetTrackByIdAsync(int trackId)
        {
            return await _db.Tracks
                .AsNoTracking()
                .Where(t => t.TrackId == trackId)
                .Select(t => new TrackDto
                {
                    TrackId         = t.TrackId,
                    Name            = t.Name,
                    Description     = t.Description,
                    Type            = t.Type,
                    IconUrl         = t.IconUrl,
                    KeyTechnologies = t.KeyTechnologies,
                    LearningPath    = t.LearningPath,
                    IsActive        = t.IsActive,
                    CreatedAt       = t.CreatedAt,
                    MentorsCount    = t.TrackMentors.Count,
                    SessionsCount   = t.Sessions.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<TrackMentorDto>> GetTrackMentorsAsync(int trackId)
        {
            return await _db.TrackMentors
                .AsNoTracking()
                .Where(tm => tm.TrackId == trackId)
                .Join(_db.Users,
                    tm => tm.MentorId,
                    u  => u.Id,
                    (tm, u) => new TrackMentorDto
                    {
                        MentorId    = u.Id,
                        MentorName  = u.UserName ?? string.Empty,
                        Email       = u.Email,
                        PhoneNumber = u.PhoneNumber,
                        Field       = u.Field,
                        Linkedin    = u.Linkedin,
                        Bio         = u.Bio,
                        Status      = u.Status,
                        University  = u.University,
                        Skills      = u.Skills,
                        IsActive    = u.IsActive,
                        Paid        = u.Paid,
                        CvFileName  = u.CvFileName,
                        JoinedAt    = tm.JoinedAt,
                        Mentor_ImageURL = u.ProfileImageUrl
                    })
                .OrderBy(m => m.MentorName)
                .ToListAsync();
        }

        // ── Writes ─────────────────────────────────────────────────────────

        public async Task<TrackDto> CreateTrackAsync(CreateTrackDto dto)
        {
            var track = new Track
            {
                Name            = dto.Name,
                Description     = dto.Description,
                Type            = dto.Type,
                IconUrl         = dto.IconUrl,
                KeyTechnologies = dto.KeyTechnologies,
                LearningPath    = dto.LearningPath,
                IsActive        = true,
                CreatedAt       = DateTime.UtcNow
            };

            _db.Tracks.Add(track);
            await _db.SaveChangesAsync();

            return MapToTrackDto(track, 0, 0);
        }

        public async Task<TrackDto?> UpdateTrackAsync(UpdateTrackDto dto)
        {
            var track = await _db.Tracks.FindAsync(dto.TrackId);
            if (track == null) return null;

            if (dto.Name            != null) track.Name            = dto.Name;
            if (dto.Description     != null) track.Description     = dto.Description;
            if (dto.Type            != null) track.Type            = dto.Type;
            if (dto.IconUrl         != null) track.IconUrl         = dto.IconUrl;
            if (dto.KeyTechnologies != null) track.KeyTechnologies = dto.KeyTechnologies;
            if (dto.LearningPath   != null) track.LearningPath    = dto.LearningPath;
            if (dto.IsActive.HasValue)       track.IsActive        = dto.IsActive.Value;

            await _db.SaveChangesAsync();

            var counts = await _db.Tracks
                .Where(t => t.TrackId == track.TrackId)
                .Select(t => new { Mentors = t.TrackMentors.Count, Sessions = t.Sessions.Count })
                .FirstAsync();

            return MapToTrackDto(track, counts.Mentors, counts.Sessions);
        }

        public async Task<bool> SoftDeleteTrackAsync(int trackId)
        {
            // Direct SQL UPDATE — no entity loading needed
            var rows = await _db.Tracks
                .Where(t => t.TrackId == trackId && t.IsActive)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsActive, false));

            return rows > 0;
        }

        // ── Mentor Assignment ──────────────────────────────────────────────

        public async Task<bool> AddMentorToTrackAsync(int trackId, string mentorId)
        {
            // Single query: check track exists + already assigned
            var state = await _db.Tracks
                .Where(t => t.TrackId == trackId)
                .Select(t => new
                {
                    TrackFound      = true,
                    AlreadyAssigned = t.TrackMentors.Any(tm => tm.MentorId == mentorId)
                })
                .FirstOrDefaultAsync();

            if (state == null || state.AlreadyAssigned) return false;

            // Validate user exists and has Mentor role
            var mentor = await _userManager.FindByIdAsync(mentorId);
            if (mentor == null) return false;

            var isMentor = await _userManager.IsInRoleAsync(mentor, "Mentor");
            if (!isMentor) return false;

            _db.TrackMentors.Add(new TrackMentor
            {
                TrackId  = trackId,
                MentorId = mentorId,
                JoinedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveMentorFromTrackAsync(int trackId, string mentorId)
        {
            // Direct SQL DELETE — no entity loading needed
            var rows = await _db.TrackMentors
                .Where(tm => tm.TrackId == trackId && tm.MentorId == mentorId)
                .ExecuteDeleteAsync();

            return rows > 0;
        }

        // ── Private Helpers ────────────────────────────────────────────────

        private static TrackDto MapToTrackDto(Track track, int mentorsCount, int sessionsCount)
        {
            return new TrackDto
            {
                TrackId         = track.TrackId,
                Name            = track.Name,
                Description     = track.Description,
                Type            = track.Type,
                IconUrl         = track.IconUrl,
                KeyTechnologies = track.KeyTechnologies,
                LearningPath    = track.LearningPath,
                IsActive        = track.IsActive,
                CreatedAt       = track.CreatedAt,
                MentorsCount    = mentorsCount,
                SessionsCount   = sessionsCount
            };
        }
    }
}
