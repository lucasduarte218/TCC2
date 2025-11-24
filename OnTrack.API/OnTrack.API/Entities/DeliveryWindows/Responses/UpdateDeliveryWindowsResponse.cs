namespace OnTrack.API.Entities.DeliveryWindows.Responses;

public class UpdateDeliveryWindowsResponse
{
    public required long DeliveryWindowId { get; set; }
    public required string Description { get; set; }
}