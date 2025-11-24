using AutoMapper;
using OnTrack.API.Entities.Orders.Requests;
using OnTrack.API.Entities.Orders.Responses;
using OnTrack.API.Entities.Routes;
using OnTrack.API.Extensions;
using OnTrack.Application.Entities.Orders;
using OnTrack.Application.Entities.RouteCalculation;
using OnTrack.Application.Entities.Shipments;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Mapping.Profiles;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<CreateStandardOrderRequest, CreateStandardOrderDTO>();
        CreateMap<CreateStandardOrderResultDTO, CreateStandardOrderResponse>();

        CreateMap<CreateOrderShipmentRequest, CreateOrderShipmentDTO>();
        CreateMap<CreateOrderAddress, CreateOrderAddressDTO>();
        CreateMap<CreateOrderPaymentRequest, CreateOrderPaymentDTO>();

        CreateMap<GetOrdersRequest, QueryOrdersDTO>()
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.Type, opt => opt.Ignore())
            .AfterMap((src, dest, context) =>
            {
                if (!string.IsNullOrEmpty(src.Status))
                {
                    dest.Status = src.Status.ParseEnumToList<OrderStatus>(',');
                }
                if (!string.IsNullOrEmpty(src.Type))
                {
                    dest.Type = src.Type.ParseEnumToList<OrderType>(',');
                }
            });

        CreateMap<GetOrderResultDTO, GetOrderResponse>()
            .ForMember(dest => dest.Route, opt => opt.MapFrom(src => src.RouteInfoDetails));

        CreateMap<GetOrderHistoryResultDTO, GetOrderStatusHistoryResponse>();
        CreateMap<GetOrderShipmentDTO, GetOrderShipmentResponse>();
        CreateMap<GetOrderPaymentResultDTO, GetOrderPaymentResponse>();
        CreateMap<RouteInfoDetailsDTO, RouteInfoDetailsResponse>();
    }
}