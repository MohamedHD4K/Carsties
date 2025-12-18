using System;
using AutoMapper;
using Contracts;
using MassTransit;
using MongoDB.Entities;
using SearchService.Models;

namespace SearchService.Consumers;

public class AuctionDeletedConsumer : IConsumer<AuctionDeleted>
{

    public IMapper _mapper { get; set; }
    public AuctionDeletedConsumer(IMapper mapper)
    {
        _mapper = mapper;
    }
    public async Task Consume(ConsumeContext<AuctionDeleted> context)
    {
        Console.WriteLine("--> Consuming auction deleted event" + context.Message.Id);

        var result = await DB.DeleteAsync<Item>(context.Message.Id);
        // var item = await DB.Find<Item>().MatchID(context.Message.Id).ExecuteSingleAsync

        if (!result.IsAcknowledged) throw new MessageException(typeof(AuctionDeleted), "Failed to delete auction from search index");
    }

}
