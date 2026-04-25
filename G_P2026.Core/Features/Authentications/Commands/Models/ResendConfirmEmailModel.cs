using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Authentications.Commands.Models
{
    /// <summary>
    /// MediatR command for resending email confirmation OTP
    /// </summary>
    public class ResendConfirmEmailModel : IRequest<Response<bool>>
    {
        public string Email { get; set; } = string.Empty;
    }
}
