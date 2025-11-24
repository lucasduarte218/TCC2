using AutoMapper;
using OnTrack.API.Entities.Shipments.Requests;
using OnTrack.API.Entities.Shipments.Responses;
using OnTrack.Application.Entities.Shipments;

namespace OnTrack.API.Mapping.Profiles;

public class ShipmentProfile : Profile
{
    public ShipmentProfile()
    {
        CreateMap<AssignShipmentsRequest, AssignShipmentsDTO>();
        CreateMap<AssignShipmentItemRequest, AssignShipmentItemDTO>();
        CreateMap<AssignShipmentsResultDTO, AssignShipmentsResponse>();

        CreateMap<GetAvailableAssignmentsDTO, GetAvailableAssignmentsResponse>();
        CreateMap<AvailableDeliveryWindowDTO, DeliveryWindowAssignmentsResponse>();
        CreateMap<AvailableShipmentAssignmentsDTO, ShipmentAssignmentResponse>();
    }
}