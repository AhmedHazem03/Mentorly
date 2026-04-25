using AutoMapper;
using G_P2026.Core.Bases;
using G_P2026.Core.Features.Sessions.Commands.Models;
using G_P2026.Data.DTOs.Sessions;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Commands.Handlers
{
    public class SessionCommandHandler : ResponseHandler,
        IRequestHandler<CreateSessionModel, Response<SessionDto>>,
        IRequestHandler<UpdateSessionModel, Response<SessionDto>>,
        IRequestHandler<AcceptSessionModel, Response<bool>>,
        IRequestHandler<RejectSessionModel, Response<bool>>,
        IRequestHandler<CompleteSessionModel, Response<bool>>,
        IRequestHandler<CancelSessionModel, Response<bool>>
    {
        private readonly ISessionService _sessionService;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public SessionCommandHandler(
            ISessionService sessionService,
            INotificationService notificationService,
            IMapper mapper)
        {
            _sessionService = sessionService;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<Response<SessionDto>> Handle(CreateSessionModel request, CancellationToken cancellationToken)
        {
            try
            {
                var dto = _mapper.Map<CreateSessionDto>(request);
                var result = await _sessionService.CreateSessionAsync(dto, request.StudentId);

                // Notify mentor about the new session request
                await _notificationService.CreateNotificationAsync(
                    userId: result.MentorId,
                    title: "New Session Request",
                    body: $"You have a new session request from {result.StudentName}",
                    type: "SessionRequest",
                    referenceId: result.SessionId);

                return Created(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest<SessionDto>(ex.Message);
            }
        }

        public async Task<Response<SessionDto>> Handle(UpdateSessionModel request, CancellationToken cancellationToken)
        {
            try
            {
                var dto = _mapper.Map<UpdateSessionDto>(request);
                var result = await _sessionService.UpdateSessionAsync(dto, request.MentorId);
                if (result == null)
                    return NotFound<SessionDto>("الجلسة غير موجودة أو غير قابلة للتعديل.");

                return Success(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest<SessionDto>(ex.Message);
            }
        }

        public async Task<Response<bool>> Handle(AcceptSessionModel request, CancellationToken cancellationToken)
        {
            var accepted = await _sessionService.AcceptSessionAsync(request.SessionId, request.MentorId);
            if (!accepted)
                return NotFound<bool>("الجلسة غير موجودة أو ليست في حالة انتظار.");

            // Fetch session to get StudentId and MentorName for notification
            var session = await _sessionService.GetSessionByIdAsync(request.SessionId, request.MentorId);
            if (session != null)
            {
                await _notificationService.CreateNotificationAsync(
                    userId: session.StudentId,
                    title: "Session Accepted",
                    body: $"{session.MentorName} has accepted your session request",
                    type: "SessionAccepted",
                    referenceId: session.SessionId);
            }

            return Success(true, null);
        }

        public async Task<Response<bool>> Handle(RejectSessionModel request, CancellationToken cancellationToken)
        {
            var rejected = await _sessionService.RejectSessionAsync(request.SessionId, request.MentorId, request.RejectionReason);
            if (!rejected)
                return NotFound<bool>("الجلسة غير موجودة أو ليست في حالة انتظار.");

            // Fetch session to get StudentId and MentorName for notification
            var session = await _sessionService.GetSessionByIdAsync(request.SessionId, request.MentorId);
            if (session != null)
            {
                var body = string.IsNullOrEmpty(request.RejectionReason)
                    ? $"Your session request was rejected by {session.MentorName}"
                    : $"Your session request was rejected. Reason: {request.RejectionReason}";

                await _notificationService.CreateNotificationAsync(
                    userId: session.StudentId,
                    title: "Session Rejected",
                    body: body,
                    type: "SessionRejected",
                    referenceId: session.SessionId);
            }

            return Success(true, null);
        }

        public async Task<Response<bool>> Handle(CompleteSessionModel request, CancellationToken cancellationToken)
        {
            try
            {
                var completed = await _sessionService.CompleteSessionAsync(request.SessionId, request.MentorId);
                if (!completed)
                    return NotFound<bool>("الجلسة غير موجودة أو ليست في حالة مقبولة.");

                return Success(true, null);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest<bool>(ex.Message);
            }
        }

        public async Task<Response<bool>> Handle(CancelSessionModel request, CancellationToken cancellationToken)
        {
            try
            {
                var cancelled = await _sessionService.CancelSessionAsync(request.SessionId, request.UserId);
                if (!cancelled)
                    return NotFound<bool>("الجلسة غير موجودة أو لا يمكن إلغاؤها.");

                return Success(true, null);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest<bool>(ex.Message);
            }
        }
    }
}
