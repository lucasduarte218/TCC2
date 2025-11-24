using OnTrack.Application.Entities.Users;

namespace OnTrack.Application.Entities.DeliveryWindows;

public class CreateDeliveryWindowResultDTO
{
    public long DeliveryWindowId { get; init; }
    public required string Description { get; init; }
    public GetUserResultDTO? Courier { get; init; }
}