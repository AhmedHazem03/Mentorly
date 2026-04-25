using G_P2026.Data.DTOs.Chat;

namespace G_P2026.Services.Interfaces
{
    public interface INotificationService
    {
        Task<NotificationDto> CreateNotificationAsync(string userId, string title, string body, string type, int? referenceId);
        Task<List<NotificationDto>> GetNotificationsAsync(string userId, int page, int pageSize);
        Task<int> GetUnreadCountAsync(string userId);
        Task MarkAsReadAsync(int notificationId, string userId);
        Task MarkAllAsReadAsync(string userId);
        Task DeleteNotificationAsync(int notificationId, string userId);
    }
}
