using G_P2026.Data.DTOs.Chat;

namespace G_P2026.Services.Interfaces
{
    /// <summary>
    /// Abstraction for broadcasting chat events via SignalR.
    /// Implemented in the API layer to avoid circular project references.
    /// </summary>
    public interface ISignalRChatNotifier
    {
        /// <param name="receiverId">Targeted directly via Clients.User — delivery guaranteed even if receiver hasn't called JoinConversation.</param>
        Task BroadcastMessageAsync(int conversationId, MessageDto messageDto, string receiverId);
        Task BroadcastMessagesReadAsync(int conversationId, string readBy, DateTime readAt);
    }
}
