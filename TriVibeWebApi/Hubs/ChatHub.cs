using Microsoft.AspNetCore.SignalR;

namespace TriVibeWebApi.Hubs
{
    public class ChatHub : Hub
    {
        // Broadcast a message to all connected clients
        public override async Task OnConnectedAsync()
        {
            // Notify all clients that a user connected (send connection id or other info)
            await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        // Method the client invokes: SendMessage(user, message)
        public async Task SendMessage(string user, string message)
        {
            // Broadcast to all connected clients (client handler name: ReceiveMessage)
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}