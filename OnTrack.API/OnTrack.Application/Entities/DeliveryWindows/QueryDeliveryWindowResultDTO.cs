using OnTrack.Application.Entities.Shipments;
using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.DeliveryWindows;

public class QueryDeliveryWindowsResultDTO
{
    public required long DeliveryWindowId { get; set; }
    public required string Description { get; set; }
    public required DeliveryWindowStatus Status { get; set; }
    public List<GetDeliveryWindowShipmentResultDTO>? Shipments { get; set; }
    public GetUserResultDTO? Courier { get; set; }
}