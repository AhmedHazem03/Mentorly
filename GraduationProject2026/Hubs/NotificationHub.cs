using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace G_P2026.API.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        // SignalR resolves UserId from ClaimTypes.NameIdentifier via IUserIdProvider.
        // Clients.User(userId) targets all active connections for that user automatically.
        // No manual group management needed for per-user notifications.

        public override Task OnConnectedAsync() => base.OnConnectedAsync();
        public override Task OnDisconnectedAsync(Exception? exception) => base.OnDisconnectedAsync(exception);
    }
}
