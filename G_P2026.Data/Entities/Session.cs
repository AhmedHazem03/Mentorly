using System;
using System.Collections.Generic;

namespace G_P2026.Data.Entities
{
    public class Session
    {
        public int SessionId { get; set; }

        // FK → AspNetUsers.Id
        public string MentorId { get; set; } = null!;
        public string StudentId { get; set; } = null!;

        // Optional – which track this session belongs to
        public int? TrackId { get; set; }

        public DateTime ScheduledTime { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        // Online / Offline
        public string? SessionType { get; set; }

        // Pending / Accepted / Rejected / Completed / Cancelled
        public string Status { get; set; } = "Pending";

        public string? StudentMessage { get; set; }
        public string? MentorNotes { get; set; }
        public string? RejectionReason { get; set; }
        public string? MeetingLink { get; set; }

        public DateTime CreatedAt { get; set; }

        public Track? Track { get; set; }
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
