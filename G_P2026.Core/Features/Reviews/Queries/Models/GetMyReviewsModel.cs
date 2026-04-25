using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Reviews;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Queries.Models
{
    public class GetMyReviewsModel : IRequest<Response<List<ReviewSummaryDto>>>
    {
        /// <summary>From JWT — NOT from request body.</summary>
        public string StudentId { get; set; } = null!;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
