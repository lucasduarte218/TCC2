using OnTrack.API.Entities.Shipments;
using OnTrack.API.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.DeliveryWindows.Responses;

public class QueryDeliveryWindowsResponse
{
    public long DeliveryWindowId { get; set; }
    public string? Description { get; set; }
    public DeliveryWindowStatus Status { get; set; }
    public List<GetDeliveryWindowShipmentResponse>? Shipments { get; set; }
    public GetUserResponse? Courier { get; set; }
}