namespace G_P2026.Services.Interfaces
{
    /// <summary>
    /// Interface for email service operations
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends an email asynchronously
        /// </summary>
        /// <param name="toEmail">Recipient email address</param>
        /// <param name="subject">Email subject</param>
        /// <param name="body">Email body (HTML supported)</param>
        /// <returns>True if email sent successfully</returns>
        Task<bool> SendEmailAsync(string toEmail, string subject, string body);

        /// <summary>
        /// Sends OTP code to user for email confirmation
        /// </summary>
        Task<bool> SendEmailConfirmOtpAsync(string toEmail, string otpCode);

        /// <summary>
        /// Sends OTP code to user for password reset
        /// </summary>
        Task<bool> SendOtpEmailAsync(string toEmail, string otpCode);
    }
}
