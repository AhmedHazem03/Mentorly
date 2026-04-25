namespace G_P2026.Data.DTOs.Reviews
{
    public class ReviewDto
    {
        public int ReviewId { get; set; }
        public string StudentId { get; set; } = null!;
        public string StudentName { get; set; } = null!;
        public string? StudentProfileImageUrl { get; set; }
        public string MentorId { get; set; } = null!;
        public string MentorName { get; set; } = null!;
        public int? SessionId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public bool IsAnonymous { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
