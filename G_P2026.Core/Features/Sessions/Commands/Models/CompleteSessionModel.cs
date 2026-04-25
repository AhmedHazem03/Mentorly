using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Sessions.Commands.Models
{
    public class CompleteSessionModel : IRequest<Response<bool>>
    {
        public int SessionId { get; set; }
        /// <summary>Set by the Controller from JWT claims.</summary>
        public string MentorId { get; set; } = null!;
    }
}
