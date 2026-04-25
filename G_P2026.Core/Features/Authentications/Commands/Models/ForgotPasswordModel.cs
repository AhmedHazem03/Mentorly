using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Authentications.Commands.Models
{
    /// <summary>
    /// MediatR command for forgot password - sends reset email
    /// </summary>
    public class ForgotPasswordModel : IRequest<Response<bool>>
    {
        public string Email { get; set; } = string.Empty;
    }
}
