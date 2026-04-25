using G_P2026.Data.DTOs.Auth;
using G_P2026.Infastructure.Context;
using G_P2026.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace G_P2026.Services.Implementations
{
	public class AuthService : IAuthService
	{
		// Constants for magic strings
		private const string DefaultRole = "Student";
		private const string DefaultStatus = "Active";
		
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly ITokenServices _tokenService;
		private readonly IFileService _fileService;
		private readonly IEmailService _emailService;
		private readonly ICloudinaryService _cloudinaryService;

		public AuthService(
			UserManager<ApplicationUser> userManager, 
			ITokenServices tokenService, 
			IFileService fileService,
			IEmailService emailService,
			ICloudinaryService cloudinaryService)
		{
			_userManager = userManager;
			_tokenService = tokenService;
			_fileService = fileService;
			_emailService = emailService;
			_cloudinaryService = cloudinaryService;
		}

		public async Task<AuthResponseDto> RegisterAsync(RegisterDto model, string baseUrl)
		{
			// Validate input
			if (string.IsNullOrWhiteSpace(model.Email))
				throw new ArgumentException("Email is required", nameof(model.Email));

			if (string.IsNullOrWhiteSpace(model.UserName))
				throw new ArgumentException("Username is required", nameof(model.UserName));

			if (string.IsNullOrWhiteSpace(model.Password))
				throw new ArgumentException("Password is required", nameof(model.Password));

			// Check if email already exists
			if (await IsEmailExistsAsync(model.Email))
			{
				throw new Exception("البريد الإلكتروني مسجل بالفعل");
			}

			// Check if username already exists
			if (await IsUsernameExistsAsync(model.UserName))
			{
				throw new Exception("اسم المستخدم مستخدم بالفعل");
			}

			// Convert CV file to byte array if provided
			byte[]? cvFileData = null;
			string? cvFileName = null;
			if (model.CvFile != null && model.CvFile.Length > 0)
			{
				cvFileData = await _fileService.ConvertToByteArrayAsync(model.CvFile);
				cvFileName = model.CvFile.FileName;
			}

			string? profileImageUrl = null;
			if (model.ProfileImage != null && model.ProfileImage.Length > 0)
				profileImageUrl = await _cloudinaryService.UploadImageAsync(model.ProfileImage, "profile-images");

			var user = new ApplicationUser
			{
				UserName = model.UserName,
				Email = model.Email,
				PhoneNumber = model.PhoneNumber,
				Linkedin = model.Linkedin,
				Field = model.Field,
				Bio = model.Bio,
				CvFile = cvFileData,
				CvFileName = cvFileName,
				Status = DefaultStatus,
				University = model.University,
				IsActive = model.IsActive,
				Paid = model.Paid,
				Skills = model.Skills != null ? JsonSerializer.Serialize(model.Skills) : null,
				ProfileImageUrl = profileImageUrl
			};

			var result = await _userManager.CreateAsync(user, model.Password);

			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors.Select(e => e.Description));
				throw new Exception($"فشل التسجيل: {errors}");
			}

			// Assign role based on frontend selection
			var role = string.IsNullOrWhiteSpace(model.Role) ? DefaultRole : model.Role;
			await _userManager.AddToRoleAsync(user, role);

			// Generate secure 6-digit OTP for email confirmation
			var confirmOtp = GenerateSecureOtp();
			user.EmailConfirmOtpHash = HashOtp(confirmOtp);
			user.EmailConfirmOtpExpiresAt = DateTime.UtcNow.AddMinutes(10);
			await _userManager.UpdateAsync(user);

			// Best-effort email send — account is created regardless.
			// If email fails, user can request resend via /Resend-Confirm-Email.
			try { await _emailService.SendEmailConfirmOtpAsync(user.Email!, confirmOtp); } catch { /* non-fatal */ }

			return await GenerateAuthResponse(user);
		}

		public async Task<AuthResponseDto> LoginAsync(LoginDto model)
		{
			// Validate input
			if (string.IsNullOrWhiteSpace(model.EmailOrUsername))
				throw new ArgumentException("Email or Username is required", nameof(model.EmailOrUsername));

			if (string.IsNullOrWhiteSpace(model.Password))
				throw new ArgumentException("Password is required", nameof(model.Password));

			// Find user by email or username (optimized: check email format first)
			var isEmail = model.EmailOrUsername.Contains('@');
			var user = isEmail 
				? await _userManager.FindByEmailAsync(model.EmailOrUsername)
				: await _userManager.FindByNameAsync(model.EmailOrUsername);

			if (user == null || !await _userManager.CheckPasswordAsync(user, model.Password))
			{
				throw new Exception("البريد الإلكتروني/اسم المستخدم أو كلمة المرور غير صحيحة");
			}

			// Check if email is confirmed AFTER verifying user exists and password is correct
			if (!user.EmailConfirmed)
			{
				throw new Exception("يرجى تأكيد بريدك الإلكتروني قبل تسجيل الدخول. تحقق من صندوق الوارد.");
			}

			return await GenerateAuthResponse(user);
		}

		public async Task<bool> IsEmailExistsAsync(string email)
		{
			return await _userManager.FindByEmailAsync(email) != null;
		}

		public async Task<bool> IsUsernameExistsAsync(string username)
		{
			return await _userManager.FindByNameAsync(username) != null;
		}

		public async Task<bool> IsEmailConfirmedAsync(string email)
		{
			var user = await _userManager.FindByEmailAsync(email);
			return user != null && user.EmailConfirmed;
		}

		private async Task<AuthResponseDto> GenerateAuthResponse(ApplicationUser user)
		{
			var userRoles = (await _userManager.GetRolesAsync(user)).ToList();
			var token = GenerateJwtToken(user, userRoles);

			// Generate and persist refresh token
			var refreshToken = _tokenService.GenerateRefreshToken();
			var refreshTokenExpiry = DateTime.UtcNow.AddMinutes(_tokenService.GetRefreshTokenExpirationMinutes());
			user.RefreshToken = refreshToken;
			user.RefreshTokenExpiryTime = refreshTokenExpiry;
			await _userManager.UpdateAsync(user);

			return new AuthResponseDto
			{
				UserId = user.Id,
				UserName = user.UserName,
				Email = user.Email,
				Token = token,
				ExpiresOn = DateTime.UtcNow.AddMinutes(_tokenService.GetAccessTokenExpirationMinutes()),
				Roles = userRoles,
				Status = user.Status,
				CvFileName = user.CvFileName,
				University = user.University,
				IsActive = user.IsActive,
				Paid = user.Paid,
				ProfileImageUrl = user.ProfileImageUrl,
				Skills = user.Skills != null
					? JsonSerializer.Deserialize<List<string>>(user.Skills)
					: null,
				RefreshToken = refreshToken,
				RefreshTokenExpiration = refreshTokenExpiry
			};
		}

		private string GenerateJwtToken(ApplicationUser user, List<string> roles)
		{
			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id),
				new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
				new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
				new Claim(JwtRegisteredClaimNames.Sub, user.Id),
				new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
			};

			// Add roles as claims
			foreach (var role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}

			return _tokenService.GenerateAccessToken(claims);
		}

		public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
		{
			if (string.IsNullOrWhiteSpace(refreshToken))
				throw new ArgumentException("Refresh token is required", nameof(refreshToken));

			// Find user by refresh token
			var user = _userManager.Users
				.SingleOrDefault(u => u.RefreshToken == refreshToken);

			if (user == null)
				throw new Exception("رمز التحديث غير صالح");

			if (user.RefreshTokenExpiryTime <= DateTime.UtcNow)
				throw new Exception("انتهت صلاحية رمز التحديث");

			return await GenerateAuthResponse(user);
		}

		#region Logout, ConfirmEmail, ForgotPassword, ResetPassword

		public async Task<bool> LogoutAsync(string userId)
		{
			if (string.IsNullOrWhiteSpace(userId))
				throw new ArgumentException("UserId is required", nameof(userId));

			var user = await _userManager.FindByIdAsync(userId);
			if (user == null)
				throw new Exception("المستخدم غير موجود");

			// Clear refresh token so it can't be reused
			user.RefreshToken = null;
			user.RefreshTokenExpiryTime = null;
			await _userManager.UpdateAsync(user);

			// Update security stamp to invalidate all existing tokens
			await _userManager.UpdateSecurityStampAsync(user);
			
			return true;
		}

		public async Task<bool> ConfirmEmailAsync(string email, string otp)
		{
			if (string.IsNullOrWhiteSpace(email))
				throw new ArgumentException("Email is required", nameof(email));

			if (string.IsNullOrWhiteSpace(otp))
				throw new ArgumentException("OTP is required", nameof(otp));

			var user = await _userManager.FindByEmailAsync(email);
			if (user == null)
				throw new Exception("البريد الإلكتروني أو رمز التحقق غير صحيح");

			if (user.EmailConfirmed)
				throw new Exception("البريد الإلكتروني مؤكد بالفعل");

			if (user.EmailConfirmOtpExpiresAt == null || user.EmailConfirmOtpExpiresAt < DateTime.UtcNow)
				throw new Exception("انتهت صلاحية رمز التحقق. يرجى طلب رمز جديد.");

			if (user.EmailConfirmOtpHash == null || !CryptographicOperations.FixedTimeEquals(
					Encoding.UTF8.GetBytes(user.EmailConfirmOtpHash),
					Encoding.UTF8.GetBytes(HashOtp(otp))))
				throw new Exception("البريد الإلكتروني أو رمز التحقق غير صحيح");

			// Generate Identity token internally and confirm email
			var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
			var result = await _userManager.ConfirmEmailAsync(user, token);
			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors.Select(e => e.Description));
				throw new Exception($"فشل تأكيد البريد الإلكتروني: {errors}");
			}

			// Invalidate OTP after successful confirmation
			user.EmailConfirmOtpHash = null;
			user.EmailConfirmOtpExpiresAt = null;
			await _userManager.UpdateAsync(user);

			return true;
		}

		public async Task<bool> ResendConfirmEmailAsync(string email)
		{
			if (string.IsNullOrWhiteSpace(email))
				throw new ArgumentException("Email is required", nameof(email));

			var user = await _userManager.FindByEmailAsync(email);
			if (user == null)
				throw new Exception("المستخدم غير موجود");

			if (user.EmailConfirmed)
				throw new Exception("البريد الإلكتروني مؤكد بالفعل");

			// Generate new secure OTP
			var otp = GenerateSecureOtp();
			user.EmailConfirmOtpHash = HashOtp(otp);
			user.EmailConfirmOtpExpiresAt = DateTime.UtcNow.AddMinutes(10);
			await _userManager.UpdateAsync(user);

			var sent = await _emailService.SendEmailConfirmOtpAsync(user.Email!, otp);
			if (!sent)
				throw new Exception("فشل في إرسال بريد التأكيد. يرجى المحاولة مرة أخرى لاحقاً.");

			return true;
		}

		public async Task<bool> ForgotPasswordAsync(string email)
		{
			if (string.IsNullOrWhiteSpace(email))
				throw new ArgumentException("Email is required", nameof(email));

			var user = await _userManager.FindByEmailAsync(email);

			// Security: always return true to prevent email enumeration attacks
			if (user == null)
				return true;

			// Generate cryptographically secure 6-digit OTP
			var otp = GenerateSecureOtp();

			// Store hashed OTP with 10-minute expiry
			user.PasswordResetOtpHash = HashOtp(otp);
			user.OtpExpiresAt = DateTime.UtcNow.AddMinutes(10);
			await _userManager.UpdateAsync(user);

			var sent = await _emailService.SendOtpEmailAsync(user.Email!, otp);
			if (!sent)
				throw new Exception("فشل في إرسال البريد الإلكتروني لرمز التحقق. يرجى المحاولة مرة أخرى لاحقاً.");

			return true;
		}

		public async Task<bool> VerifyOtpAsync(string email, string otp)
		{
			if (string.IsNullOrWhiteSpace(email))
				throw new ArgumentException("Email is required", nameof(email));

			if (string.IsNullOrWhiteSpace(otp))
				throw new ArgumentException("OTP is required", nameof(otp));

			var user = await _userManager.FindByEmailAsync(email);
			if (user == null)
				throw new Exception("البريد الإلكتروني أو رمز التحقق غير صحيح");

			if (user.OtpExpiresAt == null || user.OtpExpiresAt < DateTime.UtcNow)
				throw new Exception("انتهت صلاحية رمز التحقق. يرجى طلب رمز جديد.");

			if (user.PasswordResetOtpHash == null || !CryptographicOperations.FixedTimeEquals(
					Encoding.UTF8.GetBytes(user.PasswordResetOtpHash),
					Encoding.UTF8.GetBytes(HashOtp(otp))))
				throw new Exception("البريد الإلكتروني أو رمز التحقق غير صحيح");

			return true;
		}

		public async Task<bool> ResetPasswordAsync(ResetPasswordDto model)
		{
			if (model == null)
				throw new ArgumentNullException(nameof(model));

			if (string.IsNullOrWhiteSpace(model.Email))
				throw new ArgumentException("Email is required", nameof(model.Email));

			if (string.IsNullOrWhiteSpace(model.Otp))
				throw new ArgumentException("OTP is required", nameof(model.Otp));

			if (string.IsNullOrWhiteSpace(model.NewPassword))
				throw new ArgumentException("NewPassword is required", nameof(model.NewPassword));

			if (model.NewPassword != model.ConfirmPassword)
				throw new Exception("كلمتا المرور غير متطابقتين");

			var user = await _userManager.FindByEmailAsync(model.Email);
			if (user == null)
				throw new Exception("البريد الإلكتروني أو رمز التحقق غير صحيح");

			if (user.OtpExpiresAt == null || user.OtpExpiresAt < DateTime.UtcNow)
				throw new Exception("انتهت صلاحية رمز التحقق. يرجى طلب رمز جديد.");

			if (user.PasswordResetOtpHash == null || !CryptographicOperations.FixedTimeEquals(
					Encoding.UTF8.GetBytes(user.PasswordResetOtpHash),
					Encoding.UTF8.GetBytes(HashOtp(model.Otp))))
				throw new Exception("البريد الإلكتروني أو رمز التحقق غير صحيح");

			// Reset password using Identity token
			var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
			var result = await _userManager.ResetPasswordAsync(user, resetToken, model.NewPassword);
			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors.Select(e => e.Description));
				throw new Exception($"فشل إعادة تعيين كلمة المرور: {errors}");
			}

			// Invalidate OTP after successful use
			user.PasswordResetOtpHash = null;
			user.OtpExpiresAt = null;
			await _userManager.UpdateAsync(user);

			// Invalidate all existing sessions
			await _userManager.UpdateSecurityStampAsync(user);

			return true;
		}

		#endregion

		#region OTP Helpers

		/// <summary>
		/// Generates a cryptographically secure 6-digit OTP using RandomNumberGenerator.
		/// Avoids modulo bias by using rejection sampling.
		/// </summary>
		private static string GenerateSecureOtp()
		{
			// Use rejection sampling to eliminate modulo bias
			// Max valid value: 999999; values >= 4000000000 are rejected (< 7% chance)
			const uint maxValid = uint.MaxValue - (uint.MaxValue % 1_000_000);
			uint number;
			Span<byte> buffer = stackalloc byte[4];
			do
			{
				RandomNumberGenerator.Fill(buffer);
				number = BitConverter.ToUInt32(buffer);
			} while (number >= maxValid);

			return (number % 1_000_000).ToString("D6");
		}

		/// <summary>
		/// Hashes the OTP using SHA256 before storage.
		/// Uses constant-time comparison via CryptographicOperations.FixedTimeEquals at verification.
		/// </summary>
		private static string HashOtp(string otp)
		{
			var hash = SHA256.HashData(Encoding.UTF8.GetBytes(otp));
			return Convert.ToHexString(hash).ToLowerInvariant();
		}

		#endregion
	}
}
