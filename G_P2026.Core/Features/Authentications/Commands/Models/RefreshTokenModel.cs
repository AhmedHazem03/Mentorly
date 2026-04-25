using G_P2026.Core.Bases;
using G_P2026.Data.DTOs.Auth;
using MediatR;

namespace G_P2026.Core.Features.Authentications.Commands.Models
{
    public class RefreshTokenModel : IRequest<Response<AuthResponseDto>>
    {
        public string RefreshToken { get; set; } = string.Empty;
    }
}
