using OnTrack.API.Entities.Shipments;
using OnTrack.API.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.API.Entities.DeliveryWindows.Responses;

public class GetDeliveryWindowResponse
{
    public long DeliveryWindowId { get; set; }
    public string Description { get; set; }
    public DeliveryWindowStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public GetUserResponse? Courier { get; set; }
    public List<GetDetailedShipmentResponse>? Shipments { get; set; }
}