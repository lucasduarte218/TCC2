using OnTrack.API.Entities.Users;

namespace OnTrack.API.Entities.DeliveryWindows.Responses;

public class CreateDeliveryWindowResponse
{
    public long DeliveryWindowId { get; init; }
    public required string Description { get; init; } = string.Empty;
    public GetUserResponse? Courier { get; init; }
}
