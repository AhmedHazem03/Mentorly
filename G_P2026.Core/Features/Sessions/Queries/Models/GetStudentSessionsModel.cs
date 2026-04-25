using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Sessions;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Queries.Models
{
    public class GetStudentSessionsModel : IRequest<Response<List<StudentSessionSummaryDto>>>
    {
        /// <summary>Populated from JWT claims — never from user input.</summary>
        public string StudentId { get; set; } = null!;
        public string? Status { get; set; }       // Optional filter: Pending/Accepted/Rejected/Completed/Cancelled
        public string? SessionType { get; set; }  // Optional filter: Online/Offline
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
