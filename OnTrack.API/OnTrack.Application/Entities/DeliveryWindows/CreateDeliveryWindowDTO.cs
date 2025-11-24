namespace OnTrack.Application.Entities.DeliveryWindows;

public class CreateDeliveryWindowDTO
{
    public required string Description { get; set; }
    public string? CourierUsername { get; set; }
}