namespace G_P2026.Data.DTOs.Reviews
{
    public class UpdateReviewDto
    {
        public int ReviewId { get; set; }
        public int? Rating { get; set; }
        public string? Comment { get; set; }
        public bool? IsAnonymous { get; set; }
    }
}
