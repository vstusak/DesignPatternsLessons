using System.Net.Http.Json;
using Microsoft.AspNetCore.SignalR.Client;
using ProductStore.Contracts.Model;
using ProductStore.Contracts.SignalRAuction;

//TODO: Clean UI/UX of console

using var httpClient = new HttpClient();
httpClient.BaseAddress = new Uri("https://localhost:7093");
var auctionsResponse = await httpClient.GetAsync("auctions");
var auctions = await auctionsResponse.Content.ReadFromJsonAsync<List<Product>>() ?? throw new InvalidOperationException("Failed to load auctions.");

WriteAuctions(auctions);

var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:7093/auctionHub")
    .Build();

connection.On<BidNotification>("ReceiveNewBid", (bidNotification) =>
{
    auctions.Single(x => x.ProductId == bidNotification.ProductId).Price = bidNotification.Bid;
    Console.Clear();
    WriteAuctions(auctions);
});

try
{
    await connection.StartAsync();
}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
}

try
{
    while (true)
    {
        Console.WriteLine("Auction id?");

        var id = int.Parse(Console.ReadLine() ?? throw new InvalidOperationException("Invalid auction id."));

        Console.WriteLine($"New bid for auction {id}?");

        var bid = int.Parse(Console.ReadLine() ?? throw new InvalidOperationException("Invalid bid."));

        await connection.InvokeAsync("NotifyNewBid", new BidNotification
        {
            ProductId = id,
            Bid = bid
        });
    }
}
finally
{
    await connection.StopAsync();
}

static void WriteAuctions(List<Product> auctions)
{
    foreach (var product in auctions)
    {
        Console.WriteLine($"Id: {product.ProductId,-3} Product Name: {product.Name,-20} Price: {product.Price,-10}");
    }
}