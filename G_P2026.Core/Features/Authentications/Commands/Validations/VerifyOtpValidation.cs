using FluentValidation;
using G_P2026.Core.Features.Authentications.Commands.Models;

namespace G_P2026.Core.Features.Authentications.Commands.Validations
{
    public class VerifyOtpValidation : AbstractValidator<VerifyOtpModel>
    {
        public VerifyOtpValidation()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(256).WithMessage("Email cannot exceed 256 characters");

            RuleFor(x => x.Otp)
                .NotEmpty().WithMessage("OTP code is required")
                .Length(6).WithMessage("OTP must be exactly 6 digits")
                .Matches(@"^\d{6}$").WithMessage("OTP must contain only digits");
        }
    }
}
