
using Microsoft.AspNetCore.SignalR;

namespace Wegoo.Infrastructure.Hubs;

public class NotificationsHub : Hub
{

    public override Task OnConnectedAsync()
    {
        //Console.WriteLine($"\nConnectionId: {Context.ConnectionId}");
        //Console.WriteLine($"UserIdentifier: {Context.UserIdentifier}\n\n");

        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        return base.OnDisconnectedAsync(exception);
    }
}
