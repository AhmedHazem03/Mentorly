using System;

namespace G_P2026.Data.Entities
{
    public class Message
    {
        public int MessageId { get; set; }
        public int ConversationId { get; set; }

        // FK → AspNetUsers.Id
        public string SenderId { get; set; } = null!;

        // Idempotency key — prevents duplicate messages on client retry
        public Guid? ClientMessageId { get; set; }

        public string? Content { get; set; }

        // Text / File / Image
        public string MessageType { get; set; } = "Text";

        public string? AttachmentUrl { get; set; }
        public string? AttachmentName { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime SentAt { get; set; }
        public DateTime? ReadAt { get; set; }

        public Conversation Conversation { get; set; } = null!;
    }
}
