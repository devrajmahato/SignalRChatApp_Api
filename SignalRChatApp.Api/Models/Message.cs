namespace SignalRChatApp.Api.Models;

public sealed record Message(
    string Sender,
    string Receiver,
    string Content,
    DateTimeOffset Timestamp
)
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
}

public sealed record SendMessageRequest(
    string Sender,
    string Receiver,
    string Content
);

public sealed record MessageSentResult(
    bool Success,
    string Receiver,
    string? Message = null,
    string? Error = null
);
