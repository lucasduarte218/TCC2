namespace OnTrack.Application.Entities.DeliveryWindows;

public class UpdateDeliveryWindowDTO
{
    public required long DeliveryWindowId { get; set; }
    public string? Description { get; set; }
    public string? CourierUsername { get; set; }
}