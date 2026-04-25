using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Reviews;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Commands.Models
{
    public class CreateReviewModel : IRequest<Response<ReviewDto>>
    {
        public string MentorId { get; set; } = null!;
        /// <summary>Set by Controller from JWT claims — NOT from request body.</summary>
        public string StudentId { get; set; } = null!;
        public int? SessionId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public bool IsAnonymous { get; set; }
    }
}
