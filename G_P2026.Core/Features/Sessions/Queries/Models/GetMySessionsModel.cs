using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Sessions;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Queries.Models
{
    public class GetMySessionsModel : IRequest<Response<List<SessionSummaryDto>>>
    {
        public string UserId { get; set; } = null!;       // Populated from JWT claims — never from user input
        public string? Status { get; set; }               // Optional filter: Pending/Accepted/Rejected/Completed/Cancelled
        public string? SessionType { get; set; }          // Optional filter: Online/Offline
        public int PageNumber { get; set; } = 1;

        public string? Image_Url { get; set; }
        public int PageSize { get; set; } = 10;
    }
}
