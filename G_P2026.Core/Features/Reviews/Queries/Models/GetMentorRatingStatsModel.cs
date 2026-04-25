using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Reviews;
using MediatR;

namespace G_P2026.Core.Features.Reviews.Queries.Models
{
    public class GetMentorRatingStatsModel : IRequest<Response<MentorRatingStatsDto>>
    {
        public string MentorId { get; set; } = null!;
    }
}
