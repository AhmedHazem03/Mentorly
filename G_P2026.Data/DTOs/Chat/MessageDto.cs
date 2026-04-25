namespace G_P2026.Data.DTOs.Chat
{
    public record MessageDto
    {
        public int MessageId { get; init; }
        public Guid? ClientMessageId { get; init; }
        public int ConversationId { get; init; }
        public string SenderId { get; init; } = null!;
        public string? SenderName { get; init; }
        public string? Content { get; init; }
        public string MessageType { get; init; } = "Text";
        public string? AttachmentUrl { get; init; }
        public string? AttachmentName { get; init; }
        public bool IsRead { get; init; }
        public DateTime SentAt { get; init; }
        public DateTime? ReadAt { get; init; }
        public bool IsMine { get; init; }
    }
}
