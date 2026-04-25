using G_P2026.Core.Bases;
using G_P2026.Core.Features.Sessions.Queries.Models;
using G_P2026.Data.DTOs.Sessions;
using G_P2026.Services.Interfaces;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Queries.Handlers
{
    public class SessionQueryHandler : ResponseHandler,
        IRequestHandler<GetMySessionsModel, Response<List<SessionSummaryDto>>>,
        IRequestHandler<GetSessionByIdModel, Response<SessionDto>>,
        IRequestHandler<GetMentorSessionsModel, Response<List<SessionSummaryDto>>>,
        IRequestHandler<GetStudentSessionsModel, Response<List<StudentSessionSummaryDto>>>
    {
        private readonly ISessionService _sessionService;

        public SessionQueryHandler(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<Response<List<SessionSummaryDto>>> Handle(GetMySessionsModel request, CancellationToken cancellationToken)
        {
            var sessions = await _sessionService.GetMySessionsAsync(
                request.UserId, request.Status, request.SessionType,
                request.PageNumber, request.PageSize);

            if (sessions == null || !sessions.Any())
                return NotFound<List<SessionSummaryDto>>("لم يتم العثور على جلسات.");

            return Success(sessions);
        }

        public async Task<Response<SessionDto>> Handle(GetSessionByIdModel request, CancellationToken cancellationToken)
        {
            var session = await _sessionService.GetSessionByIdAsync(request.SessionId, request.UserId);
            if (session == null)
                return NotFound<SessionDto>("الجلسة غير موجودة.");

            return Success(session);
        }

        public async Task<Response<List<SessionSummaryDto>>> Handle(GetMentorSessionsModel request, CancellationToken cancellationToken)
        {
            var sessions = await _sessionService.GetMentorSessionsAsync(
                request.MentorId, request.Status,
                request.PageNumber, request.PageSize);

            if (sessions == null || !sessions.Any())
                return NotFound<List<SessionSummaryDto>>("لم يتم العثور على جلسات لهذا المرشد.");

            return Success(sessions);
        }

        public async Task<Response<List<StudentSessionSummaryDto>>> Handle(GetStudentSessionsModel request, CancellationToken cancellationToken)
        {
            var sessions = await _sessionService.GetStudentSessionsAsync(
                request.StudentId, request.Status, request.SessionType,
                request.PageNumber, request.PageSize);

            if (sessions == null || !sessions.Any())
                return NotFound<List<StudentSessionSummaryDto>>("لم يتم العثور على جلسات.");

            return Success(sessions);
        }
    }
}
