using G_P2026.Data.Helpers;
using G_P2026.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace G_P2026.Services.Implementations
{
    /// <summary>
    /// Email service implementation using SMTP
    /// High performance with async operations and connection pooling
    /// </summary>
    public sealed class EmailService : IEmailService
    {
        private readonly EmailSetting _emailSettings;

        public EmailService(IOptions<EmailSetting> emailSettings)
        {
            _emailSettings = emailSettings.Value ?? throw new ArgumentNullException(nameof(emailSettings));
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentException("Email address is required", nameof(toEmail));

            try
            {
                using var smtpClient = CreateSmtpClient();
                using var mailMessage = CreateMailMessage(toEmail, subject, body);
                
                await smtpClient.SendMailAsync(mailMessage).ConfigureAwait(false);
                return true;
            }
            catch (SmtpException ex)
            {
                throw new Exception($"Failed to send email: {ex.Message}", ex);
            }
        }

        public async Task<bool> SendEmailConfirmOtpAsync(string toEmail, string otpCode)
        {
            var body = BuildEmailConfirmOtpBody(otpCode);
            return await SendEmailAsync(toEmail, "Confirm Your Email - GP2026", body).ConfigureAwait(false);
        }

        public async Task<bool> SendOtpEmailAsync(string toEmail, string otpCode)
        {
            var body = BuildOtpEmailBody(otpCode);
            return await SendEmailAsync(toEmail, "Your Password Reset Code - GP2026", body).ConfigureAwait(false);
        }

        #region Private Helper Methods

        private SmtpClient CreateSmtpClient()
        {
            return new SmtpClient(_emailSettings.Host, _emailSettings.Port)
            {
                Credentials = new NetworkCredential(_emailSettings.FromEmail, _emailSettings.Password),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 30000 // 30 seconds timeout
            };
        }

        private MailMessage CreateMailMessage(string toEmail, string subject, string body)
        {
            return new MailMessage
            {
                From = new MailAddress(_emailSettings.FromEmail, "GP2026 Team"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8,
                To = { new MailAddress(toEmail) }
            };
        }

        private static string BuildEmailConfirmOtpBody(string otpCode)
        {
            var digits = string.Join("</span><span style='display:inline-block;width:44px;height:54px;line-height:54px;text-align:center;font-size:28px;font-weight:bold;background:#fff;border:2px solid #667eea;border-radius:8px;color:#667eea;margin:0 4px;'>",
                otpCode.ToCharArray());

            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
</head>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); padding: 30px; text-align: center; border-radius: 10px 10px 0 0;'>
        <h1 style='color: white; margin: 0; font-size: 26px;'>Welcome to GP2026!</h1>
        <p style='color: rgba(255,255,255,0.85); margin: 8px 0 0;'>Email Verification Code</p>
    </div>
    <div style='background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; border: 1px solid #eee; border-top: none;'>
        <h2 style='color: #444; margin-top: 0;'>Confirm Your Email Address</h2>
        <p style='color: #555;'>Thank you for registering! Use the 6-digit code below to verify your email. This code is valid for <strong>10 minutes</strong>.</p>

        <div style='text-align: center; margin: 32px 0;'>
            <div style='display:inline-block; background: #f0f0ff; border-radius: 12px; padding: 20px 28px; letter-spacing: 2px;'>
                <span style='display:inline-block;width:44px;height:54px;line-height:54px;text-align:center;font-size:28px;font-weight:bold;background:#fff;border:2px solid #667eea;border-radius:8px;color:#667eea;margin:0 4px;'>{digits}</span>
            </div>
        </div>

        <div style='background: #fff8e1; border-left: 4px solid #ffc107; padding: 12px 16px; border-radius: 4px; margin-bottom: 24px;'>
            <p style='margin: 0; color: #856404; font-size: 14px;'>
                ⚠️ Never share this code with anyone. GP2026 staff will never ask for it.
            </p>
        </div>

        <p style='color: #666; font-size: 14px;'>If you didn't create an account, you can safely ignore this email.</p>
        <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;'>
        <p style='color: #999; font-size: 12px; text-align: center; margin: 0;'>This code expires in 10 minutes · GP2026 Team</p>
    </div>
</body>
</html>";
        }

        private static string BuildOtpEmailBody(string otpCode)
        {
            // Split OTP into individual digits for styled display
            var digits = string.Join("</span><span style='display:inline-block;width:44px;height:54px;line-height:54px;text-align:center;font-size:28px;font-weight:bold;background:#fff;border:2px solid #667eea;border-radius:8px;color:#667eea;margin:0 4px;'>",
                otpCode.ToCharArray());

            return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
</head>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); padding: 30px; text-align: center; border-radius: 10px 10px 0 0;'>
        <h1 style='color: white; margin: 0; font-size: 26px;'>Password Reset</h1>
        <p style='color: rgba(255,255,255,0.85); margin: 8px 0 0;'>GP2026 Security Code</p>
    </div>
    <div style='background: #f9f9f9; padding: 30px; border-radius: 0 0 10px 10px; border: 1px solid #eee; border-top: none;'>
        <h2 style='color: #444; margin-top: 0;'>Your Verification Code</h2>
        <p style='color: #555;'>Use the 6-digit code below to reset your password. This code is valid for <strong>10 minutes</strong>.</p>

        <div style='text-align: center; margin: 32px 0;'>
            <div style='display:inline-block; background: #f0f0ff; border-radius: 12px; padding: 20px 28px; letter-spacing: 2px;'>
                <span style='display:inline-block;width:44px;height:54px;line-height:54px;text-align:center;font-size:28px;font-weight:bold;background:#fff;border:2px solid #667eea;border-radius:8px;color:#667eea;margin:0 4px;'>{digits}</span>
            </div>
        </div>

        <div style='background: #fff8e1; border-left: 4px solid #ffc107; padding: 12px 16px; border-radius: 4px; margin-bottom: 24px;'>
            <p style='margin: 0; color: #856404; font-size: 14px;'>
                ⚠️ Never share this code with anyone. GP2026 staff will never ask for it.
            </p>
        </div>

        <p style='color: #666; font-size: 14px;'>If you didn't request a password reset, please ignore this email — your account remains secure.</p>
        <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;'>
        <p style='color: #999; font-size: 12px; text-align: center; margin: 0;'>This code expires in 10 minutes · GP2026 Team</p>
    </div>
</body>
</html>";
        }

        #endregion
    }
}
