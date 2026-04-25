using G_P2026.Data.DTOs.Chat;

namespace G_P2026.Services.Interfaces
{
    public interface IChatService
    {
        Task<ConversationDto> GetOrCreateConversationAsync(string userId, string otherUserId, int? sessionId);
        Task<List<ConversationDto>> GetUserConversationsAsync(string userId, int page, int pageSize);
        Task<List<MessageDto>> GetMessagesAsync(int conversationId, string userId, int? beforeMessageId, int take = 50);
        Task<List<MessageDto>> GetMessagesAfterAsync(int conversationId, string userId, int afterMessageId, int take = 100);
        Task<MessageDto> SendMessageAsync(int conversationId, string senderId, string? content, string messageType, string? attachmentUrl, string? attachmentName, Guid? clientMessageId = null);
        Task MarkMessagesAsReadAsync(int conversationId, string userId);
        Task<int> GetUnreadMessagesCountAsync(string userId);
        Task<bool> IsUserInConversationAsync(int conversationId, string userId);
    }
}
