namespace G_P2026.Data.DTOs.Sessions
{
    public class StudentSessionSummaryDto
    {
        public int SessionId { get; set; }
        public string MentorId { get; set; } = null!;
        public string MentorName { get; set; } = null!;
        public string? MentorProfileImageUrl { get; set; }
        public string? TrackName { get; set; }
        public DateTime ScheduledTime { get; set; }
        public string? SessionType { get; set; }
        public string Status { get; set; } = null!;
        public string? MeetingLink { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
