using Microsoft.AspNetCore.SignalR;
using ProductStore.Contracts.SignalRAuction;

namespace ProductStore.WebApp.Hubs
{
    //TODO: Create webassembly application to receive notifications from this hub (similar to the console app)
    //TODO: Communication options (e.g. WebSockets, ServerSentEvents, LongPolling) can be configured in the AddSignalR method in Program.cs
    //TODO: How data are serialized (JSON/binary/custom)
    //TODO: Selective targets for Clients (e.g. All, Caller, Others, Groups, User, ConnectionId)
    //TODO: Authorization and authentication
    //TODO?: Streaming

    public class AuctionHub: Hub
    {
        public async Task NotifyNewBid(BidNotification bidNotification)
        {
            await Clients.All.SendAsync("ReceiveNewBid", bidNotification);
        }
    }
}
