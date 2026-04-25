using G_P2026.Core.Bases;
using MediatR;

namespace G_P2026.Core.Features.Authentications.Commands.Models
{
    /// <summary>
    /// MediatR command for verifying OTP code (multi-step UI validation)
    /// Does NOT consume the OTP - use ResetPasswordModel to consume it
    /// </summary>
    public class VerifyOtpModel : IRequest<Response<bool>>
    {
        public string Email { get; set; } = string.Empty;
        public string Otp { get; set; } = string.Empty;
    }
}
