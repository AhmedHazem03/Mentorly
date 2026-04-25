using G_P2026.Data.DTOs.Chat;

namespace G_P2026.Services.Interfaces
{
    /// <summary>
    /// Abstraction for broadcasting notification events via SignalR.
    /// Implemented in the API layer to avoid circular project references.
    /// </summary>
    public interface ISignalRNotificationNotifier
    {
        Task BroadcastNotificationAsync(string userId, NotificationDto notificationDto);
    }
}
