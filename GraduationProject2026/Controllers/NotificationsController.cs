using G_P2026.API.Base;
using G_P2026.Core.Features.Notifications.Commands.Models;
using G_P2026.Core.Features.Notifications.Queries.Models;
using G_P2026.Data.MetaDataApp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace G_P2026.API.Controllers
{
    [Authorize]
    public class NotificationsController : AppBaseController
    {
        [HttpGet(Router.Notifications.GetAll)]
        public async Task<IActionResult> GetNotifications(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return NewResult(await _mediator.Send(new GetNotificationsModel
            {
                Page = page,
                PageSize = pageSize,
                UserId = userId
            }));
        }

        [HttpGet(Router.Notifications.GetUnreadCount)]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return NewResult(await _mediator.Send(new GetUnreadCountModel
            {
                UserId = userId
            }));
        }

        [HttpPut(Router.Notifications.MarkAsRead)]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return NewResult(await _mediator.Send(new MarkNotificationReadModel
            {
                NotificationId = id,
                UserId = userId
            }));
        }

        [HttpPut(Router.Notifications.MarkAllAsRead)]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return NewResult(await _mediator.Send(new MarkAllNotificationsReadModel
            {
                UserId = userId
            }));
        }

        [HttpDelete(Router.Notifications.Delete)]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            return NewResult(await _mediator.Send(new DeleteNotificationModel
            {
                NotificationId = id,
                UserId = userId
            }));
        }
    }
}
