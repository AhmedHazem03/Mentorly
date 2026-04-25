using G_P2026.API.Base;
using G_P2026.Core.Features.Authentications.Commands.Models;
using G_P2026.Core.Features.Authentications.Queries.Models;
using G_P2026.Data.MetaDataApp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace G_P2026.API.Controllers
{
	public class AuthController : AppBaseController
	{
		[HttpPost(Router.Auth.Register)]
		public async Task<IActionResult> Register([FromForm] RegisterModel model)
		{
			// Get base URL for constructing confirmation link
			var baseUrl = $"{Request.Scheme}://{Request.Host}";
			model.BaseUrl = baseUrl;

			var response = await _mediator.Send(model);
			return NewResult(response);
		}

		[HttpPost(Router.Auth.Login)]
		public async Task<IActionResult> Login([FromBody] LoginModel model)
		{
			var response = await _mediator.Send(model);
			return NewResult(response);
		}

		[HttpGet(Router.Auth.checkEmailExists)]
		public async Task<IActionResult> CheckEmail([FromRoute] string email)
		{
			var response = await _mediator.Send(new CheckEmailExistsModel { Email = email });
			return NewResult(response);
		}

		[HttpGet(Router.Auth.checkEmailVerified)]
		public async Task<IActionResult> CheckEmailVerified([FromRoute] string email)
		{
			var response = await _mediator.Send(new CheckEmailVerifiedModel { Email = email });
			return NewResult(response);
		}

		[HttpGet(Router.Auth.checkUsernameExists)]
		public async Task<IActionResult> CheckUsername([FromRoute] string username)
		{
			var response = await _mediator.Send(new CheckUsernameExistsModel { Username = username });
			return NewResult(response);
		}

		/// <summary>
		/// Logs out the current user by invalidating their tokens
		/// </summary>
		[Authorize]
		[HttpPost(Router.Auth.Logout)]
		public async Task<IActionResult> Logout()
		{
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			if (string.IsNullOrEmpty(userId))
				return Unauthorized();

			var response = await _mediator.Send(new LogoutModel { UserId = userId });
			return NewResult(response);
		}

		/// <summary>
		/// Confirms user email using the 6-digit OTP sent to their email
		/// </summary>
		[HttpPost(Router.Auth.ConfirmEmail)]
		public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailModel model)
		{
			var response = await _mediator.Send(model);
			return NewResult(response);
		}

		/// <summary>
		/// Resends a new OTP to the user's email for confirmation
		/// </summary>
		[HttpPost(Router.Auth.ResendConfirmEmail)]
		public async Task<IActionResult> ResendConfirmEmail([FromBody] ResendConfirmEmailModel model)
		{
			var response = await _mediator.Send(model);
			return NewResult(response);
		}

		/// <summary>
		/// Sends a 6-digit OTP to the user's email for password reset
		/// </summary>
		[HttpPost(Router.Auth.ForgotPassword)]
		public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordModel model)
		{
			var response = await _mediator.Send(model);
			return NewResult(response);
		}

		/// <summary>
		/// Verifies the OTP code (for multi-step UI validation)
		/// </summary>
		[HttpPost(Router.Auth.VerifyOtp)]
		public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpModel model)
		{
			var response = await _mediator.Send(model);
			return NewResult(response);
		}

		/// <summary>
		/// Resets user password using the OTP code sent to their email
		/// </summary>
		[HttpPost(Router.Auth.ResetPassword)]
		public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordModel model)
		{
			var response = await _mediator.Send(model);
			return NewResult(response);
		}

		/// <summary>
		/// Issues a new access token using a valid refresh token
		/// </summary>
		[HttpPost(Router.Auth.RefreshToken)]
		public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenModel model)
		{
			var response = await _mediator.Send(model);
			return NewResult(response);
		}
	}
}

