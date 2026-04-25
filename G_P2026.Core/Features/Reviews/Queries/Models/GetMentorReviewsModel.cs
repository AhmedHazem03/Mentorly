using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Reviews;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Queries.Models
{
    public class GetMentorReviewsModel : IRequest<Response<List<ReviewSummaryDto>>>
    {
        public string MentorId { get; set; } = null!;
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
