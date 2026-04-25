namespace G_P2026.Data.DTOs.Chat
{
    public class ConversationDto
    {
        public int ConversationId { get; set; }
        public string OtherUserId { get; set; } = null!;
        public string? OtherUserName { get; set; }
        public string? OtherUserImage { get; set; }
        public string? LastMessage { get; set; }
        public string? LastMessageType { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public int UnreadCount { get; set; }
        public int? SessionId { get; set; }
    }
}
