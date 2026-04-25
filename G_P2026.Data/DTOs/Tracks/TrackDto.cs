namespace G_P2026.Data.DTOs.Tracks
{
    public class TrackDto
    {
        public int TrackId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Type { get; set; } = null!;
        public string? IconUrl { get; set; }
        public List<string>? KeyTechnologies { get; set; }
        public List<string>? LearningPath { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public int MentorsCount { get; set; }
        public int SessionsCount { get; set; }
    }
}
