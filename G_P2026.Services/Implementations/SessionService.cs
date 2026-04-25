using G_P2026.Data.DTOs.Sessions;
using G_P2026.Data.Entities;
using G_P2026.Infastructure.Context;
using G_P2026.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace G_P2026.Services.Implementations
{
    public class SessionService : ISessionService
    {
        private readonly APP_Identity _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public SessionService(APP_Identity db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        // ── Reads ──────────────────────────────────────────────────────────

        public async Task<List<SessionSummaryDto>> GetMySessionsAsync(
            string userId, string? status, string? sessionType,
            int pageNumber = 1, int pageSize = 10)
        {
            var query = _db.Sessions
                .AsNoTracking()
                .Where(s => s.MentorId == userId || s.StudentId == userId);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status);

            if (!string.IsNullOrWhiteSpace(sessionType))
                query = query.Where(s => s.SessionType == sessionType);

            return await query
                .OrderByDescending(s => s.ScheduledTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SessionSummaryDto
                {
                    SessionId              = s.SessionId,
                    MentorName             = _db.Users.Where(u => u.Id == s.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentName            = _db.Users.Where(u => u.Id == s.StudentId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentProfileImageUrl = _db.Users.Where(u => u.Id == s.StudentId).Select(u => u.ProfileImageUrl).FirstOrDefault(),
                    TrackName              = s.Track != null ? s.Track.Name : null,
                    ScheduledTime          = s.ScheduledTime,
                    SessionType            = s.SessionType,
                    Status                 = s.Status,
                    CreatedAt              = s.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<SessionDto?> GetSessionByIdAsync(int sessionId, string userId)
        {
            // ⚠️ IDOR Prevention: only participants can view their session
            return await _db.Sessions
                .AsNoTracking()
                .Where(s => s.SessionId == sessionId
                         && (s.MentorId == userId || s.StudentId == userId))
                .Select(s => new SessionDto
                {
                    SessionId              = s.SessionId,
                    MentorId               = s.MentorId,
                    MentorName             = _db.Users.Where(u => u.Id == s.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentId              = s.StudentId,
                    StudentName            = _db.Users.Where(u => u.Id == s.StudentId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentProfileImageUrl = _db.Users.Where(u => u.Id == s.StudentId).Select(u => u.ProfileImageUrl).FirstOrDefault(),
                    TrackId                = s.TrackId,
                    TrackName          = s.Track != null ? s.Track.Name : null,
                    ScheduledTime      = s.ScheduledTime,
                    StartTime          = s.StartTime,
                    EndTime            = s.EndTime,
                    SessionType        = s.SessionType,
                    Status             = s.Status,
                    StudentMessage     = s.StudentMessage,
                    MentorNotes        = s.MentorNotes,
                    RejectionReason    = s.RejectionReason,
                    MeetingLink        = s.MeetingLink,
                    CreatedAt          = s.CreatedAt,
                    ReviewsCount       = s.Reviews.Count,
                    ConversationsCount = s.Conversations.Count
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<SessionSummaryDto>> GetMentorSessionsAsync(
            string mentorId, string? status,
            int pageNumber = 1, int pageSize = 10)
        {
            var query = _db.Sessions
                .AsNoTracking()
                .Where(s => s.MentorId == mentorId);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status);

            return await query
                .OrderByDescending(s => s.ScheduledTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SessionSummaryDto
                {
                    SessionId              = s.SessionId,
                    MentorName             = _db.Users.Where(u => u.Id == s.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentName            = _db.Users.Where(u => u.Id == s.StudentId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentProfileImageUrl = _db.Users.Where(u => u.Id == s.StudentId).Select(u => u.ProfileImageUrl).FirstOrDefault(),
                    TrackName              = s.Track != null ? s.Track.Name : null,
                    ScheduledTime          = s.ScheduledTime,
                    SessionType            = s.SessionType,
                    Status                 = s.Status,
                    CreatedAt              = s.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<List<StudentSessionSummaryDto>> GetStudentSessionsAsync(
            string studentId, string? status, string? sessionType,
            int pageNumber = 1, int pageSize = 10)
        {
            var query = _db.Sessions
                .AsNoTracking()
                .Where(s => s.StudentId == studentId);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(s => s.Status == status);

            if (!string.IsNullOrWhiteSpace(sessionType))
                query = query.Where(s => s.SessionType == sessionType);

            return await query
                .OrderByDescending(s => s.ScheduledTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentSessionSummaryDto
                {
                    SessionId             = s.SessionId,
                    MentorId              = s.MentorId,
                    MentorName            = _db.Users.Where(u => u.Id == s.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    MentorProfileImageUrl = _db.Users.Where(u => u.Id == s.MentorId).Select(u => u.ProfileImageUrl).FirstOrDefault(),
                    TrackName             = s.Track != null ? s.Track.Name : null,
                    ScheduledTime         = s.ScheduledTime,
                    SessionType           = s.SessionType,
                    Status                = s.Status,
                    MeetingLink           = s.MeetingLink,
                    CreatedAt             = s.CreatedAt
                })
                .ToListAsync();
        }

        // ── Writes ─────────────────────────────────────────────────────────

        public async Task<SessionDto> CreateSessionAsync(CreateSessionDto dto, string studentId)
        {
            // 1. Validate mentor exists and has "Mentor" role
            var mentor = await _userManager.FindByIdAsync(dto.MentorId);
            if (mentor == null)
                throw new InvalidOperationException("المرشد غير موجود.");
            if (!await _userManager.IsInRoleAsync(mentor, "Mentor"))
                throw new InvalidOperationException("المستخدم المحدد ليس مرشداً.");

            // 2. Validate student (from JWT) exists and has "Student" role
            var student = await _userManager.FindByIdAsync(studentId);
            if (student == null)
                throw new InvalidOperationException("الطالب غير موجود.");
            if (!await _userManager.IsInRoleAsync(student, "Student"))
                throw new InvalidOperationException("المستخدم الحالي ليس طالباً.");

            // 3. Validate TrackId exists (if provided)
            if (dto.TrackId.HasValue)
            {
                var trackExists = await _db.Tracks.AnyAsync(t => t.TrackId == dto.TrackId);
                if (!trackExists)
                    throw new InvalidOperationException("المسار المحدد غير موجود.");
            }

            // 4. ⚠️ Double-booking check — mentor cannot have two sessions at the same time
            var hasConflict = await _db.Sessions.AnyAsync(s =>
                s.MentorId == dto.MentorId
                && s.ScheduledTime == dto.ScheduledTime
                && (s.Status == "Pending" || s.Status == "Accepted"));
            if (hasConflict)
                throw new InvalidOperationException("لدى المرشد جلسة بالفعل في هذا الوقت.");

            var session = new Session
            {
                MentorId       = dto.MentorId,
                StudentId      = studentId,
                TrackId        = dto.TrackId,
                ScheduledTime  = dto.ScheduledTime,
                SessionType    = dto.SessionType,
                StudentMessage = dto.StudentMessage,
                Status         = "Pending",
                CreatedAt      = DateTime.UtcNow
            };

            _db.Sessions.Add(session);
            await _db.SaveChangesAsync();

            return new SessionDto
            {
                SessionId      = session.SessionId,
                MentorId       = session.MentorId,
                MentorName     = mentor.UserName ?? string.Empty,
                StudentId      = session.StudentId,
                StudentName    = student.UserName ?? string.Empty,
                TrackId        = session.TrackId,
                TrackName      = dto.TrackId.HasValue
                                    ? await _db.Tracks.Where(t => t.TrackId == dto.TrackId).Select(t => t.Name).FirstOrDefaultAsync()
                                    : null,
                ScheduledTime  = session.ScheduledTime,
                StartTime      = session.StartTime,
                EndTime        = session.EndTime,
                SessionType    = session.SessionType,
                Status         = session.Status,
                StudentMessage = session.StudentMessage,
                MentorNotes    = session.MentorNotes,
                RejectionReason = session.RejectionReason,
                MeetingLink    = session.MeetingLink,
                CreatedAt      = session.CreatedAt,
                ReviewsCount   = 0,
                ConversationsCount = 0
            };
        }

        public async Task<SessionDto?> UpdateSessionAsync(UpdateSessionDto dto, string mentorId)
        {
            // Only allow update when session is in "Pending" or "Accepted" status
            var session = await _db.Sessions
                .Where(s => s.SessionId == dto.SessionId
                         && s.MentorId == mentorId
                         && (s.Status == "Pending" || s.Status == "Accepted"))
                .FirstOrDefaultAsync();

            if (session == null) return null;

            // ⚠️ Double-booking check on ScheduledTime change
            if (dto.ScheduledTime.HasValue && dto.ScheduledTime.Value != session.ScheduledTime)
            {
                var hasConflict = await _db.Sessions.AnyAsync(s =>
                    s.MentorId == mentorId
                    && s.SessionId != dto.SessionId
                    && s.ScheduledTime == dto.ScheduledTime.Value
                    && (s.Status == "Pending" || s.Status == "Accepted"));
                if (hasConflict)
                    throw new InvalidOperationException("لدى المرشد جلسة بالفعل في هذا الوقت.");

                // ⚠️ Changing scheduled time on an Accepted session reverts it to Pending
                if (session.Status == "Accepted")
                    session.Status = "Pending";

                session.ScheduledTime = dto.ScheduledTime.Value;
            }

            if (dto.SessionType  != null) session.SessionType  = dto.SessionType;
            if (dto.MentorNotes  != null) session.MentorNotes  = dto.MentorNotes;
            if (dto.MeetingLink  != null) session.MeetingLink  = dto.MeetingLink;

            await _db.SaveChangesAsync();

            // Return full DTO
            return await _db.Sessions
                .AsNoTracking()
                .Where(s => s.SessionId == session.SessionId)
                .Select(s => new SessionDto
                {
                    SessionId          = s.SessionId,
                    MentorId           = s.MentorId,
                    MentorName         = _db.Users.Where(u => u.Id == s.MentorId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    StudentId          = s.StudentId,
                    StudentName        = _db.Users.Where(u => u.Id == s.StudentId).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                    TrackId            = s.TrackId,
                    TrackName          = s.Track != null ? s.Track.Name : null,
                    ScheduledTime      = s.ScheduledTime,
                    StartTime          = s.StartTime,
                    EndTime            = s.EndTime,
                    SessionType        = s.SessionType,
                    Status             = s.Status,
                    StudentMessage     = s.StudentMessage,
                    MentorNotes        = s.MentorNotes,
                    RejectionReason    = s.RejectionReason,
                    MeetingLink        = s.MeetingLink,
                    CreatedAt          = s.CreatedAt,
                    ReviewsCount       = s.Reviews.Count,
                    ConversationsCount = s.Conversations.Count
                })
                .FirstOrDefaultAsync();
        }

        // ── Status Transitions — Direct SQL via ExecuteUpdateAsync ─────────

        public async Task<bool> AcceptSessionAsync(int sessionId, string mentorId)
        {
            var rows = await _db.Sessions
                .Where(s => s.SessionId == sessionId
                         && s.MentorId == mentorId
                         && s.Status == "Pending")
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, "Accepted"));

            return rows > 0;
        }

        public async Task<bool> RejectSessionAsync(int sessionId, string mentorId, string? reason)
        {
            var rows = await _db.Sessions
                .Where(s => s.SessionId == sessionId
                         && s.MentorId == mentorId
                         && s.Status == "Pending")
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.Status, "Rejected")
                    .SetProperty(x => x.RejectionReason, reason));

            return rows > 0;
        }

        public async Task<bool> CompleteSessionAsync(int sessionId, string mentorId)
        {
            // ⚠️ Time Constraint: Complete only allowed AFTER ScheduledTime has passed
            var session = await _db.Sessions
                .AsNoTracking()
                .Where(s => s.SessionId == sessionId
                         && s.MentorId == mentorId
                         && s.Status == "Accepted")
                .Select(s => new { s.ScheduledTime })
                .FirstOrDefaultAsync();

            if (session == null) return false;

            if (DateTime.UtcNow < session.ScheduledTime)
                throw new InvalidOperationException("لا يمكن استكمال جلسة قبل موعدها المحدد.");

            var now = DateTime.UtcNow;
            var rows = await _db.Sessions
                .Where(s => s.SessionId == sessionId
                         && s.MentorId == mentorId
                         && s.Status == "Accepted")
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.Status, "Completed")
                    .SetProperty(x => x.EndTime, now));

            return rows > 0;
        }

        public async Task<bool> CancelSessionAsync(int sessionId, string userId)
        {
            // ⚠️ Time Constraint: Cancel only allowed 12+ hours before ScheduledTime
            var session = await _db.Sessions
                .AsNoTracking()
                .Where(s => s.SessionId == sessionId
                         && (s.MentorId == userId || s.StudentId == userId)
                         && (s.Status == "Pending" || s.Status == "Accepted"))
                .Select(s => new { s.ScheduledTime })
                .FirstOrDefaultAsync();

            if (session == null) return false;

            if ((session.ScheduledTime - DateTime.UtcNow).TotalHours < 12)
                throw new InvalidOperationException("لا يمكن إلغاء جلسة يتبقى على موعدها أقل من 12 ساعة.");

            var rows = await _db.Sessions
                .Where(s => s.SessionId == sessionId
                         && (s.MentorId == userId || s.StudentId == userId)
                         && (s.Status == "Pending" || s.Status == "Accepted"))
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.Status, "Cancelled"));

            return rows > 0;
        }
    }
}
