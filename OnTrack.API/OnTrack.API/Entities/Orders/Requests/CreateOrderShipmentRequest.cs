using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Orders.Requests;

public class CreateOrderShipmentRequest
{
    [Required]
    public required CreateOrderAddress Address { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public string? Comments { get; set; }
}
