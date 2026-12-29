using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRChatApp.Api.Hubs;
using SignalRChatApp.Api.Models;
using SignalRChatApp.Api.Services;

namespace SignalRChatApp.Api.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class UserController(
    IChatService chatService,
    IHubContext<ChatHub> hubContext) : ControllerBase
{
    [HttpGet("online-users")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<string>> GetOnlineUsers()
    {
        return Ok(chatService.GetOnlineUsers());
    }

    [HttpPost("send-to-user")]
    [ProducesResponseType(typeof(MessageSentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageSentResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageSentResult), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MessageSentResult>> SendToUser(
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Sender) ||
            string.IsNullOrWhiteSpace(request.Receiver) ||
            string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest(new MessageSentResult(
                Success: false,
                Receiver: request.Receiver,
                Error: "Sender, receiver, and content are required."
            ));
        }

        var targetConnections = chatService.GetConnectionsForUser(request.Receiver);
        if (targetConnections.Count == 0)
        {
            return NotFound(new MessageSentResult(
                Success: false,
                Receiver: request.Receiver,
                Error: "Target user is not currently online."
            ));
        }

        var payload = chatService.CreateMessage(request.Sender, request.Receiver, request.Content);
        await hubContext.Clients.Clients(targetConnections)
            .SendAsync("ReceiveMessage", payload, cancellationToken);

        return Ok(new MessageSentResult(
            Success: true,
            Receiver: payload.Receiver,
            Message: payload.Content
        ));
    }
}
