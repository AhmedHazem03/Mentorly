namespace G_P2026.Services.Interfaces
{
    public interface IPushNotificationService
    {
        Task SendPushToUserAsync(string userId, string title, string body, Dictionary<string, string>? data = null);
    }
}
