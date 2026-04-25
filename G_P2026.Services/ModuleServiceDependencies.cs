using CloudinaryDotNet;
using G_P2026.Data.Helpers;
using G_P2026.Services.Interfaces;
using G_P2026.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace G_P2026.Services
{
	public static class ModuleServiceDependencies
	{
		public static IServiceCollection AddServiceDependencies(this IServiceCollection services, IConfiguration configuration)
		{
			// Cloudinary singleton
			var cloudinarySettings = new CloudinarySettings();
			configuration.GetSection("CloudinarySettings").Bind(cloudinarySettings);
			var account = new Account(cloudinarySettings.CloudName, cloudinarySettings.ApiKey, cloudinarySettings.ApiSecret);
			var cloudinary = new Cloudinary(account) { Api = { Secure = true } };
			services.AddSingleton(cloudinary);

			// Register Services
			services.AddScoped<IAuthService, AuthService>();
			services.AddScoped<ITokenServices, TokenService>();
			services.AddScoped<IFileService, FileService>();
			services.AddScoped<IUsersService, UsersService>();
			services.AddScoped<IEmailService, EmailService>();
			services.AddScoped<ITrackService, TrackService>();
			services.AddScoped<ISessionService, SessionService>();
			services.AddScoped<ICloudinaryService, CloudinaryService>();
		    services.AddScoped<IReviewService, ReviewService>();

			// Chat & Notifications
			services.AddScoped<IChatService, ChatService>();
			services.AddScoped<INotificationService, NotificationService>();
			services.AddScoped<IPushNotificationService, FcmPushNotificationService>();

			return services;
		}
	}
}

