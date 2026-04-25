using G_P2026.API.Base;
using G_P2026.Core.Features.Reviews.Commands.Models;
using G_P2026.Core.Features.Reviews.Queries.Models;
using G_P2026.Data.MetaDataApp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace G_P2026.API.Controllers
{
    public class ReviewsController : AppBaseController
    {
        // ── Queries ────────────────────────────────────────────────────────

        [HttpGet(Router.Reviews.GetMentorReviews)]
        public async Task<IActionResult> GetMentorReviews(
            [FromRoute] string mentorId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var response = await _mediator.Send(new GetMentorReviewsModel
            {
                MentorId   = mentorId,
                PageNumber = pageNumber,
                PageSize   = pageSize
            });
            return NewResult(response);
        }

        [HttpGet(Router.Reviews.GetMentorRatingStats)]
        public async Task<IActionResult> GetMentorRatingStats([FromRoute] string mentorId)
        {
            var response = await _mediator.Send(new GetMentorRatingStatsModel
            {
                MentorId = mentorId
            });
            return NewResult(response);
        }

        [HttpGet(Router.Reviews.GetById)]
        [Authorize]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new GetReviewByIdModel
            {
                ReviewId = id,
                UserId   = userId
            });
            return NewResult(response);
        }

        [HttpGet(Router.Reviews.GetMyReviews)]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyReviews(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new GetMyReviewsModel
            {
                StudentId  = studentId,
                PageNumber = pageNumber,
                PageSize   = pageSize
            });
            return NewResult(response);
        }

        // ── Commands ───────────────────────────────────────────────────────

        [HttpPost(Router.Reviews.Create)]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Create([FromBody] CreateReviewModel model)
        {
            model.StudentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(model);
            return NewResult(response);
        }

        [HttpPut(Router.Reviews.Update)]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateReviewModel model)
        {
            model.ReviewId  = id;
            model.StudentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(model);
            return NewResult(response);
        }

        [HttpDelete(Router.Reviews.Delete)]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var studentId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value!;
            var response = await _mediator.Send(new DeleteReviewModel
            {
                ReviewId  = id,
                StudentId = studentId
            });
            return NewResult(response);
        }
    }
}
