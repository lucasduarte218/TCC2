namespace OnTrack.Application.Entities.Orders;

public class CreateOrderShipmentDTO
{
    public required CreateOrderAddressDTO Address { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public string? Comments { get; set; }
}
