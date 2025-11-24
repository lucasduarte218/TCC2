using OnTrack.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Shipments.Requests;

public class StartShipmentRequest
{
    [Required]
    public ShipmentType ShipmentType { get; set; }
}