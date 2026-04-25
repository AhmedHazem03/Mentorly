using System;
using System.Collections.Generic;

namespace G_P2026.Data.Entities
{
    public class Conversation
    {
        public int ConversationId { get; set; }

        // FK → AspNetUsers.Id
        public string StudentId { get; set; } = null!;
        public string MentorId { get; set; } = null!;

        // Optional – the session that opened this conversation
        public int? SessionId { get; set; }

        // Updated every time a message is sent – used to sort the chat list
        public DateTime? LastMessageAt { get; set; }

        public DateTime CreatedAt { get; set; }

        public Session? Session { get; set; }
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}
