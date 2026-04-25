namespace G_P2026.Data.DTOs.Tracks
{
    public class TrackSummaryDto
    {
        public int TrackId { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string? IconUrl { get; set; }
        public bool IsActive { get; set; }
        public int MentorsCount { get; set; }
    }
}
