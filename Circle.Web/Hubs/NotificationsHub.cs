using Microsoft.AspNetCore.SignalR;

namespace Wegoo.Web.Hubs;

public class NotificationsHub : Hub
{

    public override Task OnConnectedAsync()
    {
        return base.OnConnectedAsync();
    }

    public override Task OnDisconnectedAsync(Exception? exception)
    {
        return base.OnDisconnectedAsync(exception);
    }
}
