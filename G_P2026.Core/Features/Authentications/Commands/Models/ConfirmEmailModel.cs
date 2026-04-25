using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Authentications.Commands.Models
{
    /// <summary>
    /// MediatR command for email confirmation
    /// </summary>
    public class ConfirmEmailModel : IRequest<Response<bool>>
    {
        public string Email { get; set; } = string.Empty;
        public string Otp { get; set; } = string.Empty;
    }
}
