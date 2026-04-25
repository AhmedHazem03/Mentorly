namespace G_P2026.Data.DTOs.Sessions
{
    public class SessionSummaryDto
    {
        public int SessionId { get; set; }
        public string MentorName { get; set; } = null!;
        public string StudentName { get; set; } = null!;
        public string? StudentProfileImageUrl { get; set; }
        public string? TrackName { get; set; }
        public DateTime ScheduledTime { get; set; }
        public string? SessionType { get; set; }
        public string Status { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}
