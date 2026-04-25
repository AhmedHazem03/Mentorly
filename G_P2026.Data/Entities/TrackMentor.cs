using System;

namespace G_P2026.Data.Entities
{
    public class TrackMentor
    {
        public int TrackMentorId { get; set; }
        public int TrackId { get; set; }

        // FK → AspNetUsers.Id  (Mentor)
        public string MentorId { get; set; } = null!;

        public DateTime JoinedAt { get; set; }

        public Track Track { get; set; } = null!;
    }
}
