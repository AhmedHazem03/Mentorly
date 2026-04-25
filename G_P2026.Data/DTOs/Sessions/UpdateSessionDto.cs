namespace G_P2026.Data.DTOs.Sessions
{
    public class UpdateSessionDto
    {
        public int SessionId { get; set; }
        public string? SessionType { get; set; }
        public string? MentorNotes { get; set; }
        public string? MeetingLink { get; set; }
        public DateTime? ScheduledTime { get; set; }
    }
}
