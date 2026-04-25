using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Sessions;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Queries.Models
{
    public class GetMentorSessionsModel : IRequest<Response<List<SessionSummaryDto>>>
    {
        public string MentorId { get; set; } = null!;
        public string Student_image_url { get; set; }
        public string? Status { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
