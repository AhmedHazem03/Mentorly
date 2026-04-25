using System.Collections.Concurrent;
using G_P2026.Services.Interfaces;

namespace G_P2026.Services.Implementations
{
    public class OnlineUserTracker : IOnlineUserTracker
    {
        // userId -> set of active connectionIds (supports multi-device)
        private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _onlineUsers = new();

        public void UserConnected(string userId, string connectionId)
        {
            var connections = _onlineUsers.GetOrAdd(userId, _ => new ConcurrentDictionary<string, byte>());
            connections.TryAdd(connectionId, 1);
        }

        public void UserDisconnected(string userId, string connectionId)
        {
            if (_onlineUsers.TryGetValue(userId, out var connections))
            {
                connections.TryRemove(connectionId, out _);
                if (connections.IsEmpty)
                    _onlineUsers.TryRemove(userId, out _);
            }
        }

        public bool IsUserOnline(string userId)
            => _onlineUsers.TryGetValue(userId, out var conns) && !conns.IsEmpty;

        public List<string> GetOnlineUsersFromList(IEnumerable<string> userIds)
            => userIds.Where(IsUserOnline).ToList();
    }
}
