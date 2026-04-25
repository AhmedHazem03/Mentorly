namespace G_P2026.Services.Interfaces
{
    /// <summary>
    /// Tracks which users currently have an active SignalR connection.
    /// Singleton — shared across all requests. Updated by ChatHub.
    /// </summary>
    public interface IOnlineUserTracker
    {
        void UserConnected(string userId, string connectionId);
        void UserDisconnected(string userId, string connectionId);
        bool IsUserOnline(string userId);
        List<string> GetOnlineUsersFromList(IEnumerable<string> userIds);
    }
}
