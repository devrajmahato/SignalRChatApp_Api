using Microsoft.AspNetCore.SignalR;
using SignalRChatApp.Api.Models;
using SignalRChatApp.Api.Services;

namespace SignalRChatApp.Api.Hubs;

public sealed class ChatHub(IChatService chatService, ILogger<ChatHub> logger) : Hub
{
    public override async Task OnConnectedAsync()
    {
        logger.LogInformation("Client connected: {ConnectionId}", Context.ConnectionId);
        await Clients.Caller.SendAsync("UsersUpdated", chatService.GetOnlineUsers());
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var removedUser = chatService.RemoveConnection(Context.ConnectionId);
        if (removedUser is not null)
        {
            logger.LogInformation("User {UserId} disconnected ({ConnectionId})", removedUser, Context.ConnectionId);
            await Clients.All.SendAsync("UsersUpdated", chatService.GetOnlineUsers());
        }

        await base.OnDisconnectedAsync(exception);
    }

    public async Task RegisterUser(string userId)
    {
        if (!chatService.RegisterUser(Context.ConnectionId, userId))
        {
            throw new HubException("User ID cannot be empty.");
        }

        logger.LogInformation("Registered user {UserId} on connection {ConnectionId}", userId, Context.ConnectionId);
        await Clients.All.SendAsync("UsersUpdated", chatService.GetOnlineUsers());
    }

    public async Task SendMessageToUser(string receiverId, string message)
    {
        var senderId = chatService.GetUserByConnectionId(Context.ConnectionId);
        if (string.IsNullOrWhiteSpace(senderId))
        {
            await Clients.Caller.SendAsync("MessageSent", new MessageSentResult(
                Success: false,
                Receiver: receiverId,
                Error: "Sender is not registered."
            ));
            return;
        }

        if (string.IsNullOrWhiteSpace(receiverId) || string.IsNullOrWhiteSpace(message))
        {
            await Clients.Caller.SendAsync("MessageSent", new MessageSentResult(
                Success: false,
                Receiver: receiverId,
                Error: "Receiver and message content are required."
            ));
            return;
        }

        var targetConnections = chatService.GetConnectionsForUser(receiverId);
        if (targetConnections.Count == 0)
        {
            await Clients.Caller.SendAsync("MessageSent", new MessageSentResult(
                Success: false,
                Receiver: receiverId,
                Error: "User not found or offline."
            ));
            return;
        }

        var payload = chatService.CreateMessage(senderId, receiverId, message);
        await Clients.Clients(targetConnections).SendAsync("ReceiveMessage", payload);
        await Clients.Caller.SendAsync("MessageSent", new MessageSentResult(
            Success: true,
            Receiver: payload.Receiver,
            Message: payload.Content
        ));
    }

    public Task GetOnlineUsers()
    {
        return Clients.Caller.SendAsync("UsersUpdated", chatService.GetOnlineUsers());
    }
}
