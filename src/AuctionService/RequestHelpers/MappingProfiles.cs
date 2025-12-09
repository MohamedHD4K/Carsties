using System;
using AuctionService.DTOs;
using AuctionService.Entities;
using AutoMapper;

namespace AuctionService.RequestHelpers;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Auction, AuctionDto>().IncludeMembers(x => x.Item);
        CreateMap<Item, AuctionDto>().IncludeMembers();
        CreateMap<CreateAuctionDto, Auction>().ForMember(destination => destination.Item, options => options.MapFrom(source => source));
        CreateMap<CreateAuctionDto , Item>();
    }
}
