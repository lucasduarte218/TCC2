using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.DeliveryWindows;

public class StartDeliveryWindowResultDTO
{
    public long DeliveryWindowId { get; internal set; }
    public DeliveryWindowStatus Status { get; internal set; }
    public long? CourierUserId { get; internal set; }
}