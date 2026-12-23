using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ExpenseFlow.Hubs
{
    // The meeting point between the server and the open browsers.
    // Every logged-in page keeps one connection to this hub (see notifications.js).
    //
    // It is empty because browsers only LISTEN here. The messages are sent by ClaimNotifier.
    // SignalR itself remembers which connection belongs to which logged-in user.
    [Authorize]
    public class NotificationHub : Hub
    {
    }
}
