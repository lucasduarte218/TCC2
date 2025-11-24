using OnTrack.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Shipments.Requests;

public class DeliverShipmentRequest
{
    [Required]
    public ShipmentType ShipmentType { get; set; }

    public string? Comments { get; set; }
}
