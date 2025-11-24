using AutoMapper;
using OnTrack.Application.Entities.Address;
using OnTrack.Domain.ValueObjects;

namespace OnTrack.API.Mapping.Profiles;

public class AddressProfile : Profile
{
    public AddressProfile()
    {
        CreateMap<Address, AddressDTO>().ReverseMap();
    }
}