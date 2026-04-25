using G_P2026.Data.DTOs.Chat;
using G_P2026.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace G_P2026.API.Hubs
{
    /// <summary>
    /// Implements ISignalRNotificationNotifier in the API layer to avoid a circular
    /// project reference (Services cannot reference API).
    /// </summary>
    public class NotificationHubNotifier : ISignalRNotificationNotifier
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationHubNotifier(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task BroadcastNotificationAsync(string userId, NotificationDto notificationDto)
            => _hubContext.Clients
                .User(userId)
                .SendAsync("ReceiveNotification", notificationDto);
    }
}
