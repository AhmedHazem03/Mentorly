using G_P2026.Services.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using G_P2026.Core.Features.Chat.Commands.Models;

namespace G_P2026.API.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IMediator _mediator;
        private readonly IChatService _chatService;
        private readonly IOnlineUserTracker _onlineTracker;

        public ChatHub(IMediator mediator, IChatService chatService, IOnlineUserTracker onlineTracker)
        {
            _mediator = mediator;
            _chatService = chatService;
            _onlineTracker = onlineTracker;
        }

        private string? GetUserId()
            => Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            if (userId != null)
            {
                _onlineTracker.UserConnected(userId, Context.ConnectionId);
                await Clients.Others.SendAsync("UserOnline", userId);
            }
            await base.OnConnectedAsync();
        }

        public async Task JoinConversation(int conversationId)
        {
            var userId = GetUserId();
            if (userId == null) return;

            var isInConversation = await _chatService.IsUserInConversationAsync(conversationId, userId);
            if (!isInConversation) return;

            await Groups.AddToGroupAsync(Context.ConnectionId, $"conversation_{conversationId}");

            // Mark messages as read when joining
            await _mediator.Send(new MarkMessagesReadModel
            {
                ConversationId = conversationId,
                UserId = userId
            });
        }

        public async Task LeaveConversation(int conversationId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"conversation_{conversationId}");
        }

        // Typing indicator — no DB write, broadcast only
        public async Task UserTyping(int conversationId)
        {
            var userId = GetUserId();
            if (userId == null) return;

            await Clients
                .OthersInGroup($"conversation_{conversationId}")
                .SendAsync("UserTyping", new { userId, conversationId });
        }

        // Query online status for a list of users
        public async Task GetOnlineUsers(List<string> userIds)
        {
            var onlineIds = _onlineTracker.GetOnlineUsersFromList(userIds);
            await Clients.Caller.SendAsync("OnlineUsers", onlineIds);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();
            if (userId != null)
            {
                _onlineTracker.UserDisconnected(userId, Context.ConnectionId);

                // Notify others only if the user went fully offline (all tabs/devices closed)
                if (!_onlineTracker.IsUserOnline(userId))
                    await Clients.Others.SendAsync("UserOffline", userId);
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
