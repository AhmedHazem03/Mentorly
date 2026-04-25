using System;

namespace G_P2026.Data.Entities
{
    public class Notification
    {
        public int NotificationId { get; set; }

        // FK → AspNetUsers.Id
        public string UserId { get; set; } = null!;

        public string Title { get; set; } = null!;
        public string? Body { get; set; }

        // SessionRequest / SessionAccepted / SessionRejected / NewMessage / NewReview
        public string? Type { get; set; }

        // Reference ID for the related entity (e.g. SessionId or ReviewId)
        public int? ReferenceId { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; }
    }
}
