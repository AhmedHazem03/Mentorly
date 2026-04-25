using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Commands.Models
{
    public class DeleteReviewModel : IRequest<Response<bool>>
    {
        public int ReviewId { get; set; }
        /// <summary>Set by Controller from JWT claims — to verify ownership.</summary>
        public string StudentId { get; set; } = null!;
    }
}
