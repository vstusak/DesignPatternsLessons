using System.Net.Http.Json;
using ProductStore.Contracts.Model;

using var httpClient = new HttpClient();
httpClient.BaseAddress = new Uri("https://localhost:7093");
var auctionsResponse = await httpClient.GetAsync("auctions");
var auctions = await auctionsResponse.Content.ReadFromJsonAsync<List<Product>>();

foreach (var product in auctions)
{
    Console.WriteLine($"Id: {product.ProductId, -3} Product Name: {product.Name, -20} Price: {product.Price, -10}");
}

Console.ReadLine();
