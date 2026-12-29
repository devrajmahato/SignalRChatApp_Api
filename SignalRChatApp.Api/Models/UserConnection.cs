namespace SignalRChatApp.Api.Models;

public sealed record UserConnection(
    string ConnectionId,
    string UserId,
    DateTimeOffset ConnectedAt
);
