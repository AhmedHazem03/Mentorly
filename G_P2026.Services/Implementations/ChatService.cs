using G_P2026.Data.DTOs.Chat;
using G_P2026.Data.Entities;
using G_P2026.Infastructure.Context;
using G_P2026.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace G_P2026.Services.Implementations
{
    public class ChatService : IChatService
    {
        private static class NotificationTypes
        {
            public const string NewMessage = "NewMessage";
        }

        private readonly APP_Identity _context;
        private readonly ISignalRChatNotifier _chatNotifier;
        private readonly INotificationService _notificationService;
        private readonly IOnlineUserTracker _onlineTracker;
        private readonly ILogger<ChatService> _logger;

        public ChatService(
            APP_Identity context,
            ISignalRChatNotifier chatNotifier,
            INotificationService notificationService,
            IOnlineUserTracker onlineTracker,
            ILogger<ChatService> logger)
        {
            _context = context;
            _chatNotifier = chatNotifier;
            _notificationService = notificationService;
            _onlineTracker = onlineTracker;
            _logger = logger;
        }

        public async Task<ConversationDto> GetOrCreateConversationAsync(
            string userId, string otherUserId, int? sessionId)
        {
            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c =>
                    (c.StudentId == userId && c.MentorId == otherUserId) ||
                    (c.StudentId == otherUserId && c.MentorId == userId));

            if (conversation == null)
            {
                // Determine who is Student and who is Mentor
                var userRoles = await _context.UserRoles
                    .Where(ur => ur.UserId == userId || ur.UserId == otherUserId)
                    .Join(_context.Roles, ur => ur.RoleId, r => r.Id,
                          (ur, r) => new { ur.UserId, r.Name })
                    .ToListAsync();

                // Build per-user role sets to handle multi-role users correctly.
                var userRoleSet      = new HashSet<string>(userRoles.Where(x => x.UserId == userId).Select(x => x.Name!));
                var otherUserRoleSet = new HashSet<string>(userRoles.Where(x => x.UserId == otherUserId).Select(x => x.Name!));

                // Resolve: who is Student and who is Mentor?
                // If both have both roles, the caller (userId) is treated as Student.
                string studentId, mentorId;
                if (userRoleSet.Contains("Student") && otherUserRoleSet.Contains("Mentor"))
                {
                    studentId = userId;
                    mentorId  = otherUserId;
                }
                else if (userRoleSet.Contains("Mentor") && otherUserRoleSet.Contains("Student"))
                {
                    studentId = otherUserId;
                    mentorId  = userId;
                }
                else
                {
                    throw new InvalidOperationException(
                        "A conversation requires one participant with the Student role and the other with the Mentor role. " +
                        $"Roles found — {userId}: [{string.Join(", ", userRoleSet)}], {otherUserId}: [{string.Join(", ", otherUserRoleSet)}].");
                }

                conversation = new Conversation
                {
                    StudentId = studentId,
                    MentorId = mentorId,
                    SessionId = sessionId,
                    CreatedAt = DateTime.UtcNow
                };

                // Race Condition protection: unique constraint catches concurrent inserts
                try
                {
                    _context.Conversations.Add(conversation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogInformation(ex,
                        "Race condition creating conversation between {UserId} and {OtherUserId}; fetching existing record.",
                        userId, otherUserId);
                    _context.Entry(conversation).State = EntityState.Detached;
                    conversation = await _context.Conversations
                        .FirstAsync(c =>
                            (c.StudentId == studentId && c.MentorId == mentorId) ||
                            (c.StudentId == mentorId && c.MentorId == studentId));
                }
            }

            return await MapConversationDtoAsync(conversation, userId);
        }

        public async Task<List<ConversationDto>> GetUserConversationsAsync(
            string userId, int page, int pageSize)
        {
            var conversations = await _context.Conversations
                .AsNoTracking()
                .Where(c => c.StudentId == userId || c.MentorId == userId)
                .OrderByDescending(c => c.LastMessageAt ?? c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            if (conversations.Count == 0)
                return new List<ConversationDto>();

            var convIds      = conversations.Select(c => c.ConversationId).ToList();
            var otherUserIds = conversations
                .Select(c => c.StudentId == userId ? c.MentorId : c.StudentId)
                .Distinct()
                .ToList();

            // Batch 1: all "other side" users — 1 query instead of N FindAsync calls
            var otherUsers = await _context.Users
                .AsNoTracking()
                .Where(u => otherUserIds.Contains(u.Id))
                .Select(u => new { u.Id, u.UserName, u.ProfileImageUrl })
                .ToDictionaryAsync(u => u.Id);

            // Batch 2: last message content + type per conversation — 1 query
            // (correlated subqueries inside GROUP BY, single DB round-trip)
            var lastMessages = await _context.Messages
                .AsNoTracking()
                .Where(m => convIds.Contains(m.ConversationId))
                .GroupBy(m => m.ConversationId)
                .Select(g => new
                {
                    ConversationId = g.Key,
                    Content     = g.OrderByDescending(m => m.SentAt).Select(m => m.Content).FirstOrDefault(),
                    MessageType = g.OrderByDescending(m => m.SentAt).Select(m => m.MessageType).FirstOrDefault()
                })
                .ToDictionaryAsync(x => x.ConversationId);

            // Batch 3: unread counts per conversation — 1 query
            var unreadCounts = await _context.Messages
                .AsNoTracking()
                .Where(m => convIds.Contains(m.ConversationId)
                         && m.SenderId != userId
                         && !m.IsRead)
                .GroupBy(m => m.ConversationId)
                .Select(g => new { ConversationId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ConversationId, x => x.Count);

            return conversations.Select(conv =>
            {
                var otherUserId = conv.StudentId == userId ? conv.MentorId : conv.StudentId;
                otherUsers.TryGetValue(otherUserId, out var otherUser);
                lastMessages.TryGetValue(conv.ConversationId, out var lastMsg);
                unreadCounts.TryGetValue(conv.ConversationId, out var unread);

                return new ConversationDto
                {
                    ConversationId  = conv.ConversationId,
                    OtherUserId     = otherUserId,
                    OtherUserName   = otherUser?.UserName,
                    OtherUserImage  = otherUser?.ProfileImageUrl,
                    LastMessage     = lastMsg?.Content,
                    LastMessageType = lastMsg?.MessageType,
                    LastMessageAt   = conv.LastMessageAt,
                    UnreadCount     = unread,
                    SessionId       = conv.SessionId
                };
            }).ToList();
        }

        /// <summary>
        /// Returns up to <paramref name="take"/> messages (default 50, server cap 100)
        /// before <paramref name="beforeMessageId"/>, ordered newest-first.
        /// </summary>
        public async Task<List<MessageDto>> GetMessagesAsync(
            int conversationId, string userId, int? beforeMessageId, int take = 50)
        {
            if (!await IsUserInConversationAsync(conversationId, userId))
                throw new UnauthorizedAccessException("User is not a participant in this conversation.");

            take = Math.Min(take, 100);

            return await BuildMessageQuery(conversationId, userId)
                .Where(dto => !beforeMessageId.HasValue || dto.MessageId < beforeMessageId.Value)
                .OrderByDescending(dto => dto.SentAt)
                .Take(take)
                .ToListAsync();
        }

        /// <summary>
        /// Reconnection support — returns up to <paramref name="take"/> messages (default 100, server cap 200)
        /// after <paramref name="afterMessageId"/>, ordered oldest-first.
        /// </summary>
        public async Task<List<MessageDto>> GetMessagesAfterAsync(
            int conversationId, string userId, int afterMessageId, int take = 100)
        {
            if (!await IsUserInConversationAsync(conversationId, userId))
                throw new UnauthorizedAccessException("User is not a participant in this conversation.");

            take = Math.Min(take, 200);

            return await BuildMessageQuery(conversationId, userId)
                .Where(dto => dto.MessageId > afterMessageId)
                .OrderBy(dto => dto.SentAt)
                .Take(take)
                .ToListAsync();
        }

        public async Task<MessageDto> SendMessageAsync(
            int conversationId, string senderId, string? content,
            string messageType, string? attachmentUrl, string? attachmentName,
            Guid? clientMessageId = null)
        {
            // Treat well-known "null-equivalent" GUIDs as no clientMessageId.
            if (clientMessageId == Guid.Empty ||
                clientMessageId == new Guid("3fa85f64-5717-4562-b3fc-2c963f66afa6"))
                clientMessageId = null;

            // Fetch sender early — reused by idempotency paths and the happy path.
            var sender = await _context.Users.FindAsync(senderId);

            // Idempotency: return existing message when client retries with the same key.
            if (clientMessageId.HasValue)
            {
                var existing = await _context.Messages
                    .FirstOrDefaultAsync(m =>
                        m.ConversationId == conversationId &&
                        m.SenderId == senderId &&
                        m.ClientMessageId == clientMessageId.Value);

                if (existing != null)
                    return ToMessageDto(existing, sender?.UserName, isMine: true);
            }

            var message = new Message
            {
                ConversationId = conversationId,
                SenderId = senderId,
                ClientMessageId = clientMessageId,
                Content = content,
                MessageType = messageType,
                AttachmentUrl = attachmentUrl,
                AttachmentName = attachmentName,
                SentAt = DateTime.UtcNow
            };

            _context.Messages.Add(message);

            var conversation = await _context.Conversations.FindAsync(conversationId);
            if (conversation != null)
                conversation.LastMessageAt = message.SentAt;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return HandleSaveMessageException(ex, message, conversation, conversationId, senderId, sender?.UserName, clientMessageId);
            }

            if (conversation == null)
            {
                _logger.LogWarning(
                    "Conversation {ConversationId} not found after saving message {MessageId}. Broadcast and notification skipped.",
                    conversationId, message.MessageId);
            }

            var dto = ToMessageDto(message, sender?.UserName, isMine: true);

            if (conversation != null)
                await BroadcastAndNotifyAsync(conversation, dto, senderId, sender?.UserName, content);

            return dto;
        }

        // ExecuteUpdateAsync — single SQL UPDATE instead of N+1 queries
        public async Task MarkMessagesAsReadAsync(int conversationId, string userId)
        {
            if (!await IsUserInConversationAsync(conversationId, userId))
                throw new UnauthorizedAccessException("User is not a participant in this conversation.");

            var now = DateTime.UtcNow;

            await _context.Messages
                .Where(m => m.ConversationId == conversationId
                         && m.SenderId != userId
                         && !m.IsRead)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(m => m.IsRead, true)
                    .SetProperty(m => m.ReadAt, now));

            await _chatNotifier.BroadcastMessagesReadAsync(conversationId, userId, now);
        }

        public async Task<int> GetUnreadMessagesCountAsync(string userId)
        {
            // Explicit JOIN avoids the implicit navigation-property join that could
            // behave unexpectedly if lazy loading is not configured correctly.
            return await (
                from m in _context.Messages.AsNoTracking()
                join c in _context.Conversations.AsNoTracking()
                    on m.ConversationId equals c.ConversationId
                where (c.StudentId == userId || c.MentorId == userId)
                      && m.SenderId != userId
                      && !m.IsRead
                select m).CountAsync();
        }

        public async Task<bool> IsUserInConversationAsync(int conversationId, string userId)
        {
            return await _context.Conversations
                .AnyAsync(c => c.ConversationId == conversationId
                            && (c.StudentId == userId || c.MentorId == userId));
        }

        // ── Private helpers ──────────────────────────────────────────────

        /// <summary>
        /// Shared IQueryable for both <see cref="GetMessagesAsync"/> and <see cref="GetMessagesAfterAsync"/>.
        /// Caller adds direction filter, ordering, and <c>.Take()</c>.
        /// </summary>
        private IQueryable<MessageDto> BuildMessageQuery(int conversationId, string userId)
        {
            return from m in _context.Messages.AsNoTracking()
                   join u in _context.Users.AsNoTracking() on m.SenderId equals u.Id into sg
                   from u in sg.DefaultIfEmpty()
                   where m.ConversationId == conversationId
                   select new MessageDto
                   {
                       MessageId       = m.MessageId,
                       ClientMessageId = m.ClientMessageId,
                       ConversationId  = m.ConversationId,
                       SenderId        = m.SenderId,
                       SenderName      = u.UserName,
                       Content         = m.Content,
                       MessageType     = m.MessageType,
                       AttachmentUrl   = m.AttachmentUrl,
                       AttachmentName  = m.AttachmentName,
                       IsRead          = m.IsRead,
                       SentAt          = m.SentAt,
                       ReadAt          = m.ReadAt,
                       IsMine          = m.SenderId == userId
                   };
        }

        private static MessageDto ToMessageDto(Message m, string? senderName, bool isMine) => new()
        {
            MessageId       = m.MessageId,
            ClientMessageId = m.ClientMessageId,
            ConversationId  = m.ConversationId,
            SenderId        = m.SenderId,
            SenderName      = senderName,
            Content         = m.Content,
            MessageType     = m.MessageType,
            AttachmentUrl   = m.AttachmentUrl,
            AttachmentName  = m.AttachmentName,
            IsRead          = m.IsRead,
            SentAt          = m.SentAt,
            ReadAt          = m.ReadAt,
            IsMine          = isMine
        };

        /// <summary>
        /// Handles <see cref="DbUpdateException"/> during message save.
        /// Returns an idempotent DTO when the failure is a known duplicate-key race,
        /// otherwise re-throws.
        /// </summary>
        private MessageDto HandleSaveMessageException(
            DbUpdateException ex,
            Message message,
            Conversation? conversation,
            int conversationId,
            string senderId,
            string? senderName,
            Guid? clientMessageId)
        {
            // Detach failed entities so the context is clean for recovery queries.
            _context.Entry(message).State = EntityState.Detached;
            if (conversation != null)
                _context.Entry(conversation).State = EntityState.Detached;

            _logger.LogWarning(ex,
                "DbUpdateException saving message to conversation {ConversationId} (clientMessageId={ClientMessageId})",
                conversationId, clientMessageId);

            if (clientMessageId.HasValue)
            {
                // Race: another request for the same sender + clientMessageId won the insert.
                var duplicate = _context.Messages
                    .AsNoTracking()
                    .FirstOrDefault(m =>
                        m.ConversationId == conversationId &&
                        m.SenderId == senderId &&
                        m.ClientMessageId == clientMessageId.Value);

                if (duplicate != null)
                    return ToMessageDto(duplicate, senderName, isMine: true);

                // Cross-sender collision (old index without SenderId).
                var crossSenderExists = _context.Messages
                    .AsNoTracking()
                    .Any(m =>
                        m.ConversationId == conversationId &&
                        m.ClientMessageId == clientMessageId.Value);

                if (crossSenderExists)
                    throw new InvalidOperationException(
                        "The clientMessageId is already used by another participant in this conversation. " +
                        "Please use a freshly generated GUID as your idempotency key.");
            }

            throw ex;
        }

        private async Task BroadcastAndNotifyAsync(
            Conversation conversation, MessageDto dto,
            string senderId, string? senderName, string? content)
        {
            var broadcastDto = dto with { IsMine = false };

            var receiverId = conversation.StudentId == senderId
                ? conversation.MentorId
                : conversation.StudentId;

            await _chatNotifier.BroadcastMessageAsync(conversation.ConversationId, broadcastDto, receiverId);

            var preview = content?.Length > 100
                ? content[..100] + "..."
                : content ?? "Attachment";

            await _notificationService.CreateNotificationAsync(
                userId: receiverId,
                title: $"New message from {senderName}",
                body: preview,
                type: NotificationTypes.NewMessage,
                referenceId: conversation.ConversationId);
        }

        /// <summary>
        /// Used only by <see cref="GetOrCreateConversationAsync"/> for a single conversation.
        /// For bulk loading, <see cref="GetUserConversationsAsync"/> uses batched queries instead.
        /// </summary>
        private async Task<ConversationDto> MapConversationDtoAsync(Conversation conv, string currentUserId)
        {
            var otherUserId = conv.StudentId == currentUserId ? conv.MentorId : conv.StudentId;
            var otherUser = await _context.Users.FindAsync(otherUserId);

            var lastMessage = await _context.Messages
                .AsNoTracking()
                .Where(m => m.ConversationId == conv.ConversationId)
                .OrderByDescending(m => m.SentAt)
                .FirstOrDefaultAsync();

            var unreadCount = await _context.Messages
                .CountAsync(m => m.ConversationId == conv.ConversationId
                              && m.SenderId != currentUserId
                              && !m.IsRead);

            return new ConversationDto
            {
                ConversationId = conv.ConversationId,
                OtherUserId = otherUserId,
                OtherUserName = otherUser?.UserName,
                OtherUserImage = otherUser?.ProfileImageUrl,
                LastMessage = lastMessage?.Content,
                LastMessageType = lastMessage?.MessageType,
                LastMessageAt = conv.LastMessageAt,
                UnreadCount = unreadCount,
                SessionId = conv.SessionId
            };
        }
    }
}
