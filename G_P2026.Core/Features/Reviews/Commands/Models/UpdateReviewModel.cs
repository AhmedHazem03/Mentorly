using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Reviews;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Commands.Models
{
    public class UpdateReviewModel : IRequest<Response<ReviewDto>>
    {
        public int ReviewId { get; set; }
        /// <summary>Set by Controller from JWT claims — to verify ownership.</summary>
        public string StudentId { get; set; } = null!;
        public int? Rating { get; set; }
        public string? Comment { get; set; }
        public bool? IsAnonymous { get; set; }
    }
}
