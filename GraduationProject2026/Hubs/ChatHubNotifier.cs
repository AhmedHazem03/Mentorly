using G_P2026.Data.DTOs.Chat;
using G_P2026.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace G_P2026.API.Hubs
{
    /// <summary>
    /// Implements ISignalRChatNotifier in the API layer to avoid a circular
    /// project reference (Services cannot reference API).
    /// </summary>
    public class ChatHubNotifier : ISignalRChatNotifier
    {
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatHubNotifier(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task BroadcastMessageAsync(int conversationId, MessageDto messageDto, string receiverId)
        {
            // Broadcast to the SignalR group only.
            // Everyone in conversation_{conversationId} (sender's other devices + receiver) gets it ONCE.
            // The UI calls JoinConversation automatically when a conversation is opened,
            // so the receiver will always be in this group.
            return _hubContext.Clients
                .Group($"conversation_{conversationId}")
                .SendAsync("ReceiveMessage", messageDto);
        }

        public Task BroadcastMessagesReadAsync(int conversationId, string readBy, DateTime readAt)
            => _hubContext.Clients
                .Group($"conversation_{conversationId}")
                .SendAsync("MessagesRead", conversationId, readBy, readAt);
    }
}
