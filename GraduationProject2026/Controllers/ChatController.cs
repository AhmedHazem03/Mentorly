using G_P2026.API.Base;
using G_P2026.Core.Features.Chat.Commands.Models;
using G_P2026.Core.Features.Chat.Queries.Models;
using G_P2026.Data.MetaDataApp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace G_P2026.API.Controllers
{
    [Authorize]
    public class ChatController : AppBaseController
    {
        [HttpGet(Router.Chat.GetConversations)]
        public async Task<IActionResult> GetConversations(
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();
            return NewResult(await _mediator.Send(new GetConversationsModel
            {
                Page = page,
                PageSize = pageSize,
                UserId = userId
            }));
        }

        [HttpPost(Router.Chat.CreateConversation)]
        public async Task<IActionResult> CreateConversation([FromBody] CreateConversationModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();
            model.CurrentUserId = userId;
            return NewResult(await _mediator.Send(model));
        }

        [HttpGet(Router.Chat.GetMessages)]
        public async Task<IActionResult> GetMessages(
            [FromRoute] int conversationId,
            [FromQuery] int? beforeMessageId = null,
            [FromQuery] int take = 50)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();
            return NewResult(await _mediator.Send(new GetMessagesModel
            {
                ConversationId = conversationId,
                BeforeMessageId = beforeMessageId,
                Take = take,
                UserId = userId
            }));
        }

        [HttpGet(Router.Chat.GetMessagesAfter)]
        public async Task<IActionResult> GetMessagesAfter(
            [FromRoute] int conversationId,
            [FromRoute] int afterMessageId,
            [FromQuery] int take = 100)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();
            return NewResult(await _mediator.Send(new GetMessagesAfterModel
            {
                ConversationId = conversationId,
                AfterMessageId = afterMessageId,
                Take = take,
                UserId = userId
            }));
        }

        [HttpPost(Router.Chat.SendMessage)]
        public async Task<IActionResult> SendMessage(
            [FromRoute] int conversationId, [FromBody] SendMessageModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();
            model.ConversationId = conversationId;
            model.SenderId = userId;
            return NewResult(await _mediator.Send(model));
        }

        [HttpPut(Router.Chat.MarkAsRead)]
        public async Task<IActionResult> MarkAsRead([FromRoute] int conversationId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();
            return NewResult(await _mediator.Send(new MarkMessagesReadModel
            {
                ConversationId = conversationId,
                UserId = userId
            }));
        }

        [HttpGet(Router.Chat.GetUnreadCount)]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();
            return NewResult(await _mediator.Send(new GetUnreadMessagesCountModel
            {
                UserId = userId
            }));
        }
    }
}
