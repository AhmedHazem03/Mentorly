using G_P2026.Core.Bases;
using G_P2026.Core.Features.Notifications.Commands.Models;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Notifications.Commands.Handlers
{
    public class NotificationCommandHandler : ResponseHandler,
        IRequestHandler<MarkNotificationReadModel, Response<bool>>,
        IRequestHandler<MarkAllNotificationsReadModel, Response<bool>>,
        IRequestHandler<DeleteNotificationModel, Response<bool>>
    {
        private readonly INotificationService _notificationService;

        public NotificationCommandHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<Response<bool>> Handle(
            MarkNotificationReadModel request, CancellationToken cancellationToken)
        {
            await _notificationService.MarkAsReadAsync(request.NotificationId, request.UserId);
            return Success(true);
        }

        public async Task<Response<bool>> Handle(
            MarkAllNotificationsReadModel request, CancellationToken cancellationToken)
        {
            await _notificationService.MarkAllAsReadAsync(request.UserId);
            return Success(true);
        }

        public async Task<Response<bool>> Handle(
            DeleteNotificationModel request, CancellationToken cancellationToken)
        {
            await _notificationService.DeleteNotificationAsync(request.NotificationId, request.UserId);
            return Deleted<bool>();
        }
    }
}
