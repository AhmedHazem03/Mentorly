namespace G_P2026.Data.DTOs.Reviews
{
    public class MentorRatingStatsDto
    {
        public string MentorId { get; set; } = null!;
        public string MentorName { get; set; } = null!;
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int FiveStars { get; set; }
        public int FourStars { get; set; }
        public int ThreeStars { get; set; }
        public int TwoStars { get; set; }
        public int OneStar { get; set; }
    }
}
