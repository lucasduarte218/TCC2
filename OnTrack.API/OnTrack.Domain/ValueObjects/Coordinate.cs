namespace OnTrack.Domain.ValueObjects;

public record Coordinate
{
    public required decimal Latitude { get; set; }
    public required decimal Longitude { get; set; }
}