using G_P2026.Data.DTOs.Auth;

namespace G_P2026.Services.Interfaces
{
	public interface IAuthService
	{
		Task<AuthResponseDto> RegisterAsync(RegisterDto model, string baseUrl);
		Task<AuthResponseDto> LoginAsync(LoginDto model);
		Task<bool> IsEmailExistsAsync(string email);
		Task<bool> IsUsernameExistsAsync(string username);
		Task<bool> IsEmailConfirmedAsync(string email);

		/// <summary>
		/// Logs out a user by invalidating their refresh token
		/// </summary>
		Task<bool> LogoutAsync(string userId);

		/// <summary>
		/// Confirms user email using the 6-digit OTP sent to their email
		/// </summary>
		Task<bool> ConfirmEmailAsync(string email, string otp);

		/// <summary>
		/// Generates a new OTP and resends it to the user's email
		/// </summary>
		Task<bool> ResendConfirmEmailAsync(string email);

		/// <summary>
		/// Generates a secure 6-digit OTP and sends it to user's email
		/// </summary>
		Task<bool> ForgotPasswordAsync(string email);

		/// <summary>
		/// Verifies the OTP without consuming it (for multi-step UI validation)
		/// </summary>
		Task<bool> VerifyOtpAsync(string email, string otp);

		/// <summary>
		/// Resets user password after validating the OTP code
		/// </summary>
		Task<bool> ResetPasswordAsync(ResetPasswordDto model);

		/// <summary>
		/// Issues a new access token using a valid refresh token
		/// </summary>
		Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
	}
}
