using System;
using System.Collections.Generic;

namespace G_P2026.Data.Entities
{
    public class Track
    {
        public int TrackId { get; set; }

        // Academic / Technical
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string Type { get; set; } = null!;
        public string? IconUrl { get; set; }

        public List<string>? KeyTechnologies { get; set; }

        public List<string>? LearningPath { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        public ICollection<TrackMentor> TrackMentors { get; set; } = new List<TrackMentor>();
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
        public ICollection<Material> Materials { get; set; } = new List<Material>();
    }
}
