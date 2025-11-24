namespace OnTrack.Application.Entities.Orders;

public class CreateOrderAddressDTO
{
    public required string City { get; set; }
    public required string Complement { get; set; }
    public required string District { get; set; }
    public required string Number { get; set; }
    public required string PostalCode { get; set; }
    public required string Reference { get; set; }
    public required string State { get; set; }
    public required string Street { get; set; }
    public required decimal Latitude { get; set; }
    public required decimal Longitude { get; set; }
}