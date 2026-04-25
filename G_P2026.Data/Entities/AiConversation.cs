using System;

namespace G_P2026.Data.Entities
{
    public class AiConversation
    {
        public int AiConversationId { get; set; }

        // FK → AspNetUsers.Id
        public string UserId { get; set; } = null!;

        public string Query { get; set; } = null!;
        public string? Response { get; set; }

        // Roadmap / Summarize / QA / CareerAdvice
        public string? AiType { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
