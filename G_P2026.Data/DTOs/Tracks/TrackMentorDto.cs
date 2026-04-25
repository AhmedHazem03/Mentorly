namespace G_P2026.Data.DTOs.Tracks
{
    public class TrackMentorDto
    {
        public string MentorId { get; set; } = null!;
        public string MentorName { get; set; } = null!;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Field { get; set; }
        public string? Linkedin { get; set; }
        public string? Bio { get; set; }
        public string? Status { get; set; }
        public string? University { get; set; }
        public string? Skills { get; set; }
        public bool? IsActive { get; set; }
        public int? Paid { get; set; }
        public string? CvFileName { get; set; }
        public DateTime JoinedAt { get; set; }
        public string? Mentor_ImageURL { get; set; }
    }
}
