namespace G_P2026.Data.DTOs.Sessions
{
    public class SessionDto
    {
        public int SessionId { get; set; }
        public string MentorId { get; set; } = null!;
        public string MentorName { get; set; } = null!;
        public string StudentId { get; set; } = null!;
        public string StudentName { get; set; } = null!;
        public string? StudentProfileImageUrl { get; set; }
        public int? TrackId { get; set; }
        public string? TrackName { get; set; }
        public DateTime ScheduledTime { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? SessionType { get; set; }
        public string Status { get; set; } = null!;
        public string? StudentMessage { get; set; }
        public string? MentorNotes { get; set; }
        public string? RejectionReason { get; set; }
        public string? MeetingLink { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ReviewsCount { get; set; }
        public int ConversationsCount { get; set; }
    }
}
