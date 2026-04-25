using G_P2026.Core.Bases;
using G_P2026.Core.Features.Chat.Commands.Models;
using G_P2026.Data.DTOs.Chat;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Chat.Commands.Handlers
{
    public class ChatCommandHandler : ResponseHandler,
        IRequestHandler<CreateConversationModel, Response<ConversationDto>>,
        IRequestHandler<SendMessageModel, Response<MessageDto>>,
        IRequestHandler<MarkMessagesReadModel, Response<bool>>
    {
        private readonly IChatService _chatService;

        public ChatCommandHandler(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task<Response<ConversationDto>> Handle(
            CreateConversationModel request, CancellationToken cancellationToken)
        {
            var result = await _chatService.GetOrCreateConversationAsync(
                request.CurrentUserId, request.OtherUserId, request.SessionId);

            return Created(result);
        }

        public async Task<Response<MessageDto>> Handle(
            SendMessageModel request, CancellationToken cancellationToken)
        {
            var isInConversation = await _chatService
                .IsUserInConversationAsync(request.ConversationId, request.SenderId);

            if (!isInConversation)
                return Unauthorized<MessageDto>("أنت لست مشاركاً في هذه المحادثة.");

            var result = await _chatService.SendMessageAsync(
                request.ConversationId,
                request.SenderId,
                request.Content,
                request.MessageType,
                request.AttachmentUrl,
                request.AttachmentName,
                request.ClientMessageId);

            return Created(result);
        }

        public async Task<Response<bool>> Handle(
            MarkMessagesReadModel request, CancellationToken cancellationToken)
        {
            var isInConversation = await _chatService
                .IsUserInConversationAsync(request.ConversationId, request.UserId);

            if (!isInConversation)
                return Unauthorized<bool>("أنت لست مشاركاً في هذه المحادثة.");

            await _chatService.MarkMessagesAsReadAsync(request.ConversationId, request.UserId);
            return Success(true);
        }
    }
}
