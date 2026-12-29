using SignalRChatApp.Api.Models;

namespace SignalRChatApp.Api.Services;

public interface IChatService
{
    bool RegisterUser(string connectionId, string userId);
    string? RemoveConnection(string connectionId);
    string? GetUserByConnectionId(string connectionId);
    IReadOnlyList<string> GetConnectionsForUser(string userId);
    IReadOnlyList<string> GetOnlineUsers();
    Message CreateMessage(string sender, string receiver, string content);
}
