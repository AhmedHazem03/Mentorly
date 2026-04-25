using G_P2026.API.Base;
using G_P2026.Core.Features.Tracks.Commands.Models;
using G_P2026.Core.Features.Tracks.Queries.Models;
using G_P2026.Data.MetaDataApp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace G_P2026.API.Controllers
{
    public class TracksController : AppBaseController
    {
        // ── Queries ────────────────────────────────────────────────────────

        /// <summary>Get all tracks with optional filters (type, isActive)</summary>
        [HttpGet(Router.Tracks.GetAll)]
        public async Task<IActionResult> GetAll([FromQuery] string? type, [FromQuery] bool? isActive)
        {
            var response = await _mediator.Send(new GetAllTracksModel { Type = type, IsActive = isActive });
            return NewResult(response);
        }

        /// <summary>Get a single track by ID including mentors and sessions counts</summary>
        [HttpGet(Router.Tracks.GetById)]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var response = await _mediator.Send(new GetTrackByIdModel { TrackId = id });
            return NewResult(response);
        }

        /// <summary>Get all mentors assigned to a track</summary>
        [HttpGet(Router.Tracks.GetMentors)]
        public async Task<IActionResult> GetMentors([FromRoute] int id)
        {
            var response = await _mediator.Send(new GetTrackMentorsModel { TrackId = id });
            return NewResult(response);
        }

        // ── Commands ───────────────────────────────────────────────────────

        /// <summary>Create a new track (Admin only)</summary>
        [HttpPost(Router.Tracks.Create)]
        public async Task<IActionResult> Create([FromForm] CreateTrackModel model)
        {
            var response = await _mediator.Send(model);
            return NewResult(response);
        }

        /// <summary>Update an existing track (Admin only)</summary>
        [HttpPut(Router.Tracks.Update)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] UpdateTrackModel model)
        {
            model.TrackId = id;
            var response = await _mediator.Send(model);
            return NewResult(response);
        }

        /// <summary>Soft-delete a track — sets IsActive = false (Admin only)</summary>
        [HttpDelete(Router.Tracks.Delete)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var response = await _mediator.Send(new DeleteTrackModel { TrackId = id });
            return NewResult(response);
        }

        /// <summary>Assign a mentor to a track (Admin only)</summary>
        [HttpPost(Router.Tracks.AddMentor)]
        public async Task<IActionResult> AddMentor([FromRoute] int trackId, [FromRoute] string mentorId)
        {
            var response = await _mediator.Send(new AddMentorToTrackModel { TrackId = trackId, MentorId = mentorId });
            return NewResult(response);
        }

        /// <summary>Remove a mentor from a track (Admin only)</summary>
        [HttpDelete(Router.Tracks.RemoveMentor)]
        public async Task<IActionResult> RemoveMentor([FromRoute] int trackId, [FromRoute] string mentorId)
        {
            var response = await _mediator.Send(new RemoveMentorFromTrackModel { TrackId = trackId, MentorId = mentorId });
            return NewResult(response);
        }
    }
}
