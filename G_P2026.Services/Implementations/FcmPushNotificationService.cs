using FirebaseAdmin.Messaging;
using G_P2026.Infastructure.Context;
using G_P2026.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace G_P2026.Services.Implementations
{
    public class FcmPushNotificationService : IPushNotificationService
    {
        private readonly APP_Identity _context;

        public FcmPushNotificationService(APP_Identity context)
        {
            _context = context;
            // Firebase is initialized once at startup in Program.cs — not here
        }

        public async Task SendPushToUserAsync(
            string userId, string title, string body, Dictionary<string, string>? data = null)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user?.FcmDeviceToken == null) return;

            var message = new Message
            {
                Token = user.FcmDeviceToken,
                Notification = new Notification
                {
                    Title = title,
                    Body = body
                },
                Data = data,
                Android = new AndroidConfig
                {
                    Priority = Priority.High,
                    Notification = new AndroidNotification
                    {
                        Sound = "default",
                        ChannelId = "mentorly_notifications"
                    }
                },
                Apns = new ApnsConfig
                {
                    Aps = new Aps
                    {
                        Sound = "default",
                        Badge = 1
                    }
                }
            };

            try
            {
                await FirebaseMessaging.DefaultInstance.SendAsync(message);
            }
            catch (FirebaseMessagingException ex)
                when (ex.MessagingErrorCode == MessagingErrorCode.Unregistered)
            {
                // Token expired — clear it to avoid future failed sends
                user.FcmDeviceToken = null;
                await _context.SaveChangesAsync();
            }
        }
    }
}
