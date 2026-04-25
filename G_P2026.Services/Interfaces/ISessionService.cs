using G_P2026.Data.DTOs.Sessions;

namespace G_P2026.Services.Interfaces
{
    public interface ISessionService
    {
        // ── Reads ──
        Task<List<SessionSummaryDto>> GetMySessionsAsync(string userId, string? status, string? sessionType, int pageNumber = 1, int pageSize = 10);
        Task<SessionDto?> GetSessionByIdAsync(int sessionId, string userId);
        Task<List<SessionSummaryDto>> GetMentorSessionsAsync(string mentorId, string? status, int pageNumber = 1, int pageSize = 10);
        Task<List<StudentSessionSummaryDto>> GetStudentSessionsAsync(string studentId, string? status, string? sessionType, int pageNumber = 1, int pageSize = 10);

        // ── Writes ──
        Task<SessionDto> CreateSessionAsync(CreateSessionDto dto, string studentId);
        Task<SessionDto?> UpdateSessionAsync(UpdateSessionDto dto, string mentorId);

        // ── Status Transitions ──
        Task<bool> AcceptSessionAsync(int sessionId, string mentorId);
        Task<bool> RejectSessionAsync(int sessionId, string mentorId, string? reason);
        Task<bool> CompleteSessionAsync(int sessionId, string mentorId);
        Task<bool> CancelSessionAsync(int sessionId, string userId);
    }
}
