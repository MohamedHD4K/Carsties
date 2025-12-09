using System;
using AuctionService.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuctionService.Data;

public class DbInitializer
{
    public static void InitDb(WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        SeedData(scope.ServiceProvider.GetService<AuctionDbContext>());
    }

    private static void SeedData(AuctionDbContext context)
    {
        context.Database.Migrate();

        if (context.Auctions.Any())
        {
            Console.WriteLine("Already have data - no need to seed");
            return;
        }

        var auctions = new List<Auction>()
        {
            new Auction
            {
                id = Guid.NewGuid(),
                Status = Status.Active,
                ReservePrice = 1000,
                Seller = "bob",
                AuctionEnd = DateTime.UtcNow.AddDays(7),
                Item = new Item
                {
                    Make = "Toyota",
                    ImageUrl = "https://example.com/car1.jpg",
                    Model = "Camry",
                    Year = 2020,
                    Auction = null,
                    Color = "Blue",
                    AuctionId = Guid.NewGuid(),
                    id = Guid.NewGuid()

                }
            },
            new Auction
            {
                id = Guid.NewGuid(),
                Status = Status.Active,
                ReservePrice = 1500,
                Seller = "alice",
                AuctionEnd = DateTime.UtcNow.AddDays(5),
                Item = new Item
                {
                    Make = "Honda",
                    ImageUrl = "https://example.com/car2.jpg",
                    Model = "Civic",
                    Year = 2019,
                    Auction = null,
                    Color = "Red",
                    AuctionId = Guid.NewGuid(),
                    id = Guid.NewGuid()
                }
            },
            new Auction
            {
                id = Guid.NewGuid(),
                Status = Status.Active,
                ReservePrice = 2000,
                Seller = "charlie",
                AuctionEnd = DateTime.UtcNow.AddDays(10),
                Item = new Item
                {
                    Make = "Ford",
                    ImageUrl = "https://example.com/car3.jpg",
                    Model = "Focus",
                    Year = 2018,
                    Auction = null,
                    Color = "White",
                    AuctionId = Guid.NewGuid(),
                    id = Guid.NewGuid()
                }
            }
        };

        context.Auctions.AddRange(auctions);

        context.SaveChanges();
    }
}
