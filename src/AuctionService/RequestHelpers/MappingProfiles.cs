using System;
using AuctionService.DTOs;
using AuctionService.Entities;
using AutoMapper;
using Contracts;

namespace AuctionService.RequestHelpers;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        CreateMap<Auction, AuctionDto>().IncludeMembers(x => x.Item); // Here we specify that AuctionDto includes members from Auction's Item  
        CreateMap<Item, AuctionDto>().IncludeMembers();
        CreateMap<CreateAuctionDto, Auction>().ForMember(destination => destination.Item, options => options.MapFrom(source => source)); // Here we map CreateAuctionDto to Auction, specifying that the Item property of Auction is mapped from the CreateAuctionDto itself
        CreateMap<CreateAuctionDto , Item>();
        CreateMap<AuctionDto, AuctionCreated>(); 
    }
}
