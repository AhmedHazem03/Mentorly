namespace G_P2026.Data.DTOs.Sessions
{
    /// <summary>
    /// Input DTO for creating a new session.
    /// StudentId is intentionally excluded — passed separately from JWT claims (security).
    /// </summary>
    public class CreateSessionDto
    {
        public string MentorId { get; set; } = null!;
        public int? TrackId { get; set; }
        public DateTime ScheduledTime { get; set; }
        public string? SessionType { get; set; }
        public string? StudentMessage { get; set; }
    }
}
