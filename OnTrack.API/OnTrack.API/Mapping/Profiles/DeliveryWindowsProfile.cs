using AutoMapper;
using OnTrack.API.Entities.DeliveryWindows.Requests;
using OnTrack.API.Entities.DeliveryWindows.Responses;
using OnTrack.API.Entities.Shipments;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities.DeliveryWindows;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Mapping.Profiles;

public class DeliveryWindowsProfile : Profile
{
    public DeliveryWindowsProfile()
    {
        CreateMap<CreateDeliveryWindowsRequest, CreateDeliveryWindowDTO>();
        CreateMap<CreateDeliveryWindowResultDTO, CreateDeliveryWindowResponse>();

        CreateMap<UpdateDeliveryWindowRequest, UpdateDeliveryWindowDTO>();
        CreateMap<DeliveryWindowDTO, UpdateDeliveryWindowsResponse>();

        CreateMap<QueryDeliveryWindowsRequest, QueryDeliveryWindowsDTO>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ParseEnumToList<DeliveryWindowStatus>(',')));
        CreateMap<QueryDeliveryWindowsResultDTO, QueryDeliveryWindowsResponse>();
        CreateMap<GetDeliveryWindowShipmentResultDTO, GetDeliveryWindowShipmentResponse>();

        // New mappings for GetDeliveryWindow
        CreateMap<GetDeliveryWindowResultDTO, GetDeliveryWindowResponse>();
        CreateMap<GetDetailedShipmentResultDTO, GetDetailedShipmentResponse>();
    }    
}