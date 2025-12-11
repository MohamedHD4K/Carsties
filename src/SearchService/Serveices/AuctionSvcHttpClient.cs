using System;
using MongoDB.Entities;
using SearchService.Models;

namespace SearchService.Serveices;

public class AuctionSvcHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public AuctionSvcHttpClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

   public async Task<List<Item>> GetItemsForSearchDb()
{
    var lastUpdated = await DB.Find<Item, string>()
        .Sort(i => i.Descending(i => i.UpdatedAt))
        .Project(i => i.UpdatedAt.ToString())
        .ExecuteFirstAsync();

    var baseUrl = _configuration["AuctionService:BaseUrl"];

    return await _httpClient.GetFromJsonAsync<List<Item>>(
        $"{baseUrl}/api/auctions?date={lastUpdated}"
    );
}

}
