using Microsoft.AspNetCore.SignalR;
using ProductStore.Contracts.SignalRAuction;

namespace ProductStore.WebApp.Hubs
{
    public class AuctionHub: Hub
    {
        public async Task NotifyNewBid(BidNotification bidNotification)
        {
            await Clients.All.SendAsync("ReceiveNewBid", bidNotification);
        }
    }
}
