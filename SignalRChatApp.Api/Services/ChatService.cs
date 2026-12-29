using System.Collections.Concurrent;
using SignalRChatApp.Api.Models;

namespace SignalRChatApp.Api.Services;

public sealed class ChatService : IChatService
{
    private const int MaxMessageLength = 2000;
    private readonly ConcurrentDictionary<string, UserConnection> _connections = new(StringComparer.Ordinal);

    public bool RegisterUser(string connectionId, string userId)
    {
        if (string.IsNullOrWhiteSpace(connectionId) || string.IsNullOrWhiteSpace(userId))
        {
            return false;
        }

        var normalizedUserId = userId.Trim();
        _connections[connectionId] = new UserConnection(connectionId, normalizedUserId, DateTimeOffset.UtcNow);
        return true;
    }

    public string? RemoveConnection(string connectionId)
    {
        return _connections.TryRemove(connectionId, out var removed) ? removed.UserId : null;
    }

    public string? GetUserByConnectionId(string connectionId)
    {
        return _connections.TryGetValue(connectionId, out var conn) ? conn.UserId : null;
    }

    public IReadOnlyList<string> GetConnectionsForUser(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Array.Empty<string>();
        }

        var target = userId.Trim();
        return _connections.Values
            .Where(c => string.Equals(c.UserId, target, StringComparison.OrdinalIgnoreCase))
            .Select(c => c.ConnectionId)
            .ToArray();
    }

    public IReadOnlyList<string> GetOnlineUsers()
    {
        return _connections.Values
            .Select(c => c.UserId)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(u => u, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public Message CreateMessage(string sender, string receiver, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sender);
        ArgumentException.ThrowIfNullOrWhiteSpace(receiver);
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        var trimmed = content.Trim();
        if (trimmed.Length > MaxMessageLength)
        {
            trimmed = trimmed[..MaxMessageLength];
        }

        return new Message(
            Sender: sender.Trim(),
            Receiver: receiver.Trim(),
            Content: trimmed,
            Timestamp: DateTimeOffset.UtcNow
        );
    }
}
