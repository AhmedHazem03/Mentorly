using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Reviews;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Queries.Models
{
    public class GetReviewByIdModel : IRequest<Response<ReviewDto>>
    {
        public int ReviewId { get; set; }
        /// <summary>From JWT — used for anonymous unmask if requester is the owner.</summary>
        public string UserId { get; set; } = null!;
    }
}
