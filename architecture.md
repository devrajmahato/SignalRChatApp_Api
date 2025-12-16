# SignalR .NET with React JS - User-Specific Messaging Architecture

## Project Overview

This project will implement a real-time messaging system using SignalR for .NET Core as the backend and React JS as the frontend. The system will allow users to send messages to specific users using connection IDs or user IDs.

## System Architecture

### Backend (.NET Core with SignalR)

- **SignalR Hub**: Central communication point for real-time messaging
- **User Management**: Track connected users and their connection IDs
- **Message Service**: Handle message routing and validation
- **Authentication**: User identification and authorization

### Frontend (React JS)

- **Connection Management**: Establish and maintain SignalR connection
- **User Interface**: Components for sending/receiving messages
- **User List**: Display online users for targeted messaging
- **Message History**: Display conversation history

## Technical Components

### Backend Structure

```
/Controllers
  - UserController.cs (User management)
/Hubs
  - ChatHub.cs (SignalR hub for messaging)
/Models
  - Message.cs (Message data structure)
  - UserConnection.cs (User connection mapping)
/Services
  - IChatService.cs (Message service interface)
  - ChatService.cs (Message service implementation)
```

### Frontend Structure

```
/src
  /components
    - ChatWindow.js (Main chat interface)
    - UserList.js (Online users display)
    - MessageList.js (Messages display)
    - MessageInput.js (Message input form)
  /services
    - signalRService.js (SignalR connection management)
  /utils
    - authService.js (Authentication helper)
```

## SignalR Hub Implementation

- Implement `SendMessageToUser` method for targeted messaging
- Handle connection/disconnection events
- Maintain user-connection mapping
- Implement message broadcasting with user filtering

## User-Specific Messaging Flow

1. User connects to SignalR hub and registers with username
2. Server maintains connection ID to username mapping
3. When sending message to specific user:
   - Client sends message with target username
   - Server looks up target user's connection ID
   - Server sends message to specific connection
4. Target user receives message in real-time

## Security Considerations

- Implement authentication to verify user identity
- Validate message content before broadcasting
- Prevent unauthorized access to other users' messages
- Use HTTPS for secure communication

## API Endpoints

- `POST /api/chat/send-to-user` - Send message to specific user
- `GET /api/chat/online-users` - Get list of currently connected users

## Frontend Features

- Connect/disconnect from SignalR hub
- Display list of online users
- Send messages to specific users
- Receive and display messages from other users
- Show message timestamps and sender information
