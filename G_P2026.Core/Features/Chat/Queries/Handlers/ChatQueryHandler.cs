using G_P2026.Core.Bases;
using G_P2026.Core.Features.Chat.Queries.Models;
using G_P2026.Data.DTOs.Chat;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Chat.Queries.Handlers
{
    public class ChatQueryHandler : ResponseHandler,
        IRequestHandler<GetConversationsModel, Response<List<ConversationDto>>>,
        IRequestHandler<GetMessagesModel, Response<List<MessageDto>>>,
        IRequestHandler<GetMessagesAfterModel, Response<List<MessageDto>>>,
        IRequestHandler<GetUnreadMessagesCountModel, Response<int>>
    {
        private readonly IChatService _chatService;

        public ChatQueryHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<Response<List<ConversationDto>>> Handle(
            GetConversationsModel request, CancellationToken cancellationToken)
        {
            var result = await _chatService.GetUserConversationsAsync(
                request.UserId, request.Page, request.PageSize);
            return Success(result);
        }

        public async Task<Response<List<MessageDto>>> Handle(
            GetMessagesModel request, CancellationToken cancellationToken)
        {
            var isInConversation = await _chatService
                .IsUserInConversationAsync(request.ConversationId, request.UserId);

            if (!isInConversation)
                return Unauthorized<List<MessageDto>>("أنت لست مشاركاً في هذه المحادثة.");

            var result = await _chatService.GetMessagesAsync(
                request.ConversationId, request.UserId, request.BeforeMessageId, request.Take);

            var hasMore = result.Count == request.Take;
            return Success(result, new { hasMore, count = result.Count });
        }

        public async Task<Response<List<MessageDto>>> Handle(
            GetMessagesAfterModel request, CancellationToken cancellationToken)
        {
            var isInConversation = await _chatService
                .IsUserInConversationAsync(request.ConversationId, request.UserId);

            if (!isInConversation)
                return Unauthorized<List<MessageDto>>("أنت لست مشاركاً في هذه المحادثة.");

            var result = await _chatService.GetMessagesAfterAsync(
                request.ConversationId, request.UserId, request.AfterMessageId, request.Take);
            return Success(result);
        }

        public async Task<Response<int>> Handle(
            GetUnreadMessagesCountModel request, CancellationToken cancellationToken)
        {
            var count = await _chatService.GetUnreadMessagesCountAsync(request.UserId);
            return Success(count);
        }
    }
}
