using G_P2026.Data.DTOs.Chat;
using G_P2026.Data.Entities;
using G_P2026.Infastructure.Context;
using G_P2026.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace G_P2026.Services.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly APP_Identity _context;
        private readonly ISignalRNotificationNotifier _notificationNotifier;
        private readonly IPushNotificationService _pushService;
        private readonly IOnlineUserTracker _onlineTracker;

        public NotificationService(
            APP_Identity context,
            ISignalRNotificationNotifier notificationNotifier,
            IPushNotificationService pushService,
            IOnlineUserTracker onlineTracker)
        {
            _context = context;
            _notificationNotifier = notificationNotifier;
            _pushService = pushService;
            _onlineTracker = onlineTracker;
        }

        public async Task<NotificationDto> CreateNotificationAsync(
            string userId, string title, string body, string type, int? referenceId)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Body = body,
                Type = type,
                ReferenceId = referenceId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            var dto = new NotificationDto
            {
                NotificationId = notification.NotificationId,
                Title = title,
                Body = body,
                Type = type,
                ReferenceId = referenceId,
                IsRead = false,
                CreatedAt = notification.CreatedAt
            };

            // Hybrid delivery: SignalR (in-app) OR FCM (background push)
            if (_onlineTracker.IsUserOnline(userId))
            {
                await _notificationNotifier.BroadcastNotificationAsync(userId, dto);
            }
            else
            {
                await _pushService.SendPushToUserAsync(userId, title, body, new Dictionary<string, string>
                {
                    ["type"] = type,
                    ["referenceId"] = referenceId?.ToString() ?? "",
                    ["notificationId"] = notification.NotificationId.ToString()
                });
            }

            return dto;
        }

        public async Task<List<NotificationDto>> GetNotificationsAsync(
            string userId, int page, int pageSize)
        {
            return await _context.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    Title = n.Title,
                    Body = n.Body,
                    Type = n.Type,
                    ReferenceId = n.ReferenceId,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task MarkAsReadAsync(int notificationId, string userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationId == notificationId && n.UserId == userId);

            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        // ExecuteUpdateAsync — single UPDATE statement
        public async Task MarkAllAsReadAsync(string userId)
        {
            await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        }

        public async Task DeleteNotificationAsync(int notificationId, string userId)
        {
            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.NotificationId == notificationId && n.UserId == userId);

            if (notification != null)
            {
                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
            }
        }
    }
}
