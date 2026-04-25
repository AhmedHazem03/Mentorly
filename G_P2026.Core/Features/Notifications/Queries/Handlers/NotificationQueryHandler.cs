using G_P2026.Core.Bases;
using G_P2026.Core.Features.Notifications.Queries.Models;
using G_P2026.Data.DTOs.Chat;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Notifications.Queries.Handlers
{
    public class NotificationQueryHandler : ResponseHandler,
        IRequestHandler<GetNotificationsModel, Response<List<NotificationDto>>>,
        IRequestHandler<GetUnreadCountModel, Response<int>>
    {
        private readonly INotificationService _notificationService;

        public NotificationQueryHandler(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task<Response<List<NotificationDto>>> Handle(
            GetNotificationsModel request, CancellationToken cancellationToken)
        {
            var result = await _notificationService.GetNotificationsAsync(
                request.UserId, request.Page, request.PageSize);
            return Success(result);
        }

        public async Task<Response<int>> Handle(
            GetUnreadCountModel request, CancellationToken cancellationToken)
        {
            var count = await _notificationService.GetUnreadCountAsync(request.UserId);
            return Success(count);
        }
    }
}
