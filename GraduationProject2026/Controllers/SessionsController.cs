using G_P2026.API.Base;
using G_P2026.Core.Features.Sessions.Commands.Models;
using G_P2026.Core.Features.Sessions.Queries.Models;
using G_P2026.Data.MetaDataApp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace G_P2026.API.Controllers
{
    public class SessionsController : AppBaseController
    {
        // ── Queries ────────────────────────────────────────────────────────

        /// <summary>Get my sessions with optional filters (status, sessionType) — paginated</summary>
        [HttpGet(Router.Sessions.GetAll)]
        [Authorize]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? status,
            [FromQuery] string? sessionType,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new GetMySessionsModel
            {
                UserId = userId,
                Status = status,
                SessionType = sessionType,
                PageNumber = pageNumber,
                PageSize = pageSize
            });
            return NewResult(response);
        }

        /// <summary>Get a single session by ID — IDOR-protected (only participants can view)</summary>
        [HttpGet(Router.Sessions.GetById)]
        [Authorize]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new GetSessionByIdModel
            {
                SessionId = id,
                UserId = userId
            });
            return NewResult(response);
        }

        /// <summary>Get all sessions for a specific mentor — Mentor-only, JWT must match route mentorId</summary>
        [HttpGet(Router.Sessions.GetMentorSessions)]
        [Authorize(Roles = "Mentor")]
        public async Task<IActionResult> GetMentorSessions(
            [FromRoute] string mentorId,
            [FromQuery] string? status,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            // ⚠️ Privacy: JWT mentorId MUST match route mentorId to prevent StudentName exposure
            var jwtMentorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            if (jwtMentorId != mentorId)
                return Forbid();

            var response = await _mediator.Send(new GetMentorSessionsModel
            {
                MentorId = mentorId,
                Status = status,
                PageNumber = pageNumber,
                PageSize = pageSize
            });
            return NewResult(response);
        }

        /// <summary>Get all sessions for the authenticated student with optional filters — Student-only</summary>
        [HttpGet(Router.Sessions.GetStudentSessions)]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentSessions(
            [FromQuery] string? status,
            [FromQuery] string? sessionType,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new GetStudentSessionsModel
            {
                StudentId  = studentId,
                Status     = status,
                SessionType = sessionType,
                PageNumber = pageNumber,
                PageSize   = pageSize
            });
            return NewResult(response);
        }

        // ── Commands ───────────────────────────────────────────────────────

        /// <summary>Student requests a new session with a mentor</summary>
        [HttpPost(Router.Sessions.Create)]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Create([FromBody] CreateSessionModel model)
        {
            // ⚠️ Security: StudentId always from JWT — never from request body
            model.StudentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(model);
            return NewResult(response);
        }

        /// <summary>Mentor accepts a pending session</summary>
        [HttpPut(Router.Sessions.Accept)]
        [Authorize(Roles = "Mentor")]
        public async Task<IActionResult> Accept([FromRoute] int id)
        {
            var mentorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new AcceptSessionModel
            {
                SessionId = id,
                MentorId = mentorId
            });
            return NewResult(response);
        }

        /// <summary>Mentor rejects a pending session with optional reason</summary>
        [HttpPut(Router.Sessions.Reject)]
        [Authorize(Roles = "Mentor")]
        public async Task<IActionResult> Reject([FromRoute] int id, [FromBody] RejectSessionModel model)
        {
            // ⚠️ SessionId always from route — never trust body
            model.SessionId = id;
            model.MentorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(model);
            return NewResult(response);
        }

        /// <summary>Mentor marks an accepted session as completed (only after scheduled time)</summary>
        [HttpPut(Router.Sessions.Complete)]
        [Authorize(Roles = "Mentor")]
        public async Task<IActionResult> Complete([FromRoute] int id)
        {
            var mentorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new CompleteSessionModel
            {
                SessionId = id,
                MentorId = mentorId
            });
            return NewResult(response);
        }

        /// <summary>Cancel a pending or accepted session (Student or Mentor — 12h minimum notice)</summary>
        [HttpPut(Router.Sessions.Cancel)]
        [Authorize]
        public async Task<IActionResult> Cancel([FromRoute] int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new CancelSessionModel
            {
                SessionId = id,
                UserId = userId
            });
            return NewResult(response);
        }

        /// <summary>Mentor updates session details (notes, link, type, time) — Pending/Accepted only</summary>
        [HttpPut(Router.Sessions.Update)]
        [Authorize(Roles = "Mentor")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateSessionModel model)
        {
            // ⚠️ SessionId from route + MentorId from JWT — never from body
            model.SessionId = id;
            model.MentorId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(model);
            return NewResult(response);
        }
    }
}
