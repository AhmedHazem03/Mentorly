namespace G_P2026.Data.DTOs.Tracks
{
    public class UpdateTrackDto
    {
        public int TrackId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Type { get; set; }
        public string? IconUrl { get; set; }
        public List<string>? KeyTechnologies { get; set; }
        public List<string>? LearningPath { get; set; }
        public bool? IsActive { get; set; }
    }
}
