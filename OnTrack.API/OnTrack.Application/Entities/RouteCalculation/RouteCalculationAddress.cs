namespace OnTrack.Application.Entities.RouteCalculation;

public class RouteCalculationAddress
{
    public required decimal Latitude { get; set; }
    public required decimal Longitude { get; set; }
    public string? City { get; set; }
    public string? Complement { get; set; }
    public string? District { get; set; }
    public string? Number { get; set; }
    public string? PostalCode { get; set; }
    public string? Reference { get; set; }
    public string? State { get; set; }
    public string? Street { get; set; }
}