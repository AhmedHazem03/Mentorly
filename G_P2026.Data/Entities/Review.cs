using System;

namespace G_P2026.Data.Entities
{
    public class Review
    {
        public int ReviewId { get; set; }

        // FK → AspNetUsers.Id
        public string StudentId { get; set; } = null!;
        public string MentorId { get; set; } = null!;

        // Optional – the session after which the review was submitted
        public int? SessionId { get; set; }

        // Rating 1-5
        public int Rating { get; set; }
        public string? Comment { get; set; }

        public bool IsAnonymous { get; set; } = false;
        public DateTime CreatedAt { get; set; }

        public Session? Session { get; set; }
    }
}
