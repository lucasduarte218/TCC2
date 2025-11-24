using OnTrack.Application.Entities.Users;
using OnTrack.Domain.Enums;

namespace OnTrack.Application.Entities.Shipments;

public class AvailableDeliveryWindowDTO
{
    public long DeliveryWindowId { get; set; }
    public string Description { get; set; } = string.Empty;
    public GetUserResultDTO? Courier { get; set; }
    public DeliveryWindowStatus Status { get; set; }
}