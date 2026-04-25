namespace G_P2026.Data.DTOs.Reviews
{
    /// <summary>
    /// Input DTO for creating a new review.
    /// StudentId is intentionally excluded — passed separately from JWT claims (security).
    /// </summary>
    public class CreateReviewDto
    {
        public string MentorId { get; set; } = null!;
        public int? SessionId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public bool IsAnonymous { get; set; }
    }
}
