using System.ComponentModel.DataAnnotations;

namespace OnTrack.API.Entities.Orders.Requests;

public class CreateOrderAddress
{
    [Required]
    public required string City { get; set; }
    public string? Complement { get; set; }
    public string? District { get; set; }
    [Required]
    public required decimal Latitude { get; set; }
    [Required]
    public required decimal Longitude { get; set; }
    public string? Number { get; set; }
    public string? PostalCode { get; set; }
    public string? Reference { get; set; }
    [Required]
    public required string State { get; set; }
    public string? Street { get; set; }
}
